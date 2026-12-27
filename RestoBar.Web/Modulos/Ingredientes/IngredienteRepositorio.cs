using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Ingredientes;

/// <summary>Consultas SQL de ingredientes (tabla aingred).</summary>
public class IngredienteRepositorio(NpgsqlDataSource bd)
{
    const string CuantasRecetas = "(select count(*)::int from arecdet d where d.fardcoding = i.paigcoding)";
    const string Seleccion =
        $"select i.paigcoding, i.caignoming, i.caigunimed, i.caigcaning, i.caigesting, {CuantasRecetas}, i.caigcanmin from aingred i";

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "i.paigcoding",
        Busqueda: ["i.caignoming"],
        Orden: new()
        {
            ["nombre"] = ["lower(i.caignoming)"],
            ["stock"] = ["i.caigcaning"],
            ["recetas"] = [CuantasRecetas],
            ["estado"] = ["i.caigesting"]
        });

    public Task<Tabla<Ingrediente>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Ingrediente?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + " where i.paigcoding = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    public async Task CrearAsync(Ingrediente i)
    {
        string nombre = i.Nombre!.Trim();
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await ComprobarNombreAsync(cn, tx, nombre, "");

        await using var cmd = new NpgsqlCommand(
            """
            insert into aingred (paigcoding, caignoming, caigunimed, caigcaning, caigcanmin, caigesting)
            values (@codigo, @nombre, @unidad, @stock, @minimo, @activo)
            """, cn, tx);
        cmd.Parameters.AddWithValue("codigo", await Correlativo.SiguienteAsync(cn, tx, "aingred"));
        cmd.Parameters.AddWithValue("nombre", nombre);
        cmd.Parameters.AddWithValue("unidad", i.Unidad!);
        cmd.Parameters.AddWithValue("stock", i.Stock ?? 0);
        cmd.Parameters.AddWithValue("minimo", i.Minimo ?? 0);
        cmd.Parameters.AddWithValue("activo", i.Activo);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }

    /// <summary>Cambia nombre, unidad y estado. El stock no se toca aquí.</summary>
    public async Task ModificarAsync(Ingrediente i)
    {
        string nombre = i.Nombre!.Trim();
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await ComprobarNombreAsync(cn, tx, nombre, i.Codigo);

        // Si 200 gramos pasaran a ser 200 unidades, las recetas y las compras quedarían mal
        await Bloqueo.FilaAsync(cn, tx, "aingred", "paigcoding", i.Codigo);
        await using (var cmd = new NpgsqlCommand(
            $"""
            select i.caigunimed <> @unidad and ({CuantasRecetas} > 0
                   or exists (select 1 from acomdet d where d.facdcoding = i.paigcoding))
            from aingred i where i.paigcoding = @codigo
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", i.Codigo);
            cmd.Parameters.AddWithValue("unidad", i.Unidad!);
            if (await cmd.ExecuteScalarAsync() is true)
                throw new ReglaException("No se puede cambiar la unidad porque ya hay recetas o compras de este ingrediente.");
        }

        await using (var cmd = new NpgsqlCommand(
            """
            update aingred set caignoming = @nombre, caigunimed = @unidad, caigcanmin = @minimo, caigesting = @activo, caigfecmod = now()
            where paigcoding = @codigo
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", i.Codigo);
            cmd.Parameters.AddWithValue("nombre", nombre);
            cmd.Parameters.AddWithValue("unidad", i.Unidad!);
            cmd.Parameters.AddWithValue("minimo", i.Minimo ?? 0);
            cmd.Parameters.AddWithValue("activo", i.Activo);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    /// <summary>Devuelve false si el stock ya no era el que se veía en pantalla.</summary>
    public async Task<bool> AjustarStockAsync(string codigo, AjusteStock ajuste)
    {
        await using var cmd = bd.CreateCommand(
            """
            update aingred set caigcaning = @contado, caigfecmod = now()
            where paigcoding = @codigo and caigcaning = @mostrado
            """);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("contado", ajuste.Contado!.Value);
        cmd.Parameters.AddWithValue("mostrado", ajuste.Mostrado);
        return await cmd.ExecuteNonQueryAsync() == 1;
    }

    static Task ComprobarNombreAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string nombre, string codigo) =>
        NombreUnico.ComprobarAsync(cn, tx, "aingred", "caignoming", "paigcoding",
            nombre, codigo, "Ya existe un ingrediente con ese nombre.");

    static Ingrediente Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Nombre = r.GetString(1),
        Unidad = r.GetString(2),
        Stock = r.GetDecimal(3),
        Activo = r.GetBoolean(4),
        Recetas = r.GetInt32(5),
        Minimo = r.GetDecimal(6)
    };
}
