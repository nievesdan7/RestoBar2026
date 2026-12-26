using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Modulos.Mesas;
using RestoBar.Web.Modulos.Pedidos;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Pedidos;

/// <summary>La cuenta de una mesa: sus pedidos abiertos y el cobro.</summary>
public class MesaModel(PedidoRepositorio pedidos, PagoRepositorio pagos, MesaRepositorio mesas) : AccionesDePedido(pedidos)
{
    public class DatosCobro
    {
        public decimal Debe { get; set; }
        public string? Metodo { get; set; } = MetodoPago.Efectivo;
        public decimal? Monto { get; set; }
        public string? Referencia { get; set; }
    }

    readonly PedidoRepositorio pedidos = pedidos;

    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    public Mesa Mesa { get; private set; } = new();
    public List<Pedido> Pedidos { get; private set; } = [];
    public DatosCobro Cobro { get; private set; } = new();
    public decimal Debe => Pedidos.Sum(p => p.Debe);

    /// <summary>Un recibo puede reunir varios pedidos: ?pedido=uno&amp;pedido=dos</summary>
    public string ConsultaRecibo(IEnumerable<string> codigos) =>
        "?" + string.Join("&", codigos.Select(c => "pedido=" + Uri.EscapeDataString(c)));

    public async Task<IActionResult> OnGetAsync()
    {
        if (await mesas.BuscarAsync(Codigo) is not { } mesa) return RedirectToPage("/Pedidos/Index");
        Mesa = mesa;
        Pedidos = await pedidos.AbiertosDeMesaAsync(Codigo);
        Cobro = new() { Debe = Debe, Monto = Debe };
        return Page();
    }

    public Task<IActionResult> OnPostCobrarAsync(DatosCobro cobro) => HacerAsync(
        async () => TempData["Recibo"] = await pagos.CobrarMesaAsync(
            Codigo, User.Codigo(), cobro.Metodo ?? "", cobro.Monto ?? 0, cobro.Referencia, cobro.Debe),
        "El pago fue registrado.");
}
