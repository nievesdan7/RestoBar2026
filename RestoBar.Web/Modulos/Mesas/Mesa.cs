using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Mesas;

/// <summary>
/// Valores de camstipmes. Cada uno tiene su dibujo, con el mismo nombre en minúsculas, en wwwroot/img/local.svg.
/// </summary>
public static class TipoMesa
{
    public const string Cuadrada = "CUADRADA";

    /// <summary>La barra es fija y hay una sola: no se elige al crear una mesa.</summary>
    public const string Barra = "BARRA";

    public static readonly (string Valor, string Nombre, int Personas)[] Todos =
    [
        (Cuadrada, "Cuadrada", 4),
        ("RECTANGULAR", "Rectangular", 6),
        ("REDONDA", "Circular", 4)
    ];
}

/// <summary>Fila de amesas.</summary>
public class Mesa
{
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(50, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombre { get; set; }

    /// <summary>Personas que entran. Lo decide el tipo de mesa.</summary>
    public int Capacidad { get; set; }

    /// <summary>Decide su dibujo en el salón y cuántas personas entran.</summary>
    public string Tipo { get; set; } = TipoMesa.Cuadrada;

    public bool Activa { get; set; } = true;
}
