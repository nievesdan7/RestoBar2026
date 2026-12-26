using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace RestoBar.Web.Modulos.Usuarios;

/// <summary>
/// Todo lo relacionado con contraseñas. Se guarda un hash: un resultado que no se puede
/// revertir. Para comprobar una contraseña se calcula su hash otra vez y se comparan.
/// (Base64, usado en el escritorio, no protege: cualquiera lo puede decodificar.)
/// </summary>
public class ServicioClaves
{
    public const int LargoMinimo = 8;

    // Sin caracteres que se confunden al leerlos: 0/O, 1/l/I
    const string Letras = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    static readonly PasswordHasher<Usuario> hasher = new();
    static readonly string hashDeRelleno = hasher.HashPassword(new Usuario(), NuevoSello());

    public string Hash(string clave) => hasher.HashPassword(new Usuario(), clave);

    /// <summary>
    /// Si el usuario no existe igual se hace el cálculo, para que la respuesta tarde
    /// lo mismo y nadie pueda averiguar qué usuarios existen.
    /// </summary>
    public bool EsCorrecta(Usuario? usuario, string clave)
    {
        var resultado = hasher.VerifyHashedPassword(new Usuario(), usuario?.ClaveHash ?? hashDeRelleno, clave);
        return usuario != null && resultado != PasswordVerificationResult.Failed;
    }

    /// <summary>Devuelve el motivo por el que la contraseña no sirve, o null si es válida.</summary>
    public string? Validar(string clave, string login, string numeroDocumento)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave.Length < LargoMinimo)
            return $"La contraseña debe tener al menos {LargoMinimo} caracteres.";
        if (clave.Length > 100)
            return "La contraseña es demasiado larga.";
        if (clave.Equals(login, StringComparison.OrdinalIgnoreCase) || clave == numeroDocumento)
            return "La contraseña no puede ser igual al usuario ni al número de documento.";
        return null;
    }

    public static string GenerarTemporal() => RandomNumberGenerator.GetString(Letras, 10);

    public static string NuevoSello() => RandomNumberGenerator.GetHexString(32);
}
