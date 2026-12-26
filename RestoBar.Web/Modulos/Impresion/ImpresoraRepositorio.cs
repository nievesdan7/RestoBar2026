using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>Consultas SQL de impresoras (tabla aimpres).</summary>
public class ImpresoraRepositorio(NpgsqlDataSource bd)
{
    const string Seleccion =
        """
        select paimcodimp, caimnomimp, caimdesimp, caimtipcon, caimdirimp, caimpueimp, caimcolimp, caimestimp
        from aimpres

        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "paimcodimp",
        Busqueda: ["caimnomimp", "caimdirimp"],
        Orden: new()
        {
            ["nombre"] = ["lower(caimnomimp)"],
            ["destino"] = ["caimdesimp"],
            ["estado"] = ["caimestimp"]
        });

    public Task<Tabla<Impresora>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Impresora?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where paimcodimp = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    /// <summary>Impresoras habilitadas para comandas (COCINA) o recibos (CAJA).</summary>
    public async Task<List<Impresora>> ParaAsync(string destino)
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where caimdesimp = @destino and caimestimp order by caimnomimp");
        cmd.Parameters.AddWithValue("destino", destino);
        var lista = new List<Impresora>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(Leer(r));
        return lista;
    }

    /// <summary>Crea la impresora si no tiene código; si lo tiene, la modifica.</summary>
    public async Task GuardarAsync(Impresora i)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await NombreUnico.ComprobarAsync(cn, tx, "aimpres", "caimnomimp", "paimcodimp",
            i.Nombre!.Trim(), i.Codigo, "Ya existe una impresora con ese nombre.");

        bool nueva = i.Codigo == "";
        string codigo = nueva ? await Correlativo.SiguienteAsync(cn, tx, "aimpres") : i.Codigo;
        await using var cmd = new NpgsqlCommand(nueva
            ? """
              insert into aimpres (paimcodimp, caimnomimp, caimdesimp, caimtipcon, caimdirimp, caimpueimp, caimcolimp, caimestimp)
              values (@codigo, @nombre, @destino, @conexion, @direccion, @puerto, @columnas, @activa)
              """
            : """
              update aimpres set caimnomimp = @nombre, caimdesimp = @destino, caimtipcon = @conexion, caimdirimp = @direccion,
                     caimpueimp = @puerto, caimcolimp = @columnas, caimestimp = @activa
              where paimcodimp = @codigo
              """, cn, tx);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("nombre", i.Nombre.Trim());
        cmd.Parameters.AddWithValue("destino", i.Destino!);
        cmd.Parameters.AddWithValue("conexion", i.Conexion!);
        cmd.Parameters.AddWithValue("direccion", i.Direccion!.Trim());
        cmd.Parameters.AddWithValue("puerto", i.Puerto!.Value);
        cmd.Parameters.AddWithValue("columnas", i.Columnas);
        cmd.Parameters.AddWithValue("activa", i.Activa);
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
    }

    static Impresora Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Nombre = r.GetString(1),
        Destino = r.GetString(2),
        Conexion = r.GetString(3),
        Direccion = r.GetString(4),
        Puerto = r.GetInt32(5),
        Columnas = r.GetInt32(6),
        Activa = r.GetBoolean(7)
    };
}
