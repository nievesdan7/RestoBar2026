using Npgsql;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>Imprime sola la comanda de un pedido recién guardado, si hay una térmica para cocina.</summary>
public class ImpresionComandas(Documentos documentos, ServicioImpresion impresion)
{
    /// <summary>El pedido ya está guardado, así que nunca lanza errores: devuelve el aviso, o null si todo salió bien.</summary>
    public async Task<string?> EnviarAsync(string pedido)
    {
        try
        {
            if (await documentos.ComandaAsync(pedido) is not { } comanda) return null;
            var fallaron = await impresion.ImprimirAsync(Impresora.Cocina, comanda);
            return fallaron?.Count > 0
                ? $"La comanda no salió en {string.Join(", ", fallaron)}. Avisa a cocina o imprímela desde el pedido."
                : null;
        }
        catch (NpgsqlException)
        {
            return "El pedido se guardó, pero no se pudo preparar la comanda. Avisa a cocina.";
        }
    }
}
