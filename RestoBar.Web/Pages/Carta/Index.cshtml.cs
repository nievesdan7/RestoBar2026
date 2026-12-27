using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Impresion;
using RestoBar.Web.Modulos.Mesas;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Pages.Carta;

/// <summary>
/// La carta para los clientes, sin iniciar sesión. /Carta solo se mira. Con la clave del QR de una
/// mesa, /Carta/{clave}, también se puede pedir, y el pedido pasa directo a cocina.
/// </summary>
[AllowAnonymous]
public class IndexModel(PedidoRepositorio pedidos, MesaRepositorio mesas, ImpresionComandas comandas) : PageModel
{
    /// <summary>Más de esto en preparación desde una misma mesa parece una broma: lo atiende el mesero.</summary>
    const int MaximoEnPreparacion = 5;
    public const int MaximoPorProducto = 20;

    [BindProperty(SupportsGet = true)] public string? Clave { get; set; }

    /// <summary>Se genera al abrir la página y viaja con el pedido, para reconocer un envío repetido.</summary>
    [BindProperty] public Guid Envio { get; set; }
    [BindProperty] public string? Observacion { get; set; }
    [BindProperty] public Dictionary<string, int?> Cantidades { get; set; } = [];

    /// <summary>Null si se entró sin QR o si su clave ya no sirve: la carta solo se mira.</summary>
    public Mesa? Mesa { get; private set; }
    public List<Pedido> Pedidos { get; private set; } = [];
    public List<IGrouping<string, ProductoEnCarta>> Categorias { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Envio = Guid.NewGuid();
        await CargarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Envio == Guid.Empty) Envio = Guid.NewGuid();
        await CargarAsync();
        if (Mesa == null || !ModelState.IsValid) return Page();

        var elegidos = Cantidades.Where(c => c.Value is not (null or 0)).ToDictionary(c => c.Key, c => c.Value!.Value);
        try
        {
            if (elegidos.Values.Any(c => c > MaximoPorProducto))
                throw new ReglaException($"Puedes pedir hasta {MaximoPorProducto} de cada producto. Para más, llama a tu mesero.");
            if (Pedidos.Count(p => p.EsDeCliente && p.Estado == EstadoPedido.EnPreparacion) >= MaximoEnPreparacion)
                throw new ReglaException("Ya tienes varios pedidos en preparación. Para pedir más, llama a tu mesero.");

            string? pedido = await pedidos.CrearAsync(Mesa.Codigo, null, Envio, Observacion, elegidos);
            if (pedido != null) await comandas.EnviarAsync(pedido);
        }
        catch (SinStockException)
        {
            // El detalle nombra ingredientes y cantidades del depósito, que no son para el cliente
            var faltan = Categorias.SelectMany(c => c).Where(p => p.Quedan < elegidos.GetValueOrDefault(p.Codigo)).Select(p => p.Nombre).ToList();
            ModelState.AddModelError("", faltan.Count > 0
                ? $"Ya no alcanza para lo que pediste de: {string.Join(", ", faltan)}. Elige menos u otro producto."
                : "No alcanza para todo tu pedido junto. Elige menos u otro producto.");
            return Page();
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = "¡Listo! Tu pedido ya está en cocina.";
        return RedirectToPage(new { Clave });
    }

    async Task CargarAsync()
    {
        Categorias = [.. (await pedidos.CartaAsync()).GroupBy(p => p.Categoria)];
        if (Clave != null) Mesa = await mesas.BuscarPorClaveAsync(Clave);
        if (Mesa != null) Pedidos = await pedidos.AbiertosDeMesaAsync(Mesa.Codigo);
    }
}
