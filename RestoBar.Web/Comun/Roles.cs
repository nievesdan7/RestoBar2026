namespace RestoBar.Web.Comun;

/// <summary>Los tres roles del sistema. Son los mismos valores que acepta aususis.causrolusu.</summary>
public static class Roles
{
    public const string Administrador = "ADMINISTRADOR";
    public const string Mesero = "MESERO";
    public const string Cliente = "CLIENTE";

    public static readonly string[] Todos = [Administrador, Mesero, Cliente];

    /// <summary>Texto para mostrar en pantalla: "ADMINISTRADOR" se ve como "Administrador".</summary>
    public static string Texto(string rol) => rol.Length == 0 ? "" : rol[0] + rol[1..].ToLowerInvariant();
}
