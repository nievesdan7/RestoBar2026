using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Pedidos;

/// <summary>Todas las mesas del local, con lo que debe cada una.</summary>
public class IndexModel(PedidoRepositorio pedidos) : PageModel
{
    public List<MesaEnSala> Mesas { get; private set; } = [];

    public async Task OnGetAsync() => Mesas = await pedidos.SalaAsync();
}
