using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Proveedores;

namespace RestoBar.Web.Pages.Proveedores;

public class IndexModel(ProveedorRepositorio proveedores) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Proveedor> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await proveedores.ListarAsync(Consulta);
}
