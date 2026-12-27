using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Mermas;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Mermas;

public class NuevaModel(MermaRepositorio mermas) : PageModel
{
    [BindProperty] public FormularioMerma Datos { get; set; } = new();
    public List<ArticuloConStock> Articulos { get; private set; } = [];

    /// <param name="articulo">Ya elegido, si se viene desde ese ingrediente o producto.</param>
    public async Task OnGetAsync(string? articulo)
    {
        Datos.Envio = Guid.NewGuid();
        Datos.Articulo = articulo;
        Articulos = await mermas.ArticulosAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            try
            {
                await mermas.CrearAsync(Datos, User.Codigo());
                TempData["Mensaje"] = "La pérdida fue registrada y descontada del stock.";
                return RedirectToPage("/Mermas/Index");
            }
            catch (ReglaException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
        Articulos = await mermas.ArticulosAsync();
        return Page();
    }
}
