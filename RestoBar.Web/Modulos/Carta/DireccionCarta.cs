using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using QRCoder;

namespace RestoBar.Web.Modulos.Carta;

/// <summary>Una dirección de esta PC, con el nombre de su conexión: "10.0.0.5" y "Wi-Fi".</summary>
public record RedDeLaPc(string Ip, string Conexion);

/// <summary>La dirección con la que un celular llega a esta página, y su código QR.</summary>
public static class DireccionCarta
{
    // Conexiones que crean otros programas: un celular del local no llega por ahí
    static readonly string[] virtuales =
        ["virtual", "vmware", "hyper-v", "vpn", "tap-", "tunnel", "wireguard", "hamachi", "zerotier", "tailscale", "docker"];

    /// <summary>
    /// Las direcciones que muestra ipconfig, consultadas en este momento. La primera es la más probable:
    /// la de una conexión real y no virtual, con router, y que Windows esté usando para salir.
    /// </summary>
    public static List<RedDeLaPc> Redes()
    {
        string? deSalida = DeSalida();
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(red => red.OperationalStatus == OperationalStatus.Up && red.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(red =>
            {
                var datos = red.GetIPProperties();
                bool conRouter = datos.GatewayAddresses.Any(g =>
                    g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any));
                bool esVirtual = virtuales.Any(v => $"{red.Name} {red.Description}".Contains(v, StringComparison.OrdinalIgnoreCase));
                return datos.UnicastAddresses
                    .Where(d => d.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(d => (Red: new RedDeLaPc(d.Address.ToString(), red.Name), conRouter, esVirtual));
            })
            .Where(r => !r.Red.Ip.StartsWith("169.254.")) // la que Windows se inventa cuando no hay red
            .OrderBy(r => r.esVirtual).ThenByDescending(r => r.conRouter).ThenByDescending(r => r.Red.Ip == deSalida)
            .Select(r => r.Red).ToList();
    }

    /// <summary>La dirección que Windows usaría para salir de la PC. Solo lo pregunta: no envía nada.</summary>
    static string? DeSalida()
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            s.Connect("8.8.8.8", 53);
            return ((IPEndPoint)s.LocalEndPoint!).Address.ToString();
        }
        catch (SocketException)
        {
            return null;
        }
    }

    /// <summary>El código QR como dibujo SVG, nítido a cualquier tamaño.</summary>
    public static string Qr(string direccion)
    {
        using var datos = QRCodeGenerator.GenerateQrCode(direccion, QRCodeGenerator.ECCLevel.M);
        return new SvgQRCode(datos).GetGraphic(10, "#000", "#fff", sizingMode: SvgQRCode.SizingMode.ViewBoxAttribute);
    }
}
