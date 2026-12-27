using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Mesas;

/// <summary>Valores de camstipmes. Cada uno tiene su dibujo, con el mismo nombre en minúsculas, en wwwroot/img/mesas.svg.</summary>
public static class TipoMesa
{
    public const string Redonda = "REDONDA";

    public const string Barra = "BARRA";

    public static readonly (string Valor, string Nombre)[] Todos =
    [
        (Redonda, "Redonda"),
        ("SILLONES", "Con sillones"),
        ("ESQUINA", "Esquinera"),
        (Barra, "Barra")
    ];
}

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

    /// <summary>Decide el dibujo de la mesa en la pantalla de pedidos.</summary>
    public string Tipo { get; set; } = TipoMesa.Redonda;

    public bool Activa { get; set; } = true;
}
