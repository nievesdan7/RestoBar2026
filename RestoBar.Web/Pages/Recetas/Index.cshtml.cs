using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Recetas;

namespace RestoBar.Web.Pages.Recetas;

public class IndexModel(RecetaRepositorio recetas) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Receta> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await recetas.ListarAsync(Consulta);
}
