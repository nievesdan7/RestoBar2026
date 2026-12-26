using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Mesas;

/// <summary>Fila de amesas.</summary>
public class Mesa
{
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Escribe cuántas personas entran.")]
    [Range(1, 100, ErrorMessage = "Escribe un número de 1 a 100.")]
    public int? Capacidad { get; set; } = 4;

    public bool Activa { get; set; } = true;
}
