using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Impresion;

namespace RestoBar.Web.Pages.Impresoras;

/// <summary>Sirve para crear (sin código en la dirección) y para modificar.</summary>
public class EditarModel(ImpresoraRepositorio impresoras, ServicioImpresion impresion) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Codigo { get; set; }
    [BindProperty] public Impresora Datos { get; set; } = new();
    public bool EsNueva => string.IsNullOrEmpty(Codigo);

    public async Task<IActionResult> OnGetAsync()
    {
        if (EsNueva) return Page();
        if (await impresoras.BuscarAsync(Codigo!) is not { } i) return RedirectToPage("/Impresoras/Index");
        Datos = i;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Datos.Codigo = Codigo ?? "";
        try
        {
            await impresoras.GuardarAsync(Datos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"La impresora {Datos.Nombre} fue guardada.";
        return RedirectToPage("/Impresoras/Index");
    }

    public async Task<IActionResult> OnPostProbarAsync()
    {
        if (await impresoras.BuscarAsync(Codigo ?? "") is not { } i) return RedirectToPage("/Impresoras/Index");

        var ticket = new Ticket("Prueba");
        ticket.Agregar("PRUEBA", estilo: Estilo.Titulo);
        ticket.Agregar(i.Nombre!, DateTime.Now.ToString("dd/MM HH:mm"));
        ticket.Separar();
        ticket.Agregar("Tildes y eñe: áéíóú ñÑ ¿? ¡!");
        ticket.Agregar("Monto a la derecha", Formato.Dinero(1234.50m), Estilo.Negrita);
        try
        {
            await impresion.EnviarAsync(i, ticket);
            TempData["Mensaje"] = "La prueba fue enviada. Revisa que el papel haya salido bien.";
        }
        catch (ReglaException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage(new { Codigo });
    }
}
