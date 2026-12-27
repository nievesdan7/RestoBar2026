using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Reportes;

namespace RestoBar.Web.Pages.Reportes;

public class ProductosModel(ReporteRepositorio reportes) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "")] public Rango Rango { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? Orden { get; set; }

    public bool PorMonto => Orden == "monto";
    public List<ProductoVendido> Productos { get; private set; } = [];

    /// <summary>Largo de la barra: porcentaje respecto al primero de la lista.</summary>
    public string Ancho(ProductoVendido p) =>
        (Valor(p) / Math.Max(1, Valor(Productos[0])) * 100).ToString("0.##", CultureInfo.InvariantCulture);

    decimal Valor(ProductoVendido p) => PorMonto ? p.Monto : p.Unidades;

    public async Task OnGetAsync()
    {
        Rango.Completar();
        Productos = await reportes.ProductosAsync(Rango, PorMonto);
    }
}
