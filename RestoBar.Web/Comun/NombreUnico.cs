using Npgsql;

namespace RestoBar.Web.Comun;

public static class NombreUnico
{
    /// <summary>
    /// Falla si otro registro ya usa ese valor, sin distinguir mayúsculas. El bloqueo dura hasta terminar
    /// la transacción: si dos personas guardan lo mismo a la vez, la segunda espera y recibe el aviso.
    /// </summary>
    /// <param name="tabla">Tabla y columnas van escritas en el código, nunca vienen de la persona.</param>
    public static async Task ComprobarAsync(NpgsqlConnection cn, NpgsqlTransaction tx,
        string tabla, string columna, string clave, string valor, string codigoPropio, string mensaje)
    {
        await using var cmd = new NpgsqlCommand(
            $"""
            lock table {tabla} in share row exclusive mode;
            select exists (select 1 from {tabla} where lower({columna}) = lower(@valor) and {clave} <> @codigo)
            """, cn, tx);
        cmd.Parameters.AddWithValue("valor", valor);
        cmd.Parameters.AddWithValue("codigo", codigoPropio);
        if ((bool)(await cmd.ExecuteScalarAsync())!) throw new ReglaException(mensaje);
    }
}
