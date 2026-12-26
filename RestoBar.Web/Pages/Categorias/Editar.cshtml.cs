using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Categorias;

namespace RestoBar.Web.Pages.Categorias;

/// <summary>Sirve para crear (sin código en la dirección) y para modificar.</summary>
public class EditarModel(CategoriaRepositorio categorias) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Codigo { get; set; }
    [BindProperty] public Categoria Datos { get; set; } = new();
    public bool EsNueva => string.IsNullOrEmpty(Codigo);

    public async Task<IActionResult> OnGetAsync()
    {
        if (EsNueva) return Page();
        if (await categorias.BuscarAsync(Codigo!) is not { } c) return RedirectToPage("/Categorias/Index");
        Datos = c;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Datos.Codigo = Codigo ?? "";
        try
        {
            await categorias.GuardarAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"La categoría {Datos.Nombre} fue guardada.";
        return RedirectToPage("/Categorias/Index");
    }
}
