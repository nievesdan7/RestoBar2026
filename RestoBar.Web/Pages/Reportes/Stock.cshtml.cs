using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Reportes;

namespace RestoBar.Web.Pages.Reportes;

public class StockModel(ReporteRepositorio reportes) : PageModel
{
    public List<ArticuloBajo> Articulos { get; private set; } = [];

    public async Task OnGetAsync() => Articulos = await reportes.StockBajoAsync();
}
