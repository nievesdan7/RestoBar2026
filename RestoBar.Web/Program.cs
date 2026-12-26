using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Usuarios;

var builder = WebApplication.CreateBuilder(args);

// --- Base de datos -----------------------------------------------------
// La contraseña (BaseDatos:Clave) NO va en appsettings.json: se guarda en los
// "secretos de usuario" de Visual Studio, fuera del repositorio. Ver README.md.
builder.Services.AddSingleton(_ =>
{
    var c = builder.Configuration.GetSection("BaseDatos");
    return NpgsqlDataSource.Create(new NpgsqlConnectionStringBuilder
    {
        Host = c["Servidor"],
        Port = c.GetValue("Puerto", 5432),
        Database = c["Nombre"],
        Username = c["Usuario"],
        Password = c["Clave"],
        Timeout = 5
    });
});

// --- Servicios de cada módulo ------------------------------------------
builder.Services.AddSingleton<UsuarioRepositorio>();
builder.Services.AddSingleton<ServicioClaves>();

// --- Inicio de sesión y permisos ---------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "RestoBar.Sesion";
        o.LoginPath = "/Cuenta/Ingresar";
        o.AccessDeniedPath = "/Cuenta/SinPermiso";
        o.ReturnUrlParameter = "volver";
        o.ExpireTimeSpan = TimeSpan.FromHours(10);
        o.SlidingExpiration = true;
        o.Events.OnValidatePrincipal = Sesion.ComprobarAsync;
    });

builder.Services.AddAuthorization(o =>
{
    // Por defecto toda página exige haber iniciado sesión. Las excepciones llevan [AllowAnonymous].
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    o.AddPolicy("SoloAdministrador", p => p.RequireRole(Roles.Administrador));
});

builder.Services.AddRazorPages(o =>
{
    // Permiso de cada módulo, por carpeta
    o.Conventions.AuthorizeFolder("/Usuarios", "SoloAdministrador");
});

// Máximo 10 intentos de ingreso por minuto desde cada dispositivo
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy("ingreso", http => HttpMethods.IsPost(http.Request.Method)
        ? RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) })
        : RateLimitPartition.GetNoLimiter(""));
    o.OnRejected = (contexto, _) =>
    {
        contexto.HttpContext.Response.Redirect("/Cuenta/Ingresar?espera=true");
        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();

// --- Orden en que se procesa cada solicitud ----------------------------
// CreateScopeForErrors: la página de error empieza de cero, sin repetir la consulta que falló
app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandlingPath = "/Error", CreateScopeForErrors = true });
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Quien tiene una contraseña temporal solo puede cambiarla o salir
app.Use(async (http, siguiente) =>
{
    if (http.User.DebeCambiarClave() &&
        !http.Request.Path.StartsWithSegments("/Cuenta") &&
        !http.Request.Path.StartsWithSegments("/Error"))
    {
        http.Response.Redirect("/Cuenta/CambiarClave");
        return;
    }
    await siguiente();
});

app.MapRazorPages();
app.Run();
