using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Impresion;
using RestoBar.Web.Modulos.Mesas;
using RestoBar.Web.Modulos.Pedidos;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Pedidos;

/// <summary>La carta con contadores, pensada para tomar el pedido desde el celular.</summary>
public class NuevoModel(
    PedidoRepositorio pedidos, MesaRepositorio mesas, Documentos documentos, ServicioImpresion impresion) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Mesa { get; set; } = "";

    /// <summary>Se genera al abrir la página y viaja con el pedido, para reconocer un envío repetido.</summary>
    [BindProperty] public Guid Envio { get; set; }
    [BindProperty] public string? Observacion { get; set; }
    [BindProperty] public Dictionary<string, int?> Cantidades { get; set; } = [];

    public Mesa DatosMesa { get; private set; } = new();
    public List<ProductoEnCarta> Carta { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        Envio = Guid.NewGuid();
        return await MostrarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Envio == Guid.Empty) Envio = Guid.NewGuid();
        if (!ModelState.IsValid) return await MostrarAsync();
        string? pedido;
        try
        {
            var elegidos = Cantidades.Where(c => c.Value is not (null or 0)).ToDictionary(c => c.Key, c => c.Value!.Value);
            pedido = await pedidos.CrearAsync(Mesa, User.Codigo(), Envio, Observacion, elegidos);
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await MostrarAsync();
        }

        // El pedido ya está guardado: si la impresora falla solo se avisa
        TempData["Mensaje"] = "El pedido fue enviado.";
        try
        {
            if (pedido != null && await documentos.ComandaAsync(pedido) is { } comanda)
            {
                var fallaron = await impresion.ImprimirAsync(Impresora.Cocina, comanda);
                if (fallaron?.Count > 0)
                    TempData["Error"] = $"La comanda no salió en {string.Join(", ", fallaron)}. Avisa a cocina o imprímela desde el pedido.";
            }
        }
        catch (NpgsqlException)
        {
            TempData["Error"] = "El pedido se guardó, pero no se pudo preparar la comanda. Avisa a cocina.";
        }
        return RedirectToPage("/Pedidos/Mesa", new { codigo = Mesa });
    }

    async Task<IActionResult> MostrarAsync()
    {
        if (await mesas.BuscarAsync(Mesa) is not { Activa: true } mesa) return RedirectToPage("/Pedidos/Index");
        DatosMesa = mesa;
        Carta = await pedidos.CartaAsync();
        return Page();
    }
}
