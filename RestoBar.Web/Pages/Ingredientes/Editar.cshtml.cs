using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;

namespace RestoBar.Web.Pages.Ingredientes;

public class EditarModel(IngredienteRepositorio ingredientes) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    [BindProperty] public Ingrediente Datos { get; set; } = new();
    public AjusteStock Ajuste { get; private set; } = new();
    public string UnidadGuardada { get; private set; } = "";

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

    public async Task<IActionResult> OnPostStockAsync(AjusteStock ajuste)
    {
        string? error = ajuste.Error(soloEnteros: false)
            ?? (await ingredientes.AjustarStockAsync(Codigo, ajuste) ? null : AjusteStock.Cambio);
        TempData[error == null ? "Mensaje" : "Error"] = error ?? "El stock fue corregido.";
        return RedirectToPage(new { Codigo });
    }

    /// <summary>Lee de la base el stock y la unidad actuales, que se muestran en el ajuste.</summary>
    async Task<Ingrediente?> CargarAsync()
    {
        Ingrediente? i = await ingredientes.BuscarAsync(Codigo);
        Ajuste = new() { Mostrado = i?.Stock ?? 0 };
        UnidadGuardada = i?.Unidad ?? "";
        return i;
    }
}
