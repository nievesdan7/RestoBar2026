using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Negocio;

namespace RestoBar.Web.Pages.Negocio;

public class IndexModel(NegocioRepositorio negocio) : PageModel
{
    [BindProperty] public DatosNegocio Datos { get; set; } = new();

    public async Task OnGetAsync() => Datos = await negocio.ObtenerAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await negocio.GuardarAsync(Datos);
        TempData["Mensaje"] = "Los datos del local fueron guardados.";
        return RedirectToPage();
    }
}
