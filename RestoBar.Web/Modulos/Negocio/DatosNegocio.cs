using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Negocio;

/// <summary>La única fila de anegoci. Lo que quede vacío no sale en el recibo.</summary>
public class DatosNegocio
{
    [Required(ErrorMessage = "Escribe el nombre del local.")]
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Direccion { get; set; }

    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(30, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nit { get; set; }

    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Pie { get; set; }
}
