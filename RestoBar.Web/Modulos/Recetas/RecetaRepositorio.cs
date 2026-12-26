using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;

namespace RestoBar.Web.Modulos.Recetas;

/// <summary>
/// Consultas SQL de recetas (tablas areceta y arecdet). La receta se crea al agregar su primer
/// ingrediente y desaparece al quitar el último, así que nunca hay recetas vacías.
/// </summary>
public class RecetaRepositorio(NpgsqlDataSource bd)
{
    const string CuantosIngredientes = "(select count(*)::int from arecdet d where d.fardcodrec = r.parecodrec)";

    /// <summary>Alcanza para lo que permita el ingrediente más escaso de la receta "r". Null si no hay receta.</summary>
    internal const string Alcanza =
        """
        (select min(floor(greatest(i.caigcaning, 0) / d.cardcaning))::int
         from arecdet d join aingred i on i.paigcoding = d.fardcoding where d.fardcodrec = r.parecodrec)
        """;

    const string Seleccion =
        $"""
        select p.papdcodpro, p.capdnompro, c.cacpnomcat, {CuantosIngredientes}, {Alcanza}
        from aproduc p
        join acatpro c on c.pacpcodcat = p.fapdcodcat
        left join areceta r on r.farecodpro = p.papdcodpro

        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "p.papdcodpro",
        Busqueda: ["p.capdnompro", "c.cacpnomcat"],
        Orden: new()
        {
            ["producto"] = ["lower(p.capdnompro)"],
            ["categoria"] = ["lower(c.cacpnomcat)", "lower(p.capdnompro)"],
            ["ingredientes"] = [CuantosIngredientes],
            ["alcanza"] = [Alcanza]
        },
        Filtro: "not p.capdconinv");

    public Task<Tabla<Receta>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    /// <summary>Null si el producto no existe o no es de los que se preparan.</summary>
    public async Task<Receta?> BuscarAsync(string producto)
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where p.papdcodpro = @producto and not p.capdconinv");
        cmd.Parameters.AddWithValue("producto", producto);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    public async Task<List<DetalleReceta>> DetalleAsync(string producto)
    {
        await using var cmd = bd.CreateCommand(
            """
            select d.pardcoddet, d.cardcaning, i.caignoming, i.caigunimed, i.caigcaning, i.caigesting
            from areceta r
            join arecdet d on d.fardcodrec = r.parecodrec
            join aingred i on i.paigcoding = d.fardcoding
            where r.farecodpro = @producto order by d.pardcoddet
            """);
        cmd.Parameters.AddWithValue("producto", producto);
        var lista = new List<DetalleReceta>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new()
            {
                Codigo = r.GetString(0),
                Cantidad = r.GetDecimal(1),
                Ingrediente = r.GetString(2),
                Unidad = r.GetString(3),
                Stock = r.GetDecimal(4),
                Activo = r.GetBoolean(5)
            });
        return lista;
    }

    /// <summary>Ingredientes habilitados que la receta todavía no tiene.</summary>
    public async Task<List<Ingrediente>> DisponiblesAsync(string producto)
    {
        await using var cmd = bd.CreateCommand(
            """
            select i.paigcoding, i.caignoming, i.caigunimed from aingred i
            where i.caigesting and not exists (
                select 1 from arecdet d join areceta r on r.parecodrec = d.fardcodrec
                where r.farecodpro = @producto and d.fardcoding = i.paigcoding)
            order by lower(i.caignoming)
            """);
        cmd.Parameters.AddWithValue("producto", producto);
        var lista = new List<Ingrediente>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new() { Codigo = r.GetString(0), Nombre = r.GetString(1), Unidad = r.GetString(2) });
        return lista;
    }

    public Task AgregarAsync(string producto, string ingrediente, decimal cantidad) =>
        CambiarAsync(producto, async (cn, tx) =>
        {
            await using (var cmd = new NpgsqlCommand(
                "select caigesting from aingred where paigcoding = @ingrediente for share", cn, tx))
            {
                cmd.Parameters.AddWithValue("ingrediente", ingrediente);
                if (await cmd.ExecuteScalarAsync() is not true)
                    throw new ReglaException("Elige un ingrediente habilitado de la lista.");
            }

            string? receta;
            await using (var cmd = new NpgsqlCommand(
                "select parecodrec from areceta where farecodpro = @producto", cn, tx))
            {
                cmd.Parameters.AddWithValue("producto", producto);
                receta = await cmd.ExecuteScalarAsync() as string;
            }
            if (receta == null)
            {
                receta = await Correlativo.SiguienteAsync(cn, tx, "areceta");
                await using var cmd = new NpgsqlCommand(
                    "insert into areceta (parecodrec, farecodpro) values (@receta, @producto)", cn, tx);
                cmd.Parameters.AddWithValue("receta", receta);
                cmd.Parameters.AddWithValue("producto", producto);
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var cmd = new NpgsqlCommand(
                """
                insert into arecdet (pardcoddet, fardcodrec, fardcoding, cardcaning)
                values (@detalle, @receta, @ingrediente, @cantidad)
                on conflict (fardcodrec, fardcoding) do nothing
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("detalle", await Correlativo.SiguienteAsync(cn, tx, "arecdet"));
                cmd.Parameters.AddWithValue("receta", receta);
                cmd.Parameters.AddWithValue("ingrediente", ingrediente);
                cmd.Parameters.AddWithValue("cantidad", cantidad);
                if (await cmd.ExecuteNonQueryAsync() == 0)
                    throw new ReglaException("Ese ingrediente ya está en la receta.");
            }
        });

    public Task GuardarCantidadesAsync(string producto, IEnumerable<DetalleReceta> detalles) =>
        CambiarAsync(producto, async (cn, tx) =>
        {
            foreach (var d in detalles)
            {
                await using var cmd = new NpgsqlCommand(
                    """
                    update arecdet d set cardcaning = @cantidad, cardfecmod = now()
                    from areceta r
                    where r.parecodrec = d.fardcodrec and r.farecodpro = @producto and d.pardcoddet = @detalle
                    """, cn, tx);
                cmd.Parameters.AddWithValue("cantidad", d.Cantidad!.Value);
                cmd.Parameters.AddWithValue("producto", producto);
                cmd.Parameters.AddWithValue("detalle", d.Codigo);
                await cmd.ExecuteNonQueryAsync();
            }
        });

    public Task QuitarAsync(string producto, string detalle) =>
        CambiarAsync(producto, async (cn, tx) =>
        {
            await using var cmd = new NpgsqlCommand(
                """
                delete from arecdet d using areceta r
                where r.parecodrec = d.fardcodrec and r.farecodpro = @producto and d.pardcoddet = @detalle
                """, cn, tx);
            cmd.Parameters.AddWithValue("producto", producto);
            cmd.Parameters.AddWithValue("detalle", detalle);
            await cmd.ExecuteNonQueryAsync();
        });

    /// <summary>
    /// Hace un cambio en la receta dentro de una transacción. Bloquea el producto para que no pase
    /// a venderse por unidad al mismo tiempo, y al final actualiza el peso total.
    /// </summary>
    async Task CambiarAsync(string producto, Func<NpgsqlConnection, NpgsqlTransaction, Task> cambio)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        await using (var cmd = new NpgsqlCommand(
            "select not capdconinv from aproduc where papdcodpro = @producto for update", cn, tx))
        {
            cmd.Parameters.AddWithValue("producto", producto);
            if (await cmd.ExecuteScalarAsync() is not true)
                throw new ReglaException("Este producto se vende por unidad y no lleva receta.");
        }

        await cambio(cn, tx);

        // El peso total suma solo lo que se mide en gramos
        await using (var cmd = new NpgsqlCommand(
            """
            delete from areceta r where r.farecodpro = @producto
                   and not exists (select 1 from arecdet d where d.fardcodrec = r.parecodrec);
            update areceta r set carefecmod = now(), carecaning = coalesce(
                   (select sum(d.cardcaning) from arecdet d join aingred i on i.paigcoding = d.fardcoding
                    where d.fardcodrec = r.parecodrec and i.caigunimed = 'GR'), 0)
            where r.farecodpro = @producto
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("producto", producto);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    static Receta Leer(NpgsqlDataReader r) => new()
    {
        Producto = r.GetString(0),
        NombreProducto = r.GetString(1),
        NombreCategoria = r.GetString(2),
        Ingredientes = r.GetInt32(3),
        Alcanza = r.IsDBNull(4) ? null : r.GetInt32(4)
    };
}
