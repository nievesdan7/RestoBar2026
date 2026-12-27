using System.Diagnostics;
using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Categorias;
using RestoBar.Web.Modulos.Compras;
using RestoBar.Web.Modulos.Impresion;
using RestoBar.Web.Modulos.Ingredientes;
using RestoBar.Web.Modulos.Mermas;
using RestoBar.Web.Modulos.Mesas;
using RestoBar.Web.Modulos.Negocio;
using RestoBar.Web.Modulos.Pedidos;
using RestoBar.Web.Modulos.Productos;
using RestoBar.Web.Modulos.Proveedores;
using RestoBar.Web.Modulos.Recetas;
using RestoBar.Web.Modulos.Reportes;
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

builder.Services.AddSingleton<ActualizadorBaseDatos>();

// --- Servicios de cada módulo ------------------------------------------
builder.Services.AddSingleton<UsuarioRepositorio>();
builder.Services.AddSingleton<ServicioClaves>();
builder.Services.AddSingleton<CategoriaRepositorio>();
builder.Services.AddSingleton<IngredienteRepositorio>();
builder.Services.AddSingleton<ProductoRepositorio>();
builder.Services.AddSingleton<RecetaRepositorio>();
builder.Services.AddSingleton<MesaRepositorio>();
builder.Services.AddSingleton<PedidoRepositorio>();
builder.Services.AddSingleton<PagoRepositorio>();
builder.Services.AddSingleton<ProveedorRepositorio>();
builder.Services.AddSingleton<CompraRepositorio>();
builder.Services.AddSingleton<MermaRepositorio>();
builder.Services.AddSingleton<ReporteRepositorio>();
builder.Services.AddSingleton<NegocioRepositorio>();
builder.Services.AddSingleton<ImpresoraRepositorio>();
builder.Services.AddSingleton<ServicioImpresion>();
builder.Services.AddSingleton<Documentos>();
builder.Services.AddSingleton<ImpresionComandas>();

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
    o.AddPolicy("Personal", p => p.RequireRole(Roles.Administrador, Roles.Mesero));
});

builder.Services.AddRazorPages(o =>
{
    // Permiso de cada módulo, por carpeta
    string[] soloAdministrador =
    [
        "/Usuarios", "/Productos", "/Categorias", "/Ingredientes", "/Recetas", "/Mesas",
        "/Compras", "/Proveedores", "/Mermas", "/Reportes", "/Negocio", "/Impresoras"
    ];
    foreach (string carpeta in soloAdministrador)
        o.Conventions.AuthorizeFolder(carpeta, "SoloAdministrador");
    o.Conventions.AuthorizeFolder("/Pedidos", "Personal");
    o.Conventions.AuthorizeFolder("/Imprimir", "Personal");
})
.AddMvcOptions(o =>
{
    // Solo es obligatorio lo que lleva [Required], con su mensaje en español
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    // Mensajes en español cuando se escribe algo que no es un número
    var mensajes = o.ModelBindingMessageProvider;
    mensajes.SetAttemptedValueIsInvalidAccessor((_, _) => "Ese valor no es válido.");
    mensajes.SetValueMustBeANumberAccessor(_ => "Escribe un número.");
    mensajes.SetValueMustNotBeNullAccessor(_ => "Este dato es obligatorio.");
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

// Números y fechas al estilo de Bolivia, sin depender del idioma de Windows
var bolivia = CultureInfo.GetCultureInfo("es-BO");
CultureInfo.DefaultThreadCurrentCulture = bolivia;
CultureInfo.DefaultThreadCurrentUICulture = bolivia;

var app = builder.Build();

// --- Orden en que se procesa cada solicitud ----------------------------
// CreateScopeForErrors: la página de error empieza de cero, sin repetir la consulta que falló
app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandlingPath = "/Error", CreateScopeForErrors = true });
app.UseStaticFiles();

// Antes de atender la primera visita se ejecutan los scripts pendientes de la base de datos.
// La página de error no lo intenta: se muestra justamente cuando esto falló.
app.Use(async (http, siguiente) =>
{
    if (http.Features.Get<IExceptionHandlerFeature>() is null)
        await http.RequestServices.GetRequiredService<ActualizadorBaseDatos>().ComprobarAsync();
    await siguiente();
});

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
app.MapGet("/fotos/{codigo}", Foto.EnviarAsync).AllowAnonymous(); // la carta se ve sin iniciar sesión

// Al ejecutar desde Visual Studio, la página la abre el programa y no Visual Studio.
// Si la abre Visual Studio, con Brave cree que el navegador se cerró al elegir una foto y apaga el servidor.
if (app.Configuration["ABRIR_NAVEGADOR"] is { Length: > 0 } direccion)
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        try
        {
            Process.Start(new ProcessStartInfo(direccion) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "No se pudo abrir el navegador. Entra a {Direccion}", direccion);
        }
    });
}

app.Run();
