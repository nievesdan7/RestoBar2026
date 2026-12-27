using System.Security.Claims;

namespace RestoBar.Web.Comun;

/// <param name="Ruta">Página del módulo. Si es null, el módulo todavía no existe y se muestra como "Próximamente".</param>
/// <param name="Roles">Roles que ven el módulo en el menú.</param>
public record Modulo(string Nombre, string Descripcion, string? Ruta, params string[] Roles)
{
    /// <summary>Pestañas del módulo, si tiene más de una pantalla principal.</summary>
    public Seccion[] Secciones { get; init; } = [];

    public bool Contiene(PathString ruta) =>
        Ruta != null && (ruta.StartsWithSegments(Ruta) || Secciones.Any(s => ruta.StartsWithSegments(s.Ruta)));
}

/// <param name="Rol">Si se indica, solo ese rol ve la pestaña.</param>
public record Seccion(string Nombre, string Ruta, string? Rol = null);

/// <summary>
/// Lista única de módulos: de aquí salen el menú, las pestañas y la pantalla de inicio.
/// Para agregar un módulo se crea su página y se añade (o completa) una línea aquí.
/// Ocultar un módulo del menú no lo protege: el permiso real se declara en Program.cs.
/// </summary>
public static class CatalogoModulos
{
    static readonly Modulo[] Todos =
    [
        new("Pedidos", "Tomar pedidos por mesa, seguir su estado y cobrar.", "/Pedidos", Roles.Administrador, Roles.Mesero)
        {
            Secciones =
            [
                new("Mesas", "/Pedidos"),
                new("Cocina", "/Pedidos/Cocina"),
                new("Historial", "/Pedidos/Historial"),
                new("Editar mesas", "/Mesas", Roles.Administrador)
            ]
        },
        new("Carta", "Ver los platos y bebidas disponibles.", "/Carta", Roles.Cliente),
        new("Productos", "Platos, bebidas, categorías, ingredientes y recetas.", "/Productos", Roles.Administrador)
        {
            Secciones =
            [
                new("Productos", "/Productos"),
                new("Categorías", "/Categorias"),
                new("Ingredientes", "/Ingredientes"),
                new("Recetas", "/Recetas")
            ]
        },
        new("Compras", "Registrar compras y pérdidas de stock.", "/Compras", Roles.Administrador)
        {
            Secciones =
            [
                new("Compras", "/Compras"),
                new("Proveedores", "/Proveedores"),
                new("Pérdidas", "/Mermas")
            ]
        },
        new("Reportes", "Ventas por día, productos más vendidos y stock bajo.", "/Reportes", Roles.Administrador)
        {
            Secciones =
            [
                new("Ventas", "/Reportes"),
                new("Más vendidos", "/Reportes/Productos"),
                new("Stock bajo", "/Reportes/Stock")
            ]
        },
        new("Ajustes", "Usuarios, datos del local e impresoras.", "/Usuarios", Roles.Administrador)
        {
            Secciones =
            [
                new("Usuarios", "/Usuarios"),
                new("Local", "/Negocio"),
                new("Impresoras", "/Impresoras")
            ]
        }
    ];

    public static IEnumerable<Modulo> Para(ClaimsPrincipal usuario) =>
        Todos.Where(m => m.Roles.Any(usuario.IsInRole));
}
