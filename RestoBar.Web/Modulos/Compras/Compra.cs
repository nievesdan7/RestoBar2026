using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Compras;

/// <summary>Fila de acompra con sus líneas.</summary>
public class Compra
{
    public string Codigo { get; set; } = "";
    public string Proveedor { get; set; } = "";
    public string Comprobante { get; set; } = "";
    public DateOnly Fecha { get; set; }
    public decimal Total { get; set; }
    public bool Valida { get; set; }
    public DateTime Registrada { get; set; }
    public string Usuario { get; set; } = "";
    public List<LineaCompra> Lineas { get; } = [];

    /// <summary>"acompra-000000000012" se muestra como 12.</summary>
    public string Numero => Codigo[(Codigo.LastIndexOf('-') + 1)..].TrimStart('0');
}

/// <param name="Unidad">GR, ML o UN: la unidad en que se guarda el stock.</param>
public record LineaCompra(string Articulo, decimal Cantidad, string Unidad, decimal Subtotal)
{
    /// <summary>Precio por kilo, litro o unidad, que se entiende mejor que por gramo.</summary>
    public (decimal Precio, string Por) Precio => Unidad switch
    {
        "GR" => (Subtotal / Cantidad * 1000, "kg"),
        "ML" => (Subtotal / Cantidad * 1000, "litro"),
        _ => (Subtotal / Cantidad, "unidad")
    };
}

/// <summary>Algo que se puede comprar: un ingrediente o un producto que se vende por unidad.</summary>
/// <param name="Clave">"I:código" si es ingrediente o "P:código" si es producto.</param>
public record Articulo(string Clave, string Nombre, string Unidad)
{
    public bool EsIngrediente => Clave.StartsWith("I:");
}

/// <summary>Unidad en que se escribe una compra. El stock siempre se guarda en la unidad base.</summary>
/// <param name="Factor">Cuántas unidades base contiene: 1 kilo son 1000 gramos.</param>
public record UnidadCompra(string Nombre, string Base, decimal Factor)
{
    public static readonly Dictionary<string, UnidadCompra> Todas = new()
    {
        ["KG"] = new("kilos", "GR", 1000),
        ["GR"] = new("gramos", "GR", 1),
        ["LT"] = new("litros", "ML", 1000),
        ["ML"] = new("mililitros", "ML", 1),
        ["UN"] = new("unidades", "UN", 1)
    };
}

/// <summary>Lo que se escribe al registrar una compra.</summary>
public class FormularioCompra
{
    /// <summary>Se genera al abrir la página, para reconocer un envío repetido.</summary>
    public Guid Envio { get; set; }

    [Required(ErrorMessage = "Elige el proveedor.")]
    public string? Proveedor { get; set; }

    [Required(ErrorMessage = "Escribe la fecha.")]
    public DateOnly? Fecha { get; set; }

    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Comprobante { get; set; }

    public List<LineaFormulario> Lineas { get; set; } = [];
}

public class LineaFormulario
{
    public string? Articulo { get; set; }
    public decimal? Cantidad { get; set; }
    public string? Unidad { get; set; }

    /// <summary>Lo pagado por toda la línea, como sale en la factura.</summary>
    public decimal? Pagado { get; set; }

    public bool EstaVacia => string.IsNullOrEmpty(Articulo) && Cantidad is null && Pagado is null;
}
