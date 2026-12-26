namespace RestoBar.Web.Modulos.Usuarios;

/// <summary>Un usuario junto con los datos de su persona (tablas aususis y aperson).</summary>
public class Usuario
{
    public string Codigo { get; set; } = "";
    public string Login { get; set; } = "";
    public string ClaveHash { get; set; } = "";
    public bool DebeCambiarClave { get; set; }
    public string Rol { get; set; } = "";
    public string Sello { get; set; } = "";
    public bool Activo { get; set; }

    public string TipoDocumento { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string ApellidoPaterno { get; set; } = "";
    public string ApellidoMaterno { get; set; } = "";
    public string Telefono { get; set; } = "";

    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();
}

/// <summary>Error esperado, con un mensaje que se le puede mostrar a la persona.</summary>
public class UsuarioException(string mensaje) : Exception(mensaje);
