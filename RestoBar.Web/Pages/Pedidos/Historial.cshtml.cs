using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Pedidos;

public class HistorialModel(PedidoRepositorio pedidos) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Pedido> Tabla { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        // Al abrir el historial, lo más reciente va primero
        if (Consulta.Orden == null) Consulta.Desc = true;
        Tabla = await pedidos.ListarAsync(Consulta);
    }
}
