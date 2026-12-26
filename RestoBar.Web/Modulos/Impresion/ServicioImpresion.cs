using System.Net.Sockets;
using System.Runtime.Versioning;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>
/// Envía tickets a las impresoras térmicas desde la PC servidor, sin ventana del navegador.
/// Por eso un mesero puede pedir desde su celular y la comanda sale en la cocina.
/// </summary>
public class ServicioImpresion(ImpresoraRepositorio impresoras, ILogger<ServicioImpresion> registro)
{
    static readonly TimeSpan espera = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Imprime en todas las impresoras de ese destino. No lanza errores: una impresora
    /// apagada no debe impedir que se registre un pedido.
    /// </summary>
    /// <returns>Null si no hay impresoras; si las hay, los nombres de las que fallaron.</returns>
    public async Task<List<string>?> ImprimirAsync(string destino, Ticket ticket)
    {
        var lista = await impresoras.ParaAsync(destino);
        if (lista.Count == 0) return null;

        var fallaron = new List<string>();
        foreach (var i in lista)
        {
            try
            {
                await EnviarAsync(i, ticket);
            }
            catch (ReglaException)
            {
                fallaron.Add(i.Nombre!);
            }
        }
        return fallaron;
    }

    /// <summary>Imprime en una impresora y explica el problema si no se puede.</summary>
    public async Task EnviarAsync(Impresora i, Ticket ticket)
    {
        byte[] datos = EscPos.Convertir(ticket, i.Columnas);
        try
        {
            if (i.Conexion == Impresora.Red) await EnviarPorRedAsync(i, datos);
            else if (OperatingSystem.IsWindows()) await EnviarPorWindowsAsync(i, ticket.Nombre, datos);
            else throw new InvalidOperationException("Esta conexión solo funciona si el servidor usa Windows.");
        }
        catch (Exception ex) when (ex is not ReglaException)
        {
            registro.LogWarning(ex, "No se pudo imprimir {Ticket} en {Impresora}", ticket.Nombre, i.Nombre);
            throw new ReglaException($"La impresora {i.Nombre} no respondió. Comprueba que esté encendida, con papel y conectada.");
        }
    }

    [SupportedOSPlatform("windows")]
    static Task EnviarPorWindowsAsync(Impresora i, string titulo, byte[] datos) =>
        Task.Run(() => ImpresoraWindows.Enviar(i.Direccion!, titulo, datos));

    static async Task EnviarPorRedAsync(Impresora i, byte[] datos)
    {
        using var limite = new CancellationTokenSource(espera);
        using var conexion = new TcpClient();
        await conexion.ConnectAsync(i.Direccion!, i.Puerto!.Value, limite.Token);
        await conexion.GetStream().WriteAsync(datos, limite.Token);
        conexion.Client.Shutdown(SocketShutdown.Send); // avisa que ya no hay más datos
    }
}
