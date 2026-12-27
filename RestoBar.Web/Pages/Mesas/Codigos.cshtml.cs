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

    /// <summary>Por dónde entran los celulares, por ejemplo http://192.168.1.10:5080</summary>
    [BindProperty(SupportsGet = true)] public string? Direccion { get; set; }

    public List<(string Codigo, string Nombre, string Clave)> Mesas { get; private set; } = [];

    /// <summary>La dirección ya comprobada, o null si no sirve.</summary>
    public Uri? Servidor { get; private set; }

    public IEnumerable<(string Nombre, string Enlace)> Tarjetas => Servidor == null ? [] : Mesas
        .Where(m => string.IsNullOrEmpty(Mesa) || m.Codigo == Mesa)
        .Select(m => (m.Nombre, new Uri(Servidor, $"/Carta/{m.Clave}").ToString()));

    public async Task OnGetAsync()
    {
        Mesas = await mesas.ClavesAsync();
        Direccion = string.IsNullOrWhiteSpace(Direccion) ? DireccionCarta.Sugerir(Request) : Direccion.Trim();
        if (Direccion.Length <= 200 && Uri.TryCreate(Direccion, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
            Servidor = uri;
        else
            ModelState.AddModelError(nameof(Direccion), "Escribe la dirección completa, por ejemplo http://192.168.1.10:5080");
    }

    public async Task<IActionResult> OnPostRenovarAsync()
    {
        await mesas.RenovarClavesAsync(Mesa);
        TempData["Mensaje"] = "Los códigos cambiaron. Los que estaban impresos ya no sirven: imprime los nuevos.";
        return RedirectToPage(new { Mesa, Direccion });
    }
}
