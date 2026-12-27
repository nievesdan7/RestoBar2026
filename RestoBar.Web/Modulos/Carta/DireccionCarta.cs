using System.Net.NetworkInformation;
using System.Net.Sockets;
using QRCoder;

namespace RestoBar.Web.Modulos.Carta;

/// <summary>La dirección con la que un celular llega a esta página, y su código QR.</summary>
public static class DireccionCarta
{
    /// <summary>
    /// La dirección con la que se entró a la página. "localhost" solo sirve en esta PC,
    /// así que en ese caso se cambia por la dirección de la PC en la red del local.
    /// </summary>
    public static string Sugerir(HttpRequest solicitud)
    {
        string servidor = solicitud.Host.Host;
        if (servidor is "localhost" or "127.0.0.1") servidor = EnLaRed() ?? servidor;
        return new UriBuilder(solicitud.Scheme, servidor, solicitud.Host.Port ?? -1).Uri.ToString();
    }

    /// <summary>La IPv4 de la conexión que tiene router. Las redes virtuales no suelen tenerlo.</summary>
    static string? EnLaRed() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(red => red.OperationalStatus == OperationalStatus.Up)
        .Select(red => red.GetIPProperties())
        .Where(red => red.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
        .SelectMany(red => red.UnicastAddresses)
        .FirstOrDefault(d => d.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();

    /// <summary>El código QR como dibujo SVG, nítido a cualquier tamaño.</summary>
    public static string Qr(string direccion)
    {
        using var datos = QRCodeGenerator.GenerateQrCode(direccion, QRCodeGenerator.ECCLevel.M);
        return new SvgQRCode(datos).GetGraphic(10, "#000", "#fff", sizingMode: SvgQRCode.SizingMode.ViewBoxAttribute);
    }
}
