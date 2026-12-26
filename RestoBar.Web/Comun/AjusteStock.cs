namespace RestoBar.Web.Comun;

/// <summary>
/// Corrección del stock después de contar lo que hay de verdad. Va aparte del formulario de datos
/// para que cambiar un precio o un nombre nunca altere el stock.
/// </summary>
public class AjusteStock
{
    /// <summary>Stock que se veía en pantalla. Si cambió mientras tanto, el ajuste se rechaza.</summary>
    public decimal Mostrado { get; set; }
    public decimal? Contado { get; set; }

    public string? Error(bool soloEnteros) =>
        Contado is null or < 0 or > 9_999_999 ? "Escribe la cantidad contada, de 0 en adelante." :
        soloEnteros && Contado % 1 != 0 ? "Este stock se cuenta en unidades enteras." : null;

    public const string Cambio = "El stock cambió mientras lo ajustabas. Revisa la cantidad actual y vuelve a intentarlo.";
}
