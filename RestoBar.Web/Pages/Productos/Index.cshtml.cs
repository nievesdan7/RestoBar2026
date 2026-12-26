using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Productos;

namespace RestoBar.Web.Pages.Productos;

public class IndexModel(ProductoRepositorio productos) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Producto> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await productos.ListarAsync(Consulta);
}
