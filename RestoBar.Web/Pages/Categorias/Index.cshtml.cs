using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Categorias;

namespace RestoBar.Web.Pages.Categorias;

public class IndexModel(CategoriaRepositorio categorias) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Categoria> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await categorias.ListarAsync(Consulta);
}
