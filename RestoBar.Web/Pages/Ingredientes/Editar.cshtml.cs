using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;
using RestoBar.Web.Modulos.Mermas;

namespace RestoBar.Web.Pages.Ingredientes;

public class EditarModel(IngredienteRepositorio ingredientes) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    [BindProperty] public Ingrediente Datos { get; set; } = new();
    public ArticuloConStock Stock { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        if (await CargarAsync() is not { } i) return RedirectToPage("/Ingredientes/Index");
        Datos = i;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await CargarAsync() is null) return RedirectToPage("/Ingredientes/Index");
        if (!ModelState.IsValid) return Page();
        Datos.Codigo = Codigo;
        try
        {
            await ingredientes.ModificarAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"Los cambios de {Datos.Nombre} fueron guardados.";
        return RedirectToPage("/Ingredientes/Index");
    }

    /// <summary>Lee de la base el stock y la unidad actuales, que se muestran debajo del formulario.</summary>
    async Task<Ingrediente?> CargarAsync()
    {
        Ingrediente? i = await ingredientes.BuscarAsync(Codigo);
        if (i != null) Stock = new($"I:{i.Codigo}", i.Nombre!, i.Unidad!, i.Stock);
        return i;
    }
}
