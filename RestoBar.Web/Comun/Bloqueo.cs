using Npgsql;

namespace RestoBar.Web.Comun;

public static class Bloqueo
{
    /// <summary>
    /// Reserva una fila hasta terminar la transacción. Se hace en una instrucción aparte, ANTES de
    /// consultar lo que depende de ella: si otra persona la estaba cambiando, se espera a que
    /// termine y la consulta siguiente ya ve el resultado.
    /// </summary>
    /// <param name="tabla">Tabla y clave van escritas en el código, nunca vienen de la persona.</param>
    public static async Task FilaAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string tabla, string clave, string codigo)
    {
        await using var cmd = new NpgsqlCommand($"select 1 from {tabla} where {clave} = @codigo for update", cn, tx);
        cmd.Parameters.AddWithValue("codigo", codigo);
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Avisa que se va a modificar el stock. Sin esto, vender y modificar un producto al mismo
    /// tiempo podría dejar a las dos operaciones esperándose una a la otra.
    /// </summary>
    public static async Task StockAsync(NpgsqlConnection cn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand("lock table aproduc, aingred in row exclusive mode", cn, tx);
        await cmd.ExecuteNonQueryAsync();
    }
}
