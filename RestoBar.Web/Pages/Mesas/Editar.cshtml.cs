using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Mesas;

namespace RestoBar.Web.Pages.Mesas;

/// <summary>Sirve para crear (sin código en la dirección) y para modificar.</summary>
public class EditarModel(MesaRepositorio mesas) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Codigo { get; set; }
    [BindProperty] public Mesa Datos { get; set; } = new();
    public bool EsNueva => string.IsNullOrEmpty(Codigo);

    public async Task<IActionResult> OnGetAsync()
    {
        if (EsNueva)
        {
            Datos.Nombre = await mesas.SiguienteNombreAsync();
            return Page();
        }
        if (await mesas.BuscarAsync(Codigo!) is not { } m) return RedirectToPage("/Mesas/Index");
        Datos = m;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Datos.Codigo = Codigo ?? "";
        try
        {
            await mesas.GuardarAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"{Datos.Nombre} fue guardada.";
        return RedirectToPage("/Mesas/Index");
    }
}
