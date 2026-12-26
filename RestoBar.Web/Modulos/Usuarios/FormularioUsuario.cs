using System.ComponentModel.DataAnnotations;

namespace RestoBar.Web.Modulos.Usuarios;

/// <summary>Datos que se escriben al crear o modificar un usuario, con sus reglas de validación.</summary>
public class FormularioUsuario
{
    public static readonly string[] TiposDocumento = ["CI", "PASAPORTE"];

    [Required(ErrorMessage = "Escribe los nombres.")]
    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Nombres { get; set; }

    [Required(ErrorMessage = "Escribe el apellido paterno.")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? ApellidoPaterno { get; set; }

    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string? ApellidoMaterno { get; set; }

    [Required(ErrorMessage = "Elige el tipo de documento.")]
    [AllowedValues("CI", "PASAPORTE", ErrorMessage = "Elige un tipo de documento de la lista.")]
    public string? TipoDocumento { get; set; } = "CI";

    [Required(ErrorMessage = "Escribe el número de documento.")]
    [StringLength(20, ErrorMessage = "Máximo {1} caracteres.")]
    public string? NumeroDocumento { get; set; }

    [StringLength(20, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "Escribe el nombre de usuario.")]
    [RegularExpression("^[A-Za-z0-9._-]{3,30}$",
        ErrorMessage = "Usa de 3 a 30 letras sin tilde, números, puntos o guiones.")]
    public string? Login { get; set; }

    public static FormularioUsuario Desde(Usuario u) => new()
    {
        Nombres = u.Nombres,
        ApellidoPaterno = u.ApellidoPaterno,
        ApellidoMaterno = u.ApellidoMaterno,
        TipoDocumento = u.TipoDocumento,
        NumeroDocumento = u.NumeroDocumento,
        Telefono = u.Telefono,
        Login = u.Login
    };

    /// <summary>Copia lo escrito al usuario. Solo se llama cuando los datos ya fueron validados.</summary>
    public void CopiarA(Usuario u)
    {
        u.Nombres = Nombres!.Trim();
        u.ApellidoPaterno = ApellidoPaterno!.Trim();
        u.ApellidoMaterno = (ApellidoMaterno ?? "").Trim();
        u.TipoDocumento = TipoDocumento!;
        u.NumeroDocumento = NumeroDocumento!.Trim();
        u.Telefono = (Telefono ?? "").Trim();
        u.Login = Login!.Trim();
    }
}
