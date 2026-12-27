using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;

namespace RestoBar.Web.Pages.Ingredientes;

public class NuevoModel(IngredienteRepositorio ingredientes) : PageModel
{
    [BindProperty] public Ingrediente Datos { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Datos.Activo = true;
        try
        {
            await ingredientes.CrearAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"{Datos.Nombre} fue creado con stock 0. Para aumentarlo, registra una compra.";
        return RedirectToPage("/Ingredientes/Index");
    }
}
