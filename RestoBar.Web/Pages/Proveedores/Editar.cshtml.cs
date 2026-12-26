using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Proveedores;

namespace RestoBar.Web.Pages.Proveedores;

/// <summary>Sirve para crear (sin código en la dirección) y para modificar.</summary>
public class EditarModel(ProveedorRepositorio proveedores) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Codigo { get; set; }
    [BindProperty] public Proveedor Datos { get; set; } = new();
    public bool EsNuevo => string.IsNullOrEmpty(Codigo);

    public async Task<IActionResult> OnGetAsync()
    {
        if (EsNuevo) return Page();
        if (await proveedores.BuscarAsync(Codigo!) is not { } p) return RedirectToPage("/Proveedores/Index");
        Datos = p;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Datos.Codigo = Codigo ?? "";
        try
        {
            await proveedores.GuardarAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"{Datos.Nombre} fue guardado.";
        return RedirectToPage("/Proveedores/Index");
    }
}
