using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Pedidos;

public class CocinaModel(PedidoRepositorio pedidos) : AccionesDePedido(pedidos)
{
    readonly PedidoRepositorio pedidos = pedidos;
    public List<Pedido> Pedidos { get; private set; } = [];

    public async Task OnGetAsync() => Pedidos = await pedidos.EnPreparacionAsync();
}
