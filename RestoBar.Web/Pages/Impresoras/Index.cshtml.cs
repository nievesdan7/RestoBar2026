using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Impresion;

namespace RestoBar.Web.Pages.Impresoras;

public class IndexModel(ImpresoraRepositorio impresoras) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Impresora> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await impresoras.ListarAsync(Consulta);
}
