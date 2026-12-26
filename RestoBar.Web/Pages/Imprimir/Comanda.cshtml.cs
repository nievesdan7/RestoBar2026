using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Modulos.Impresion;

namespace RestoBar.Web.Pages.Imprimir;

public class ComandaModel(Documentos documentos, ImpresoraRepositorio impresoras, ServicioImpresion impresion)
    : VistaDeTicket(impresoras, impresion)
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";

    protected override string Destino => Impresora.Cocina;
    protected override Task<Ticket?> ArmarAsync() => documentos.ComandaAsync(Codigo);
}
