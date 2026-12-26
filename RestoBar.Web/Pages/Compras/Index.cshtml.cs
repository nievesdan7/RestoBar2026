using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Compras;

namespace RestoBar.Web.Pages.Compras;

public class IndexModel(CompraRepositorio compras) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Compra> Tabla { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        // Al abrir la lista, lo más reciente va primero
        if (Consulta.Orden == null) Consulta.Desc = true;
        Tabla = await compras.ListarAsync(Consulta);
    }
}
