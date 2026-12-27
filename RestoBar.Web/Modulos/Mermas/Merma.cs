using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Mermas;

/// <summary>Los mismos valores que acepta amermas.camrmotmer.</summary>
public static class MotivoMerma
{
    public const string Otro = "OTRO";

    public static readonly Dictionary<string, string> Todos = new()
    {
        ["ROTURA"] = "Se rompió o derramó",
        ["VENCIDO"] = "Venció o se echó a perder",
        ["CONTEO"] = "Al contar había menos",
        [Otro] = "Otro"
    };
}

/// <summary>Fila de amermas: stock que se descontó sin una venta.</summary>
public record Merma(
    string Codigo, string Articulo, decimal Cantidad, string Unidad, string Motivo, string Detalle,
    bool Valida, DateTime Fecha, string Usuario);

/// <summary>Algo que tiene stock y por eso se puede perder.</summary>
/// <param name="Clave">"I:código" si es ingrediente o "P:código" si es producto por unidad.</param>
public record ArticuloConStock(string Clave, string Nombre, string Unidad, decimal Stock);

/// <summary>Lo que se escribe al registrar una merma.</summary>
public class FormularioMerma : IValidatableObject
{
    /// <summary>Se genera al abrir la página, para reconocer un envío repetido.</summary>
    public Guid Envio { get; set; }

    [Required(ErrorMessage = "Elige qué se perdió.")]
    public string? Articulo { get; set; }

    [Required(ErrorMessage = "Escribe la cantidad.")]
    [Range(0.01, 9_999_999, ErrorMessage = "Escribe una cantidad mayor a cero.")]
    public decimal? Cantidad { get; set; }

    [Required(ErrorMessage = "Elige el motivo.")]
    public string? Motivo { get; set; }

    [StringLength(200, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Detalle { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Motivo != null && !MotivoMerma.Todos.ContainsKey(Motivo))
            yield return new("Elige un motivo de la lista.", [nameof(Motivo)]);
        if (Motivo == MotivoMerma.Otro && string.IsNullOrWhiteSpace(Detalle))
            yield return new("Escribe qué pasó.", [nameof(Detalle)]);
        if (Cantidad is { } c && decimal.Round(c, 2) != c)
            yield return new("La cantidad admite hasta dos decimales.", [nameof(Cantidad)]);
    }
}
