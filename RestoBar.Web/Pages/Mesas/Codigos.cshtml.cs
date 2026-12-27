using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Carta;
using RestoBar.Web.Modulos.Mesas;

namespace RestoBar.Web.Pages.Mesas;

/// <summary>Una tarjeta con código QR por mesa, para imprimir. Al escanearla, el cliente pide desde su celular.</summary>
public class CodigosModel(MesaRepositorio mesas) : PageModel
{
    /// <summary>La mesa elegida, o vacío para todas.</summary>
    [BindProperty(SupportsGet = true)] public string? Mesa { get; set; }

    /// <summary>La dirección elegida de la PC. Si ya no la tiene, se usa la primera de <see cref="Redes"/>.</summary>
    [BindProperty(SupportsGet = true)] public string? Ip { get; set; }

    public List<(string Codigo, string Nombre, string Clave)> Mesas { get; private set; } = [];
    public List<RedDeLaPc> Redes { get; private set; } = [];

    /// <summary>Por dónde entran los celulares, por ejemplo http://192.168.1.10:5080/</summary>
    public string Servidor { get; private set; } = "";

    public IEnumerable<(string Nombre, string Enlace)> Tarjetas => Mesas
        .Where(m => string.IsNullOrEmpty(Mesa) || m.Codigo == Mesa)
        .Select(m => (m.Nombre, $"{Servidor}Carta/{m.Clave}"));

    public async Task OnGetAsync()
    {
        Mesas = await mesas.ClavesAsync();
        Redes = DireccionCarta.Redes();
        if (Redes.All(r => r.Ip != Ip)) Ip = Redes.FirstOrDefault()?.Ip;
        ModelState.Remove(nameof(Ip)); // para que la lista muestre la que se usa y no la que se pidió
        Servidor = new UriBuilder(Request.Scheme, Ip ?? "localhost", Request.Host.Port ?? -1).Uri.ToString();
    }

    public async Task<IActionResult> OnPostRenovarAsync()
    {
        await mesas.RenovarClavesAsync(Mesa);
        TempData["Mensaje"] = "Los códigos cambiaron. Los que estaban impresos ya no sirven: imprime los nuevos.";
        return RedirectToPage(new { Mesa, Ip });
    }
}
