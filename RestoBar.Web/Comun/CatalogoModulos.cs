using System.Security.Claims;

namespace RestoBar.Web.Comun;

/// <param name="Ruta">Página del módulo. Si es null, el módulo todavía no existe y se muestra como "Próximamente".</param>
/// <param name="Roles">Roles que ven el módulo en el menú.</param>
public record Modulo(string Nombre, string Descripcion, string? Ruta, params string[] Roles);

/// <summary>
/// Lista única de módulos: de aquí salen el menú y la pantalla de inicio.
/// Para agregar un módulo se crea su página y se añade (o completa) una línea aquí.
/// Ocultar un módulo del menú no lo protege: el permiso real se declara en Program.cs.
/// </summary>
public static class CatalogoModulos
{
    static readonly Modulo[] Todos =
    [
        new("Usuarios", "Crear cuentas, asignar roles y restablecer contraseñas.", "/Usuarios", Roles.Administrador),
        new("Pedidos", "Tomar pedidos por mesa y seguir su estado.", null, Roles.Administrador, Roles.Mesero),
        new("Carta", "Ver los platos y bebidas disponibles.", null, Roles.Cliente),
        new("Productos", "Platos, bebidas, categorías y recetas.", null, Roles.Administrador),
        new("Compras", "Registrar compras y reponer el stock.", null, Roles.Administrador)
    ];

    public static IEnumerable<Modulo> Para(ClaimsPrincipal usuario) =>
        Todos.Where(m => m.Roles.Any(usuario.IsInRole));
}
