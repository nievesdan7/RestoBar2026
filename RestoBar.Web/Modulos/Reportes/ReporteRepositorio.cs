using Npgsql;

namespace RestoBar.Web.Modulos.Reportes;

/// <summary>Consultas SQL de los reportes. Solo leen, nunca modifican.</summary>
public class ReporteRepositorio(NpgsqlDataSource bd)
{
    /// <summary>Una fila por día, también los días sin ventas, o una por mes si el rango es largo.</summary>
    public async Task<List<VentasDeFecha>> VentasAsync(Rango rango)
    {
        // Pedidos y pagos se suman por separado: unirlos directamente contaría dos veces
        // el total de un pedido que tiene dos pagos
        await using var cmd = bd.CreateCommand(
            """
            select d::date, coalesce(p.pedidos, 0), coalesce(p.vendido, 0), coalesce(g.efectivo, 0), coalesce(g.qr, 0)
            from generate_series(@desde::timestamp, @hasta::timestamp, interval '1 day') d
            left join (
                select (capefeccre - @cierre)::date fecha, count(*)::int pedidos, sum(capetotped) vendido
                from apedido
                where capeestped <> 'CANCELADO' and capefeccre >= @desde + @cierre and capefeccre < @hasta + 1 + @cierre
                group by 1) p on p.fecha = d::date
            left join (
                select (capgfeccre - @cierre)::date fecha,
                       sum(capgmonpag) filter (where capgmetpag = 'EFECTIVO') efectivo,
                       sum(capgmonpag) filter (where capgmetpag = 'QR') qr
                from apagos
                where capgestpag and capgfeccre >= @desde + @cierre and capgfeccre < @hasta + 1 + @cierre
                group by 1) g on g.fecha = d::date
            order by 1
            """);
        cmd.Parameters.AddWithValue("desde", rango.Inicio);
        cmd.Parameters.AddWithValue("hasta", rango.Fin);
        cmd.Parameters.AddWithValue("cierre", Rango.Cierre);
        var dias = new List<VentasDeFecha>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            dias.Add(new(r.GetFieldValue<DateOnly>(0), r.GetInt32(1), r.GetDecimal(2), r.GetDecimal(3), r.GetDecimal(4)));

        if (!rango.PorMes) return dias;
        return [.. dias.GroupBy(d => new DateOnly(d.Fecha.Year, d.Fecha.Month, 1)).Select(m => new VentasDeFecha(
            m.Key, m.Sum(d => d.Pedidos), m.Sum(d => d.Vendido), m.Sum(d => d.Efectivo), m.Sum(d => d.Qr)))];
    }

    /// <summary>Los 50 productos más vendidos, sin contar pedidos cancelados.</summary>
    public async Task<List<ProductoVendido>> ProductosAsync(Rango rango, bool porMonto)
    {
        await using var cmd = bd.CreateCommand(
            $"""
            select p.capdnompro, c.cacpnomcat, sum(d.cpdecanpro)::int unidades, sum(d.cpdecanpro * d.cpdepreuni) monto
            from apeddet d
            join apedido e on e.papecodped = d.fpdecodped
            join aproduc p on p.papdcodpro = d.fpdecodpro
            join acatpro c on c.pacpcodcat = p.fapdcodcat
            where e.capeestped <> 'CANCELADO' and e.capefeccre >= @desde + @cierre and e.capefeccre < @hasta + 1 + @cierre
            group by p.papdcodpro, c.pacpcodcat
            order by {(porMonto ? "monto desc, unidades desc" : "unidades desc, monto desc")}, lower(p.capdnompro)
            limit 50
            """);
        cmd.Parameters.AddWithValue("desde", rango.Inicio);
        cmd.Parameters.AddWithValue("hasta", rango.Fin);
        cmd.Parameters.AddWithValue("cierre", Rango.Cierre);
        var lista = new List<ProductoVendido>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(new(r.GetString(0), r.GetString(1), r.GetInt32(2), r.GetDecimal(3)));
        return lista;
    }

    /// <summary>Lo agotado y lo que llegó a su mínimo. Primero lo más urgente.</summary>
    public async Task<List<ArticuloBajo>> StockBajoAsync()
    {
        await using var cmd = bd.CreateCommand(
            """
            select codigo, ingrediente, nombre, unidad, hay, minimo from (
                select paigcoding codigo, true ingrediente, caignoming nombre, caigunimed unidad, caigcaning hay, caigcanmin minimo
                from aingred where caigesting
                union all
                select papdcodpro, false, capdnompro, 'UN', capdstopro, capdstomin
                from aproduc where capdestpro and capdconinv) t
            where hay <= minimo
            order by hay > 0, hay / nullif(minimo, 0), lower(nombre)
            """);
        var lista = new List<ArticuloBajo>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new(r.GetString(0), r.GetBoolean(1), r.GetString(2), r.GetString(3), r.GetDecimal(4), r.GetDecimal(5)));
        return lista;
    }
}
