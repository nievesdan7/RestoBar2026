using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Npgsql;

namespace RestoBar.Web.Pages;

/// <summary>Se muestra cuando algo falla. El detalle técnico queda en la consola del servidor.</summary>
[AllowAnonymous, IgnoreAntiforgeryToken]
public class ErrorModel(IWebHostEnvironment entorno) : PageModel
{
    public string Titulo { get; private set; } = "Algo salió mal";
    public string Explicacion { get; private set; } = "No se pudo completar la acción. Inténtalo otra vez.";

    public void OnGet() => Preparar();
    public void OnPost() => Preparar();

    void Preparar()
    {
        Exception? error = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (error is null) return;

        if (error is PostgresException { SqlState: PostgresErrorCodes.UndefinedTable })
        {
            Titulo = "Faltan las tablas";
            Explicacion = "La base de datos existe, pero está vacía. Ejecuta BaseDatos/01_estructura.sql en pgAdmin.";
        }
        else if (error is PostgresException { SqlState: PostgresErrorCodes.InvalidCatalogName })
        {
            Titulo = "Falta la base de datos";
            Explicacion = "PostgreSQL respondió, pero la base de datos configurada no existe. Créala en pgAdmin.";
        }
        else if (error is PostgresException { SqlState: PostgresErrorCodes.InvalidPassword }
                 || error is NpgsqlException && error.Message.Contains("password", StringComparison.OrdinalIgnoreCase))
        {
            Titulo = "PostgreSQL rechazó la contraseña";
            Explicacion = "Revisa BaseDatos:Clave en los secretos de usuario del proyecto.";
        }
        else if (error is NpgsqlException and not PostgresException
                 || error is PostgresException pg && pg.SqlState.StartsWith("57P")) // servidor apagándose o encendiendo
        {
            Titulo = "Sin conexión con la base de datos";
            Explicacion = "Comprueba que PostgreSQL esté encendido en la PC servidor.";
        }
        else if (entorno.IsDevelopment())
        {
            Explicacion = error.Message;
        }
    }
}
