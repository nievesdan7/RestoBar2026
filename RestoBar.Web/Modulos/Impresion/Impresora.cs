using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>Fila de aimpres: una impresora térmica.</summary>
public class Impresora : IValidatableObject
{
    public const string Cocina = "COCINA", Caja = "CAJA";
    public const string Red = "RED", Windows = "WINDOWS";

    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Elige qué imprime.")]
    [AllowedValues(Cocina, Caja, ErrorMessage = "Elige una opción de la lista.")]
    public string? Destino { get; set; } = Cocina;

    [Required(ErrorMessage = "Elige la conexión.")]
    [AllowedValues(Red, Windows, ErrorMessage = "Elige una opción de la lista.")]
    public string? Conexion { get; set; } = Red;

    [Required(ErrorMessage = "Escribe la dirección IP o el nombre en Windows.")]
    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Direccion { get; set; }

    [Required(ErrorMessage = "Escribe el puerto.")]
    [Range(1, 65535, ErrorMessage = "Escribe un puerto de 1 a 65535.")]
    public int? Puerto { get; set; } = 9100;

    [AllowedValues(32, 48, ErrorMessage = "Elige un ancho de la lista.")]
    public int Columnas { get; set; } = 48;

    public bool Activa { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Conexion == Red && !System.Net.IPAddress.TryParse(Direccion?.Trim(), out _))
            yield return new("Escribe una dirección IP, por ejemplo 192.168.1.50.", [nameof(Direccion)]);
    }
}
