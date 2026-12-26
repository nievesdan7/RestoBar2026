using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Mesas;

namespace RestoBar.Web.Pages.Mesas;

public class IndexModel(MesaRepositorio mesas) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Mesa> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await mesas.ListarAsync(Consulta);
}
