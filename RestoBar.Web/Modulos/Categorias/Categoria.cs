using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Categorias;

/// <summary>Fila de acatpro.</summary>
public class Categoria
{
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    public bool Activa { get; set; } = true;
    public int Productos { get; set; }
}
