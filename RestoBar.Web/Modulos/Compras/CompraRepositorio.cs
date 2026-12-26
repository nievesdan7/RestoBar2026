using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Compras;

/// <summary>Consultas SQL de compras (tablas acompra y acomdet).</summary>
public class CompraRepositorio(NpgsqlDataSource bd)
{
    const string Seleccion =
        """
        select c.pacmcodcom, coalesce(v.capvrazsoc, ''), c.cacmnumfac, c.cacmfeccom, c.cacmtotcom, c.cacmestcom, c.cacmfeccre,
               coalesce(e.capsnomper || ' ' || coalesce(e.capsapepat, ''), '')
        from acompra c
        join aprovee v on v.papvcodpro = c.facmcodpro
        left join aususis u on u.pauscodusu = c.facmcodusu
        left join aperson e on e.papscodper = u.fauscodper

        """;

    /// <summary>Permite buscar una compra por lo que se compró.</summary>
    const string Articulos =
        """
        (select string_agg(coalesce(i.caignoming, p.capdnompro), ' ') from acomdet d
         left join aingred i on i.paigcoding = d.facdcoding
         left join aproduc p on p.papdcodpro = d.facdcodpro where d.facdcodcom = c.pacmcodcom)
        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "c.pacmcodcom",
        Busqueda: ["ltrim(substr(c.pacmcodcom, 9), '0')", "v.capvrazsoc", "c.cacmnumfac", Articulos],
        Orden: new()
        {
            ["fecha"] = ["c.cacmfeccom", "c.pacmcodcom"],
            ["proveedor"] = ["lower(v.capvrazsoc)"],
            ["total"] = ["c.cacmtotcom"],
            ["estado"] = ["c.cacmestcom"]
        });

    public Task<Tabla<Compra>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Compra?> BuscarAsync(string codigo)
    {
        await using var cn = await bd.OpenConnectionAsync();
        Compra compra;
        await using (var cmd = new NpgsqlCommand(Seleccion + "where c.pacmcodcom = @codigo", cn))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;
            compra = Leer(r);
        }
        await using (var cmd = new NpgsqlCommand(
            """
            select coalesce(i.caignoming, p.capdnompro), d.cacdcancom, coalesce(i.caigunimed, 'UN'), d.cacdsubtot
            from acomdet d
            left join aingred i on i.paigcoding = d.facdcoding
            left join aproduc p on p.papdcodpro = d.facdcodpro
            where d.facdcodcom = @codigo order by d.pacdcoddet
            """, cn))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                compra.Lineas.Add(new(r.GetString(0), r.GetDecimal(1), r.GetString(2), r.GetDecimal(3)));
        }
        return compra;
    }

    /// <summary>Ingredientes y productos por unidad habilitados. Los que se preparan no se compran.</summary>
    public async Task<List<Articulo>> ArticulosAsync()
    {
        await using var cmd = bd.CreateCommand(
            """
            select 'I:' || paigcoding, caignoming, caigunimed from aingred where caigesting
            union all
            select 'P:' || papdcodpro, capdnompro, 'UN' from aproduc where capdestpro and capdconinv
            order by 2
            """);
        var lista = new List<Articulo>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(new(r.GetString(0), r.GetString(1), r.GetString(2)));
        return lista;
    }

    // ----- Registrar -------------------------------------------------------

    record Linea(string Codigo, bool EsIngrediente, UnidadCompra Unidad, decimal Cantidad, decimal Pagado);

    /// <summary>
    /// Registra la compra y aumenta el stock en una sola transacción: o se guarda todo, o nada.
    /// </summary>
    /// <returns>El código de la compra, o null si este envío ya estaba registrado.</returns>
    public async Task<string?> CrearAsync(FormularioCompra f, string usuario)
    {
        if (f.Fecha > DateOnly.FromDateTime(DateTime.Now)) throw new ReglaException("La fecha no puede ser futura.");
        if (f.Fecha < new DateOnly(2000, 1, 1)) throw new ReglaException("Revisa el año de la fecha.");
        List<Linea> lineas = Revisar(f.Lineas);

        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        await using (var cmd = new NpgsqlCommand("select exists (select 1 from acompra where cacmclaenv = @envio)", cn, tx))
        {
            cmd.Parameters.AddWithValue("envio", f.Envio.ToString());
            if ((bool)(await cmd.ExecuteScalarAsync())!) return null;
        }

        await Bloqueo.StockAsync(cn, tx);

        await using (var cmd = new NpgsqlCommand("select capvestpro from aprovee where papvcodpro = @proveedor for share", cn, tx))
        {
            cmd.Parameters.AddWithValue("proveedor", f.Proveedor!);
            if (await cmd.ExecuteScalarAsync() is not true) throw new ReglaException("Elige un proveedor habilitado.");
        }

        await ComprobarArticulosAsync(cn, tx, lineas);

        string codigo = await Correlativo.SiguienteAsync(cn, tx, "acompra");
        try
        {
            await using var cmd = new NpgsqlCommand(
                """
                insert into acompra (pacmcodcom, facmcodpro, facmcodusu, cacmnumfac, cacmfeccom, cacmtotcom, cacmclaenv)
                values (@codigo, @proveedor, @usuario, @comprobante, @fecha, @total, @envio)
                """, cn, tx);
            cmd.Parameters.AddWithValue("codigo", codigo);
            cmd.Parameters.AddWithValue("proveedor", f.Proveedor!);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("comprobante", (f.Comprobante ?? "").Trim());
            cmd.Parameters.AddWithValue("fecha", f.Fecha!.Value);
            cmd.Parameters.AddWithValue("total", lineas.Sum(l => l.Pagado));
            cmd.Parameters.AddWithValue("envio", f.Envio.ToString());
            await cmd.ExecuteNonQueryAsync();
        }
        catch (PostgresException ex) when (ex.ConstraintName == "uq_acompra_envio")
        {
            return null; // el mismo envío llegó dos veces a la vez y el otro ya lo guardó
        }

        foreach (var l in lineas)
        {
            await using var cmd = new NpgsqlCommand(
                """
                insert into acomdet (pacdcoddet, facdcodcom, facdcoding, facdcodpro, cacdcancom, cacdpreuni, cacdsubtot)
                values (@linea, @compra, @ingrediente, @producto, @cantidad, @precio, @subtotal)
                """, cn, tx);
            cmd.Parameters.AddWithValue("linea", await Correlativo.SiguienteAsync(cn, tx, "acomdet"));
            cmd.Parameters.AddWithValue("compra", codigo);
            cmd.Parameters.AddWithValue("ingrediente", l.EsIngrediente ? l.Codigo : DBNull.Value);
            cmd.Parameters.AddWithValue("producto", l.EsIngrediente ? DBNull.Value : l.Codigo);
            cmd.Parameters.AddWithValue("cantidad", l.Cantidad);
            cmd.Parameters.AddWithValue("precio", l.Pagado / l.Cantidad);
            cmd.Parameters.AddWithValue("subtotal", l.Pagado);
            await cmd.ExecuteNonQueryAsync();
        }

        await MoverStockAsync(cn, tx, codigo, "+");
        await tx.CommitAsync();
        return codigo;
    }

    /// <summary>Revisa lo escrito y convierte cada cantidad a la unidad del stock: 2 kilos pasan a 2000 gramos.</summary>
    static List<Linea> Revisar(List<LineaFormulario> escritas)
    {
        var lineas = new List<Linea>();
        for (int i = 0; i < escritas.Count; i++)
        {
            var e = escritas[i];
            if (e.EstaVacia) continue;

            string donde = $"Línea {i + 1}: ";
            string articulo = e.Articulo ?? "";
            if (!articulo.StartsWith("I:") && !articulo.StartsWith("P:"))
                throw new ReglaException(donde + "elige qué compraste.");
            if (!UnidadCompra.Todas.TryGetValue(e.Unidad ?? "", out var unidad))
                throw new ReglaException(donde + "elige la unidad.");
            if (e.Cantidad is not (> 0 and <= 9_999_999))
                throw new ReglaException(donde + "escribe una cantidad mayor a cero.");
            if (e.Pagado is not (>= 0 and <= 9_999_999))
                throw new ReglaException(donde + "escribe cuánto pagaste.");

            decimal cantidad = e.Cantidad.Value * unidad.Factor;
            bool esIngrediente = articulo.StartsWith("I:");
            if (cantidad > 9_999_999) throw new ReglaException(donde + "la cantidad es demasiado grande.");
            if (decimal.Round(cantidad, esIngrediente ? 2 : 0) != cantidad)
                throw new ReglaException(donde + (esIngrediente ? "la cantidad tiene demasiados decimales." : "este producto se cuenta en unidades enteras."));
            if (decimal.Round(e.Pagado.Value, 2) != e.Pagado)
                throw new ReglaException(donde + "el monto admite hasta dos decimales.");

            lineas.Add(new(articulo[2..], esIngrediente, unidad, cantidad, e.Pagado.Value));
        }
        return lineas.Count > 0 ? lineas : throw new ReglaException("Agrega al menos un producto o ingrediente.");
    }

    /// <summary>Reserva los artículos y confirma que sigan habilitados y en la misma unidad.</summary>
    static async Task ComprobarArticulosAsync(NpgsqlConnection cn, NpgsqlTransaction tx, List<Linea> lineas)
    {
        var unidades = new Dictionary<(string, bool), string>();
        // Primero productos y después ingredientes, igual que los pedidos, para que nunca se esperen entre sí
        await using (var cmd = new NpgsqlCommand(
            """
            select papdcodpro from aproduc where papdcodpro = any(@productos) and capdestpro and capdconinv
            order by papdcodpro for update;
            select paigcoding, caigunimed from aingred where paigcoding = any(@ingredientes) and caigesting
            order by paigcoding for update
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("productos", lineas.Where(l => !l.EsIngrediente).Select(l => l.Codigo).ToArray());
            cmd.Parameters.AddWithValue("ingredientes", lineas.Where(l => l.EsIngrediente).Select(l => l.Codigo).ToArray());
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) unidades[(r.GetString(0), false)] = "UN";
            await r.NextResultAsync();
            while (await r.ReadAsync()) unidades[(r.GetString(0), true)] = r.GetString(1);
        }
        foreach (var l in lineas)
        {
            if (!unidades.TryGetValue((l.Codigo, l.EsIngrediente), out string? unidad))
                throw new ReglaException("Uno de los artículos ya no está habilitado. Revisa la compra.");
            if (unidad != l.Unidad.Base)
                throw new ReglaException("Una de las unidades no corresponde a su ingrediente o producto. Revisa la compra.");
        }
    }

    // ----- Anular ----------------------------------------------------------

    /// <summary>Anula la compra y resta lo que había sumado. No se permite si ya se usó una parte.</summary>
    public async Task AnularAsync(string codigo)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await Bloqueo.StockAsync(cn, tx);

        // El bloqueo de la fila impide que dos personas la anulen a la vez y se reste doble
        await Bloqueo.FilaAsync(cn, tx, "acompra", "pacmcodcom", codigo);
        await using (var cmd = new NpgsqlCommand("select cacmestcom from acompra where pacmcodcom = @codigo", cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            if (await cmd.ExecuteScalarAsync() is not true) throw new ReglaException("Esa compra ya estaba anulada.");
        }

        await using (var cmd = new NpgsqlCommand(
            """
            select 1 from aproduc where papdcodpro in (select facdcodpro from acomdet where facdcodcom = @codigo)
            order by papdcodpro for update;
            select 1 from aingred where paigcoding in (select facdcoding from acomdet where facdcodcom = @codigo)
            order by paigcoding for update;
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await cmd.ExecuteNonQueryAsync();
        }

        var usados = new List<string>();
        await using (var cmd = new NpgsqlCommand(
            """
            select coalesce(i.caignoming, p.capdnompro)
            from acomdet d
            left join aingred i on i.paigcoding = d.facdcoding
            left join aproduc p on p.papdcodpro = d.facdcodpro
            where d.facdcodcom = @codigo
            group by i.paigcoding, p.papdcodpro
            having coalesce(i.caigcaning, p.capdstopro) < sum(d.cacdcancom)
            order by 1
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) usados.Add(r.GetString(0));
        }
        if (usados.Count > 0)
            throw new ReglaException($"No se puede anular porque ya se usó parte de lo comprado: {string.Join(", ", usados)}.");

        await MoverStockAsync(cn, tx, codigo, "-");
        await using (var cmd = new NpgsqlCommand(
            "update acompra set cacmestcom = false, cacmfecmod = now() where pacmcodcom = @codigo", cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    /// <summary>Suma ("+") o resta ("-") al stock lo que dice el detalle de esa compra.</summary>
    static async Task MoverStockAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string compra, string signo)
    {
        await using var cmd = new NpgsqlCommand(
            $"""
            update aproduc set capdstopro = capdstopro {signo} t.cantidad
            from (select facdcodpro, sum(cacdcancom)::int cantidad from acomdet
                  where facdcodcom = @compra and facdcodpro is not null group by 1) t
            where papdcodpro = t.facdcodpro;
            update aingred set caigcaning = caigcaning {signo} t.cantidad
            from (select facdcoding, sum(cacdcancom) cantidad from acomdet
                  where facdcodcom = @compra and facdcoding is not null group by 1) t
            where paigcoding = t.facdcoding;
            """, cn, tx);
        cmd.Parameters.AddWithValue("compra", compra);
        await cmd.ExecuteNonQueryAsync();
    }

    static Compra Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Proveedor = r.GetString(1),
        Comprobante = r.GetString(2),
        Fecha = r.GetFieldValue<DateOnly>(3),
        Total = r.GetDecimal(4),
        Valida = r.GetBoolean(5),
        Registrada = r.GetDateTime(6),
        Usuario = r.GetString(7).Trim()
    };
}
