using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Proveedores;

/// <summary>Fila de aprovee.</summary>
public class Proveedor
{
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nit { get; set; }

    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Contacto { get; set; }

    [StringLength(20, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Banco { get; set; }

    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Cuenta { get; set; }

    public bool Activo { get; set; } = true;
}
