using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Compras;

namespace RestoBar.Web.Pages.Compras;

public class VerModel(CompraRepositorio compras) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    public Compra Compra { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (await compras.BuscarAsync(Codigo) is not { } compra) return RedirectToPage("/Compras/Index");
        Compra = compra;
        return Page();
    }

    public async Task<IActionResult> OnPostAnularAsync()
    {
        try
        {
            await compras.AnularAsync(Codigo);
            TempData["Mensaje"] = "La compra fue anulada y su stock se restó.";
        }
        catch (ReglaException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage(new { Codigo });
    }
}
