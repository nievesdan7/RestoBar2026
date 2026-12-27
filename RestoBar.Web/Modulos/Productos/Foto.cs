using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Productos;

/// <summary>
/// Fotos de productos. Se guardan en Base64 en aproduc.capdfotpro, igual que en el escritorio.
/// El navegador las achica antes de enviarlas (wwwroot/js/foto.js).
/// </summary>
public static class Foto
{
    const int MaximoBytes = 5 * 1024 * 1024;

    public static async Task<string> LeerAsync(IFormFile archivo)
    {
        if (archivo.Length > MaximoBytes) throw new ReglaException("La foto pesa demasiado. El máximo es 5 MB.");
        using var memoria = new MemoryStream();
        await archivo.CopyToAsync(memoria);
        byte[] bytes = memoria.ToArray();
        if (Tipo(bytes) == null) throw new ReglaException("Ese archivo no es una foto JPG, PNG o WebP.");
        return Convert.ToBase64String(bytes);
    }

    /// <summary>Reconoce el formato por sus primeros bytes. No se confía en el nombre del archivo.</summary>
    public static string? Tipo(ReadOnlySpan<byte> b) =>
        b.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? "image/jpeg" :
        b.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) ? "image/png" :
        b.Length > 12 && b.StartsWith("RIFF"u8) && b[8..12].SequenceEqual("WEBP"u8) ? "image/webp" : null;

    /// <summary>Dirección /fotos/{codigo}. El personal ve todas; los clientes, solo las de productos que están en la carta.</summary>
    public static async Task<IResult> EnviarAsync(string codigo, ProductoRepositorio productos, HttpContext http)
    {
        bool esPersonal = http.User.IsInRole(Roles.Administrador) || http.User.IsInRole(Roles.Mesero);
        string? base64 = await productos.FotoAsync(codigo, soloEnCarta: !esPersonal);
        if (string.IsNullOrWhiteSpace(base64)) return Results.NotFound();
        byte[] bytes = Convert.FromBase64String(base64);
        if (Tipo(bytes) is not { } tipo) return Results.NotFound();
        http.Response.Headers.CacheControl = "private, max-age=86400";
        return Results.File(bytes, tipo);
    }
}
