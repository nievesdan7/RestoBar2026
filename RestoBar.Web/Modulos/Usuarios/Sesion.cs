using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;

namespace RestoBar.Web.Modulos.Usuarios;

/// <summary>
/// La sesión es una cookie cifrada con el código, nombre y rol del usuario.
/// En cada página se comprueba contra la base de datos que siga siendo válida.
/// </summary>
public static class Sesion
{
    const string ClaimSello = "sello";
    const string ClaimDebeCambiarClave = "debe-cambiar-clave";

    public static string Codigo(this ClaimsPrincipal p) => p.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public static bool DebeCambiarClave(this ClaimsPrincipal p) => p.HasClaim(ClaimDebeCambiarClave, "si");

    public static Task IniciarAsync(HttpContext http, Usuario u) =>
        http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, CrearIdentidad(u));

    static ClaimsPrincipal CrearIdentidad(Usuario u)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Codigo),
            new(ClaimTypes.Name, u.NombreCompleto),
            new(ClaimTypes.Role, u.Rol),
            new(ClaimSello, u.Sello)
        };
        if (u.DebeCambiarClave) claims.Add(new(ClaimDebeCambiarClave, "si"));
        return new(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    /// <summary>
    /// Se ejecuta en cada solicitud. Si el usuario fue inhabilitado o cambió su contraseña,
    /// la sesión termina; si cambió su nombre o su rol, se aplica de inmediato.
    /// </summary>
    public static async Task ComprobarAsync(CookieValidatePrincipalContext contexto)
    {
        // Al mostrar la página de error no se consulta: quizá lo que falló es la base de datos
        if (contexto.HttpContext.Features.Get<IExceptionHandlerFeature>() != null) return;

        var repo = contexto.HttpContext.RequestServices.GetRequiredService<UsuarioRepositorio>();
        Usuario? u = await repo.BuscarPorCodigoAsync(contexto.Principal!.Codigo());

        if (u is { Activo: true } && u.Sello == contexto.Principal!.FindFirstValue(ClaimSello))
        {
            contexto.ReplacePrincipal(CrearIdentidad(u));
            return;
        }
        contexto.RejectPrincipal();
        await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
