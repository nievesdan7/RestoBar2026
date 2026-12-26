using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Proveedores;

/// <summary>Consultas SQL de proveedores (tabla aprovee).</summary>
public class ProveedorRepositorio(NpgsqlDataSource bd)
{
    const string Seleccion =
        """
        select papvcodpro, coalesce(capvrazsoc, ''), coalesce(capvnitpro, ''), coalesce(capvnomcon, ''),
               coalesce(capvtelcon, ''), coalesce(capvbannom, ''), coalesce(capvnumcue, ''), coalesce(capvestpro, true)
        from aprovee

        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "papvcodpro",
        Busqueda: ["capvrazsoc", "capvnitpro", "capvnomcon", "capvtelcon"],
        Orden: new()
        {
            ["nombre"] = ["lower(capvrazsoc)"],
            ["contacto"] = ["lower(capvnomcon)"],
            ["estado"] = ["capvestpro"]
        });

    public Task<Tabla<Proveedor>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Proveedor?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where papvcodpro = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    public async Task<List<Proveedor>> HabilitadosAsync()
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where capvestpro order by lower(capvrazsoc)");
        var lista = new List<Proveedor>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(Leer(r));
        return lista;
    }

    /// <summary>Crea el proveedor si no tiene código; si lo tiene, lo modifica.</summary>
    public async Task GuardarAsync(Proveedor p)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await NombreUnico.ComprobarAsync(cn, tx, "aprovee", "capvrazsoc", "papvcodpro",
            p.Nombre!.Trim(), p.Codigo, "Ya existe un proveedor con ese nombre.");

        bool nuevo = p.Codigo == "";
        string codigo = nuevo ? await Correlativo.SiguienteAsync(cn, tx, "aprovee") : p.Codigo;
        await using var cmd = new NpgsqlCommand(nuevo
            ? """
              insert into aprovee (papvcodpro, capvrazsoc, capvnitpro, capvnomcon, capvtelcon, capvbannom, capvnumcue, capvestpro)
              values (@codigo, @nombre, @nit, @contacto, @telefono, @banco, @cuenta, @activo)
              """
            : """
              update aprovee set capvrazsoc = @nombre, capvnitpro = @nit, capvnomcon = @contacto, capvtelcon = @telefono,
                     capvbannom = @banco, capvnumcue = @cuenta, capvestpro = @activo, capvfecmod = now()
              where papvcodpro = @codigo
              """, cn, tx);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("nombre", p.Nombre.Trim());
        cmd.Parameters.AddWithValue("nit", (p.Nit ?? "").Trim());
        cmd.Parameters.AddWithValue("contacto", (p.Contacto ?? "").Trim());
        cmd.Parameters.AddWithValue("telefono", (p.Telefono ?? "").Trim());
        cmd.Parameters.AddWithValue("banco", (p.Banco ?? "").Trim());
        cmd.Parameters.AddWithValue("cuenta", (p.Cuenta ?? "").Trim());
        cmd.Parameters.AddWithValue("activo", p.Activo);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }

    static Proveedor Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Nombre = r.GetString(1),
        Nit = r.GetString(2),
        Contacto = r.GetString(3),
        Telefono = r.GetString(4),
        Banco = r.GetString(5),
        Cuenta = r.GetString(6),
        Activo = r.GetBoolean(7)
    };
}
