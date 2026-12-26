using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Pedidos;

/// <summary>Consultas SQL de pagos (tabla apagos).</summary>
public class PagoRepositorio(NpgsqlDataSource bd)
{
    /// <summary>
    /// Cobra todo o parte de lo que debe una mesa. Si tiene varios pedidos, el monto cubre
    /// primero el más antiguo; por eso un cobro puede guardar más de una fila en apagos.
    /// </summary>
    /// <param name="debeMostrado">Deuda que se veía en pantalla. Si cambió, no se cobra: evita cobrar dos veces.</param>
    /// <returns>Los pedidos que se debían, para imprimir su recibo.</returns>
    public async Task<string[]> CobrarMesaAsync(string mesa, string usuario, string metodo, decimal monto, string? referencia, decimal debeMostrado)
    {
        if (metodo is not (MetodoPago.Efectivo or MetodoPago.Qr)) throw new ReglaException("Elige efectivo o QR.");
        if (monto <= 0 || decimal.Round(monto, 2) != monto) throw new ReglaException("Escribe un monto mayor a cero.");
        referencia = metodo == MetodoPago.Qr ? (referencia ?? "").Trim() : "";
        if (referencia.Length > 100) throw new ReglaException("El comprobante admite hasta 100 caracteres.");

        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        // Primero se bloquean los pedidos y después se calcula la deuda, para leer pagos recién guardados
        string[] pedidos;
        await using (var cmd = new NpgsqlCommand(
            """
            select array_agg(papecodped) from (select papecodped from apedido
            where capecodmes = @mesa and capeestped <> 'CANCELADO' order by papecodped for update) t
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("mesa", mesa);
            pedidos = await cmd.ExecuteScalarAsync() as string[] ?? [];
        }

        var deudas = new List<(string Pedido, decimal Debe)>();
        await using (var cmd = new NpgsqlCommand(
            $"""
            select papecodped, debe from (
                select p.papecodped, p.capefeccre, p.capetotped - {PedidoRepositorio.Pagado} debe
                from apedido p where p.papecodped = any(@pedidos)) t
            where debe > 0 order by capefeccre, papecodped
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("pedidos", pedidos);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) deudas.Add((r.GetString(0), r.GetDecimal(1)));
        }

        decimal total = deudas.Sum(d => d.Debe);
        if (total != debeMostrado)
            throw new ReglaException("La cuenta cambió mientras cobrabas y no se registró el pago. Revisa el monto y vuelve a intentarlo.");
        if (monto > total)
            throw new ReglaException($"El monto supera lo que debe la mesa ({Formato.Dinero(total)}).");

        decimal resto = monto;
        foreach (var d in deudas)
        {
            if (resto == 0) break;
            decimal parte = Math.Min(resto, d.Debe);
            resto -= parte;
            await using var cmd = new NpgsqlCommand(
                """
                insert into apagos (papgcodpag, fapgcodped, fapgcodusu, capgmetpag, capgmonpag, capgrefpag)
                values (@codigo, @pedido, @usuario, @metodo, @monto, @referencia)
                """, cn, tx);
            cmd.Parameters.AddWithValue("codigo", await Correlativo.SiguienteAsync(cn, tx, "apagos"));
            cmd.Parameters.AddWithValue("pedido", d.Pedido);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("metodo", metodo);
            cmd.Parameters.AddWithValue("monto", parte);
            cmd.Parameters.AddWithValue("referencia", referencia);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
        return [.. deudas.Select(d => d.Pedido)];
    }

    /// <summary>Total pagado con cada método, sumando varios pedidos. No cuenta los anulados.</summary>
    public async Task<List<(string Metodo, decimal Monto)>> PorMetodoAsync(string[] pedidos)
    {
        await using var cmd = bd.CreateCommand(
            """
            select capgmetpag, sum(capgmonpag) from apagos
            where fapgcodped = any(@pedidos) and capgestpag group by capgmetpag order by capgmetpag
            """);
        cmd.Parameters.AddWithValue("pedidos", pedidos);
        var lista = new List<(string, decimal)>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add((r.GetString(0), r.GetDecimal(1)));
        return lista;
    }

    public async Task<List<Pago>> DePedidoAsync(string pedido)
    {
        await using var cmd = bd.CreateCommand(
            """
            select g.papgcodpag, g.capgmetpag, g.capgmonpag, g.capgrefpag, g.capgestpag, g.capgfeccre, e.capsnomper
            from apagos g join aususis u on u.pauscodusu = g.fapgcodusu join aperson e on e.papscodper = u.fauscodper
            where g.fapgcodped = @pedido order by g.papgcodpag
            """);
        cmd.Parameters.AddWithValue("pedido", pedido);
        var lista = new List<Pago>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new(r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetString(3), r.GetBoolean(4), r.GetDateTime(5), r.GetString(6)));
        return lista;
    }

    /// <summary>El pago no se borra: queda marcado como anulado y la mesa vuelve a deber ese monto.</summary>
    public async Task AnularAsync(string pedido, string pago)
    {
        await using var cmd = bd.CreateCommand(
            "update apagos set capgestpag = false where papgcodpag = @pago and fapgcodped = @pedido and capgestpag");
        cmd.Parameters.AddWithValue("pago", pago);
        cmd.Parameters.AddWithValue("pedido", pedido);
        if (await cmd.ExecuteNonQueryAsync() == 0) throw new ReglaException("Ese pago ya estaba anulado.");
    }
}
