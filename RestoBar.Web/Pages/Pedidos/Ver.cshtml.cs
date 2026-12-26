using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Pedidos;

public class VerModel(PedidoRepositorio pedidos, PagoRepositorio pagos) : AccionesDePedido(pedidos)
{
    readonly PedidoRepositorio pedidos = pedidos;

    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    public Pedido Pedido { get; private set; } = new();
    public List<Pago> Pagos { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        if (await pedidos.BuscarAsync(Codigo) is not { } pedido) return RedirectToPage("/Pedidos/Historial");
        Pedido = pedido;
        Pagos = await pagos.DePedidoAsync(Codigo);
        return Page();
    }

    public async Task<IActionResult> OnPostAnularAsync(string pago)
    {
        if (!User.IsInRole(Roles.Administrador)) return Forbid();
        return await HacerAsync(() => pagos.AnularAsync(Codigo, pago), "El pago fue anulado.");
    }
}
