using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Mermas;

namespace RestoBar.Web.Pages.Mermas;

public class IndexModel(MermaRepositorio mermas) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Merma> Tabla { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        // Al abrir la lista, lo más reciente va primero
        if (Consulta.Orden == null) Consulta.Desc = true;
        Tabla = await mermas.ListarAsync(Consulta);
    }

    public async Task<IActionResult> OnPostAnularAsync(string codigo)
    {
        try
        {
            await mermas.AnularAsync(codigo);
            TempData["Mensaje"] = "La pérdida fue anulada y su stock volvió.";
        }
        catch (ReglaException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage();
    }
}
