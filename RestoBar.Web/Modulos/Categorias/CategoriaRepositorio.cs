using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Categorias;

/// <summary>Consultas SQL de categorías (tabla acatpro).</summary>
public class CategoriaRepositorio(NpgsqlDataSource bd)
{
    const string CuantosProductos = "(select count(*)::int from aproduc p where p.fapdcodcat = c.pacpcodcat)";
    const string Seleccion = $"select c.pacpcodcat, c.cacpnomcat, c.cacpestcat, {CuantosProductos} from acatpro c";

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "c.pacpcodcat",
        Busqueda: ["c.cacpnomcat"],
        Orden: new()
        {
            ["nombre"] = ["lower(c.cacpnomcat)"],
            ["productos"] = [CuantosProductos],
            ["estado"] = ["c.cacpestcat"]
        });

    public Task<Tabla<Categoria>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Categoria?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + " where c.pacpcodcat = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    /// <summary>Categorías que se pueden elegir: las habilitadas y la que el producto ya tiene.</summary>
    public async Task<List<Categoria>> ElegiblesAsync(string? actual)
    {
        await using var cmd = bd.CreateCommand(
            Seleccion + " where c.cacpestcat or c.pacpcodcat = @actual order by lower(c.cacpnomcat)");
        cmd.Parameters.AddWithValue("actual", actual ?? "");
        var lista = new List<Categoria>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(Leer(r));
        return lista;
    }

    /// <summary>Crea la categoría si no tiene código; si lo tiene, la modifica.</summary>
    public async Task GuardarAsync(Categoria c)
    {
        string nombre = c.Nombre!.Trim();
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        await NombreUnico.ComprobarAsync(cn, tx, "acatpro", "cacpnomcat", "pacpcodcat",
            nombre, c.Codigo, "Ya existe una categoría con ese nombre.");

        bool nueva = c.Codigo == "";
        string codigo = nueva ? await Correlativo.SiguienteAsync(cn, tx, "acatpro") : c.Codigo;

        await using var cmd = new NpgsqlCommand(nueva
            ? "insert into acatpro (pacpcodcat, cacpnomcat, cacpestcat) values (@codigo, @nombre, @activa)"
            : "update acatpro set cacpnomcat = @nombre, cacpestcat = @activa where pacpcodcat = @codigo", cn, tx);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("nombre", nombre);
        cmd.Parameters.AddWithValue("activa", c.Activa);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }

    static Categoria Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Nombre = r.GetString(1),
        Activa = r.GetBoolean(2),
        Productos = r.GetInt32(3)
    };
}
