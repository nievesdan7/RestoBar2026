using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RestoBar.Web.Modulos.Productos;

/// <summary>Fila de aproduc, con sus reglas de validación. La foto se maneja aparte porque pesa mucho.</summary>
public class Producto : IValidatableObject
{
    public static readonly string[] UnidadesVolumen = ["ml", "L"];

    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(500, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "Elige una categoría.")]
    public string? Categoria { get; set; }

    /// <summary>
    /// capdconinv. true: se vende por unidad y tiene stock propio (una gaseosa).
    /// false: se prepara con una receta y descuenta ingredientes (un plato o un cóctel).
    /// </summary>
    public bool PorUnidad { get; set; }

    [Required(ErrorMessage = "Escribe el precio.")]
    [Range(0.01, 999_999, ErrorMessage = "El precio debe ser mayor a cero.")]
    public decimal? Precio { get; set; }

    [Range(0, 999_999, ErrorMessage = "Escribe un precio de 0 en adelante.")]
    public decimal? PrecioMinimo { get; set; }

    // Solo para los que se venden por unidad
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Marca { get; set; }

    [Range(0, 999_999, ErrorMessage = "Escribe un volumen de 0 en adelante.")]
    public decimal? Volumen { get; set; }

    [AllowedValues(null, "ml", "L", ErrorMessage = "Elige una unidad de la lista.")]
    public string? UnidadVolumen { get; set; }

    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? CodigoBarras { get; set; }

    /// <summary>
    /// Solo se muestra: empieza en 0 y aumenta con compras. Lo que llegue de un formulario se ignora.
    /// </summary>
    [BindNever]
    public int Stock { get; set; }

    /// <summary>El reporte de stock bajo avisa al llegar a esta cantidad.</summary>
    [Range(0, 9_999_999, ErrorMessage = "Escribe una cantidad de 0 en adelante.")]
    public int? Minimo { get; set; }

    public bool Activo { get; set; } = true;

    // Solo para mostrar
    public string NombreCategoria { get; set; } = "";
    public bool TieneFoto { get; set; }
    public bool TieneReceta { get; set; }
    public DateTime Modificado { get; set; }

    /// <summary>La versión cambia al modificar el producto, para que el navegador no muestre una foto vieja.</summary>
    public string RutaFoto => $"/fotos/{Codigo}?v={Modificado.Ticks}";

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (PrecioMinimo > Precio)
            yield return new("El precio mínimo no puede ser mayor que el precio de venta.", [nameof(PrecioMinimo)]);
        if (PorUnidad && Volumen > 0 && UnidadVolumen == null)
            yield return new("Elige la unidad del volumen.", [nameof(UnidadVolumen)]);
    }
}
