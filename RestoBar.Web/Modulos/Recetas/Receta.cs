using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Recetas;

/// <summary>Un producto preparado y el resumen de su receta (tablas aproduc y areceta).</summary>
public class Receta
{
    public string Producto { get; set; } = "";
    public string NombreProducto { get; set; } = "";
    public string NombreCategoria { get; set; } = "";
    public int Ingredientes { get; set; }

    /// <summary>Cuántas unidades se pueden preparar con el stock actual. Null si no tiene ingredientes.</summary>
    public int? Alcanza { get; set; }
}

/// <summary>Un ingrediente dentro de una receta (tablas arecdet y aingred).</summary>
public class DetalleReceta
{
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe la cantidad.")]
    [Range(0.01, 999_999, ErrorMessage = "Debe ser mayor a cero.")]
    public decimal? Cantidad { get; set; }

    // Solo para mostrar
    public string Ingrediente { get; set; } = "";
    public string Unidad { get; set; } = "";
    public decimal Stock { get; set; }
    public bool Activo { get; set; } = true;
}
