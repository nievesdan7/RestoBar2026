using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Modulos.Impresion;

namespace RestoBar.Web.Pages.Imprimir;

/// <summary>Los pedidos llegan en la dirección: /Imprimir/Recibo?pedido=uno&amp;pedido=dos</summary>
public class ReciboModel(Documentos documentos, ImpresoraRepositorio impresoras, ServicioImpresion impresion)
    : VistaDeTicket(impresoras, impresion)
{
    [BindProperty(SupportsGet = true)] public string[] Pedido { get; set; } = [];

    protected override string Destino => Impresora.Caja;
    protected override Task<Ticket?> ArmarAsync() => documentos.ReciboAsync(Pedido);
}
