using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;
using RestoBar.Web.Modulos.Recetas;

namespace RestoBar.Web.Pages.Recetas;

/// <summary>Cada botón (agregar, quitar, guardar cantidades) guarda en el momento.</summary>
public class EditarModel(RecetaRepositorio recetas) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Producto { get; set; } = "";

    public Receta Receta { get; private set; } = new();
    public List<DetalleReceta> Detalle { get; private set; } = [];
    public List<Ingrediente> Disponibles { get; private set; } = [];
    public DetalleReceta Nuevo { get; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (await recetas.BuscarAsync(Producto) is not { } receta) return RedirectToPage("/Recetas/Index");
        Receta = receta;
        Detalle = await recetas.DetalleAsync(Producto);
        Disponibles = await recetas.DisponiblesAsync(Producto);
        return Page();
    }

    public Task<IActionResult> OnPostAgregarAsync(DetalleReceta nuevo) =>
        GuardarAsync(() => recetas.AgregarAsync(Producto, nuevo.Codigo ?? "", nuevo.Cantidad!.Value), "El ingrediente fue agregado.");

    public Task<IActionResult> OnPostCantidadesAsync(List<DetalleReceta> detalle) =>
        GuardarAsync(() => recetas.GuardarCantidadesAsync(Producto, detalle), "Las cantidades fueron guardadas.");

    public Task<IActionResult> OnPostQuitarAsync(string detalle) =>
        GuardarAsync(() => recetas.QuitarAsync(Producto, detalle), "El ingrediente fue quitado.");

    async Task<IActionResult> GuardarAsync(Func<Task> cambio, string mensaje)
    {
        try
        {
            if (!ModelState.IsValid) throw new ReglaException("Escribe cantidades mayores a cero.");
            await cambio();
            TempData["Mensaje"] = mensaje;
        }
        catch (ReglaException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage(new { Producto });
    }
}
