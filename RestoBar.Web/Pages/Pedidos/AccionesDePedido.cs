using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Pedidos;

/// <summary>Botones Entregado y Cancelar, que comparten la mesa y la cocina.</summary>
public abstract class AccionesDePedido(PedidoRepositorio pedidos) : PageModel
{
    public Task<IActionResult> OnPostEntregarAsync(string pedido) =>
        HacerAsync(() => pedidos.EntregarAsync(pedido), "El pedido fue entregado.");

    public Task<IActionResult> OnPostCancelarAsync(string pedido) =>
        HacerAsync(() => pedidos.CancelarAsync(pedido), "El pedido fue cancelado y su stock devuelto.");

    /// <summary>Ejecuta la acción, prepara el aviso y vuelve a la misma página.</summary>
    protected async Task<IActionResult> HacerAsync(Func<Task> accion, string mensaje)
    {
        try
        {
            await accion();
            TempData["Mensaje"] = mensaje;
        }
        catch (ReglaException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToPage(RouteData.Values);
    }
}
