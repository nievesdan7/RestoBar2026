using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RestoBar.Web.Modulos.Ingredientes;

/// <summary>Fila de aingred.</summary>
public class Ingrediente
{
    /// <summary>
    /// Pocas unidades a propósito: la receta y el stock usan la misma, así que
    /// descontar un pedido es una simple resta, sin convertir kilos a gramos.
    /// </summary>
    public static readonly Dictionary<string, string> Unidades = new()
    {
        ["GR"] = "Gramos",
        ["ML"] = "Mililitros",
        ["UN"] = "Unidades"
    };

    public static string Abreviatura(string unidad) => unidad switch { "GR" => "g", "ML" => "ml", _ => "u." };

    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Elige la unidad.")]
    [AllowedValues("GR", "ML", "UN", ErrorMessage = "Elige una unidad de la lista.")]
    public string? Unidad { get; set; } = "GR";

    /// <summary>
    /// Solo se muestra: empieza en 0 y aumenta con compras. Lo que llegue de un formulario se ignora.
    /// </summary>
    [BindNever]
    public decimal Stock { get; set; }

    /// <summary>El reporte de stock bajo avisa al llegar a esta cantidad.</summary>
    [Range(0, 9_999_999, ErrorMessage = "Escribe una cantidad de 0 en adelante.")]
    public decimal? Minimo { get; set; }

    public bool Activo { get; set; } = true;
    public int Recetas { get; set; }
}
