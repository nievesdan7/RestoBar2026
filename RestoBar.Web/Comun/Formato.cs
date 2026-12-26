namespace RestoBar.Web.Comun;

/// <summary>Una sola forma de escribir montos y cantidades en toda la página.</summary>
public static class Formato
{
    public static string Dinero(decimal monto) => $"Bs {monto:N2}";

    /// <summary>Sin ceros sobrantes: 250 y no 250,00.</summary>
    public static string Cantidad(decimal cantidad) => cantidad.ToString("#,0.##");
}
