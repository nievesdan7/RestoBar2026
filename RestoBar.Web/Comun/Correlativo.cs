using Npgsql;

namespace RestoBar.Web.Comun;

/// <summary>Genera códigos como "aususis-000000000001" usando la tabla xnumcor.</summary>
public static class Correlativo
{
    /// <summary>
    /// Entrega el siguiente código. Todo ocurre en una sola instrucción SQL, así que
    /// dos personas guardando a la vez nunca reciben el mismo número.
    /// </summary>
    public static async Task<string> SiguienteAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string tabla)
    {
        await using var cmd = new NpgsqlCommand(
            """
            insert into xnumcor (pxnctipcor, cxncnumcor) values (@tabla, 1)
            on conflict (pxnctipcor) do update set cxncnumcor = xnumcor.cxncnumcor + 1
            returning cxncnumcor
            """, cn, tx);
        cmd.Parameters.AddWithValue("tabla", tabla);
        decimal numero = (decimal)(await cmd.ExecuteScalarAsync())!;
        return $"{tabla}-{numero:000000000000}";
    }
}
