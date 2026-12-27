using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;

namespace RestoBar.Web.Modulos.Mermas;

/// <summary>
/// Consultas SQL de mermas (tabla amermas). Una merma solo descuenta stock: para aumentarlo está la compra.
/// </summary>
public class MermaRepositorio(NpgsqlDataSource bd)
{
    static readonly DefinicionTabla tabla = new(
        Consulta:
        """
        select m.pamrcodmer, coalesce(i.caignoming, p.capdnompro), m.camrcanmer, coalesce(i.caigunimed, 'UN'),
               m.camrmotmer, m.camrobsmer, m.camrestmer, m.camrfeccre,
               coalesce(e.capsnomper || ' ' || coalesce(e.capsapepat, ''), '')
        from amermas m
        left join aingred i on i.paigcoding = m.famrcoding
        left join aproduc p on p.papdcodpro = m.famrcodpro
        left join aususis u on u.pauscodusu = m.famrcodusu
        left join aperson e on e.papscodper = u.fauscodper

        """,
        Clave: "m.pamrcodmer",
        Busqueda: ["i.caignoming", "p.capdnompro", "m.camrmotmer", "m.camrobsmer", "e.capsnomper", "e.capsapepat"],
        Orden: new()
        {
            ["fecha"] = ["m.camrfeccre"],
            ["articulo"] = ["lower(coalesce(i.caignoming, p.capdnompro))"],
            ["motivo"] = ["m.camrmotmer"],
            ["estado"] = ["m.camrestmer"]
        });

    public Task<Tabla<Merma>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, r => new Merma(
        r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetString(3), r.GetString(4), r.GetString(5),
        r.GetBoolean(6), r.GetDateTime(7), r.GetString(8).Trim()));

    /// <summary>Ingredientes y productos por unidad que tienen algo de stock, aunque estén inhabilitados.</summary>
    public async Task<List<ArticuloConStock>> ArticulosAsync()
    {
        await using var cmd = bd.CreateCommand(
            """
            select 'I:' || paigcoding, caignoming, caigunimed, caigcaning from aingred where caigcaning > 0
            union all
            select 'P:' || papdcodpro, capdnompro, 'UN', capdstopro from aproduc where capdconinv and capdstopro > 0
            order by 2
            """);
        var lista = new List<ArticuloConStock>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(new(r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3)));
        return lista;
    }

    /// <summary>
    /// Registra la merma y descuenta el stock en una sola transacción. No permite dejarlo en negativo.
    /// Si el envío ya estaba registrado, no hace nada.
    /// </summary>
    public async Task CrearAsync(FormularioMerma f, string usuario)
    {
        bool esIngrediente = f.Articulo!.StartsWith("I:");
        if (!esIngrediente && !f.Articulo.StartsWith("P:")) throw new ReglaException("Elige qué se perdió.");
        string articulo = f.Articulo[2..];
        decimal cantidad = f.Cantidad!.Value;

        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await Bloqueo.StockAsync(cn, tx);
        await (esIngrediente
            ? Bloqueo.FilaAsync(cn, tx, "aingred", "paigcoding", articulo)
            : Bloqueo.FilaAsync(cn, tx, "aproduc", "papdcodpro", articulo));

        // Con la fila reservada, un segundo envío igual ya ve registrado al primero
        await using (var cmd = new NpgsqlCommand("select exists (select 1 from amermas where camrclaenv = @envio)", cn, tx))
        {
            cmd.Parameters.AddWithValue("envio", f.Envio.ToString());
            if (await cmd.ExecuteScalarAsync() is true) return;
        }

        await using (var cmd = new NpgsqlCommand(esIngrediente
            ? "select caigcaning, caigunimed from aingred where paigcoding = @articulo"
            : "select capdstopro::numeric, 'UN' from aproduc where papdcodpro = @articulo and capdconinv", cn, tx))
        {
            cmd.Parameters.AddWithValue("articulo", articulo);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) throw new ReglaException("Elige qué se perdió.");
            decimal hay = r.GetDecimal(0);
            if (cantidad > hay)
                throw new ReglaException($"Solo hay {Formato.Cantidad(hay)} {Ingrediente.Abreviatura(r.GetString(1))}. No se puede descontar más.");
        }
        if (!esIngrediente && cantidad % 1 != 0) throw new ReglaException("Este producto se cuenta en unidades enteras.");

        await using (var cmd = new NpgsqlCommand(
            """
            insert into amermas (pamrcodmer, famrcoding, famrcodpro, famrcodusu, camrcanmer, camrmotmer, camrobsmer, camrclaenv)
            values (@codigo, @ingrediente, @producto, @usuario, @cantidad, @motivo, @detalle, @envio)
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", await Correlativo.SiguienteAsync(cn, tx, "amermas"));
            cmd.Parameters.AddWithValue("ingrediente", esIngrediente ? articulo : DBNull.Value);
            cmd.Parameters.AddWithValue("producto", esIngrediente ? DBNull.Value : articulo);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("cantidad", cantidad);
            cmd.Parameters.AddWithValue("motivo", f.Motivo!);
            cmd.Parameters.AddWithValue("detalle", (f.Detalle ?? "").Trim());
            cmd.Parameters.AddWithValue("envio", f.Envio.ToString());
            await cmd.ExecuteNonQueryAsync();
        }
        await MoverStockAsync(cn, tx, esIngrediente ? articulo : null, esIngrediente ? null : articulo, -cantidad);
        await tx.CommitAsync();
    }

    /// <summary>Anula una merma escrita por error y devuelve exactamente lo que había descontado.</summary>
    public async Task AnularAsync(string codigo)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await Bloqueo.StockAsync(cn, tx);

        string? ingrediente, producto;
        decimal cantidad;
        // La condición del estado impide que dos personas la anulen a la vez y se devuelva doble
        await using (var cmd = new NpgsqlCommand(
            """
            update amermas set camrestmer = false, camrfecmod = now() where pamrcodmer = @codigo and camrestmer
            returning famrcoding, famrcodpro, camrcanmer
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) throw new ReglaException("Esa pérdida ya estaba anulada.");
            ingrediente = r.IsDBNull(0) ? null : r.GetString(0);
            producto = r.IsDBNull(1) ? null : r.GetString(1);
            cantidad = r.GetDecimal(2);
        }
        await MoverStockAsync(cn, tx, ingrediente, producto, cantidad);
        await tx.CommitAsync();
    }

    static async Task MoverStockAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string? ingrediente, string? producto, decimal cantidad)
    {
        await using var cmd = new NpgsqlCommand(ingrediente != null
            ? "update aingred set caigcaning = caigcaning + @cantidad where paigcoding = @articulo"
            : "update aproduc set capdstopro = capdstopro + @cantidad::int where papdcodpro = @articulo", cn, tx);
        cmd.Parameters.AddWithValue("articulo", ingrediente ?? producto!);
        cmd.Parameters.AddWithValue("cantidad", cantidad);
        await cmd.ExecuteNonQueryAsync();
    }
}
