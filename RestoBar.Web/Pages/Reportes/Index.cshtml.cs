using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Reportes;

namespace RestoBar.Web.Pages.Reportes;

/// <summary>Ventas por día. El gráfico son barras de HTML: la altura es un porcentaje del tope.</summary>
public class IndexModel(ReporteRepositorio reportes) : PageModel
{
    [BindProperty(SupportsGet = true, Name = "")] public Rango Rango { get; set; } = new();
    public List<VentasDeFecha> Ventas { get; private set; } = [];

    public decimal Vendido => Ventas.Sum(v => v.Vendido);
    public int Pedidos => Ventas.Sum(v => v.Pedidos);

    /// <summary>Lo más alto de la escala: un número redondo por encima de la mejor venta.</summary>
    public decimal Tope { get; private set; }

    /// <summary>Para que las fechas no se encimen, se escriben unas 7.</summary>
    public int CadaCuantas => (Ventas.Count + 6) / 7;

    /// <summary>Con punto decimal, como lo exige CSS.</summary>
    public string Altura(VentasDeFecha v) => (v.Vendido / Tope * 100).ToString("0.##", CultureInfo.InvariantCulture);

    public async Task OnGetAsync()
    {
        Rango.Completar();
        Ventas = await reportes.VentasAsync(Rango);
        Tope = Redondear(Ventas.Max(v => v.Vendido));
    }

    /// <summary>347 sube a 400 y 1.230 sube a 2.000.</summary>
    static decimal Redondear(decimal maximo)
    {
        decimal potencia = 1;
        while (potencia * 10 <= maximo) potencia *= 10;
        return new[] { 1m, 2, 4, 6, 8, 10 }.Select(n => n * potencia).First(n => n >= maximo);
    }
}
