using Npgsql;

namespace RestoBar.Web.Modulos.Negocio;

/// <summary>Consultas SQL de los datos del local (tabla anegoci).</summary>
public class NegocioRepositorio(NpgsqlDataSource bd, IConfiguration configuracion)
{
    // El nombre sale en todas las páginas: se recuerda para no consultarlo cada vez
    string? nombre;

    public async Task<DatosNegocio> ObtenerAsync()
    {
        await using var cmd = bd.CreateCommand(
            "select cangnomneg, cangdirneg, cangtelneg, cangnitneg, cangpieneg from anegoci");
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return new() { Nombre = NombreInicial };
        nombre = r.GetString(0);
        return new()
        {
            Nombre = nombre,
            Direccion = r.GetString(1),
            Telefono = r.GetString(2),
            Nit = r.GetString(3),
            Pie = r.GetString(4)
        };
    }

    public async Task GuardarAsync(DatosNegocio n)
    {
        await using var cmd = bd.CreateCommand(
            """
            insert into anegoci (cangnomneg, cangdirneg, cangtelneg, cangnitneg, cangpieneg)
            values (@nombre, @direccion, @telefono, @nit, @pie)
            on conflict (pangcodneg) do update set cangnomneg = excluded.cangnomneg, cangdirneg = excluded.cangdirneg,
                cangtelneg = excluded.cangtelneg, cangnitneg = excluded.cangnitneg, cangpieneg = excluded.cangpieneg
            """);
        cmd.Parameters.AddWithValue("nombre", n.Nombre!.Trim());
        cmd.Parameters.AddWithValue("direccion", (n.Direccion ?? "").Trim());
        cmd.Parameters.AddWithValue("telefono", (n.Telefono ?? "").Trim());
        cmd.Parameters.AddWithValue("nit", (n.Nit ?? "").Trim());
        cmd.Parameters.AddWithValue("pie", (n.Pie ?? "").Trim());
        await cmd.ExecuteNonQueryAsync();
        nombre = n.Nombre.Trim();
    }

    /// <summary>
    /// Nombre para el encabezado. Nunca falla: si la base no responde se usa el de
    /// appsettings.json, porque la página de error también lo muestra.
    /// </summary>
    public async Task<string> NombreAsync()
    {
        if (nombre != null) return nombre;
        try
        {
            return (await ObtenerAsync()).Nombre!;
        }
        catch (NpgsqlException)
        {
            return NombreInicial;
        }
    }

    string NombreInicial => configuracion["Negocio:Nombre"] ?? "RestoBar";
}
