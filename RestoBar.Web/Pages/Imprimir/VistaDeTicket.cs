using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Impresion;

namespace RestoBar.Web.Pages.Imprimir;

/// <summary>
/// Lo que comparten la comanda y el recibo: mostrar el ticket, imprimirlo desde el navegador
/// y, si hay térmicas registradas, enviarlo directo.
/// </summary>
public abstract class VistaDeTicket(ImpresoraRepositorio impresoras, ServicioImpresion impresion) : PageModel
{
    public Ticket Ticket { get; private set; } = null!;
    public bool HayTermica { get; private set; }

    /// <summary>COCINA para comandas y CAJA para recibos.</summary>
    protected abstract string Destino { get; }
    protected abstract Task<Ticket?> ArmarAsync();

    public async Task<IActionResult> OnGetAsync()
    {
        if (await ArmarAsync() is not { } ticket) return RedirectToPage("/Pedidos/Historial");
        Ticket = ticket;
        HayTermica = (await impresoras.ParaAsync(Destino)).Count > 0;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await ArmarAsync() is not { } ticket) return RedirectToPage("/Pedidos/Historial");
        var fallaron = await impresion.ImprimirAsync(Destino, ticket);
        if (fallaron is null) TempData["Error"] = "No hay ninguna térmica habilitada para esto.";
        else if (fallaron.Count > 0) TempData["Error"] = $"No respondió: {string.Join(", ", fallaron)}. Puedes imprimir desde el navegador.";
        else TempData["Mensaje"] = "Enviado a la impresora térmica.";
        return Redirect(Request.Path + Request.QueryString);
    }
}
