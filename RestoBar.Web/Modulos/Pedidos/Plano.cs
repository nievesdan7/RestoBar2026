using System.Globalization;
using RestoBar.Web.Modulos.Mesas;

namespace RestoBar.Web.Modulos.Pedidos;

/// <summary>
/// Plano del local: dónde va cada mesa en el dibujo de wwwroot/img/local.svg.
/// "x" va de la pared izquierda hacia la cocina, "y" del escenario hacia la entrada, y "z" es la altura.
/// La vista isométrica pasa esas medidas a la pantalla: ver <see cref="Punto"/>.
/// </summary>
public static class Plano
{
    // Borde del dibujo, en coordenadas de la pantalla
    public const double Izquierda = -638, Arriba = -156, Ancho = 1236, Alto = 930;

    /// <summary>El salón de la barra está un escalón más alto.</summary>
    const int Escalon = 12;

    /// <summary>Centro de cada mesa: la primera es M1. Las 10 primeras van en el salón del escenario.</summary>
    static readonly (int X, int Y)[] lugares =
    [
        (76, 130), (212, 130),
        (76, 262), (212, 262),
        (76, 394), (212, 394),
        (76, 526), (212, 526),
        (76, 658), (212, 658),
        (368, 118), (368, 246), (368, 374), (368, 628)
    ];

    const int SalonDelEscenario = 10;

    /// <summary>Lugar de una mesa según su código, desde 0. Null si no está en el plano, como M15.</summary>
    static int? Lugar(MesaEnSala m) =>
        m.Codigo.StartsWith('M') && int.TryParse(m.Codigo.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out int n)
        && n >= 1 && n <= lugares.Length ? n - 1 : null;

    public static bool EnSalonDelEscenario(MesaEnSala m) => Lugar(m) < SalonDelEscenario;
    public static bool EnSalonDeLaBarra(MesaEnSala m) => Lugar(m) >= SalonDelEscenario;
    public static bool FueraDelPlano(MesaEnSala m) => Lugar(m) == null && m.Tipo != TipoMesa.Barra;

    /// <summary>De medidas del local a coordenadas del dibujo.</summary>
    public static (double X, double Y) Punto(double x, double y, double z = 0) => ((x - y) * 0.866, (x + y) / 2 - z);

    /// <summary>Lo que se toca para abrir la mesa: un rectángulo del piso, que en el dibujo se ve como un rombo.</summary>
    public static string Zona(MesaEnSala m)
    {
        if (m.Tipo == TipoMesa.Barra) return Zona(436, 80, 508, 430, Escalon + 14);
        int i = Lugar(m)!.Value;
        var (x, y) = lugares[i];
        return Zona(x - 62, y - 60, x + 62, y + 60, i < SalonDelEscenario ? 8 : Escalon + 8);
    }

    static string Zona(double x0, double y0, double x1, double y1, double z)
    {
        (double X, double Y)[] p = [Punto(x0, y0, z), Punto(x1, y0, z), Punto(x1, y1, z), Punto(x0, y1, z)];
        double izquierda = p[3].X, arriba = p[0].Y, ancho = p[1].X - izquierda, alto = p[2].Y - arriba;
        string rombo = string.Join(",", p.Select(q => $"{N((q.X - izquierda) / ancho * 100)}% {N((q.Y - arriba) / alto * 100)}%"));
        return $"left:{N((izquierda - Izquierda) / Ancho * 100)}%;top:{N((arriba - Arriba) / Alto * 100)}%;" +
               $"width:{N(ancho / Ancho * 100)}%;height:{N(alto / Alto * 100)}%;--rombo:polygon({rombo})";
    }

    /// <summary>Letreros pintados en el local. "En" dice sobre qué se pintan.</summary>
    public static readonly (string Texto, string En, double X, double Y, double Z)[] Letreros =
    [
        ("Escenario", "frente", 136, 59, 3),
        ("Entrada", "piso", 79, 736.5, -12),
        ("Empleados", "piso", 450, 752, -12),
        ("Parrilla", "piso", 609, 810, -12),
        ("Caja", "frente", 485, 424, 24),
        ("Cocina", "piso-largo", 641, 460, Escalon),
        ("Segundo piso", "frente", 534, 3, 123),
        ("Próximamente", "frente", 534, 3, 108)
    ];

    /// <summary>Inclina el texto para que parezca pintado en el piso o en una cara que mira hacia la entrada.</summary>
    public static string Inclinar(string en, double x, double y, double z)
    {
        var (a, b) = Punto(x, y, z);
        string ejes = en switch
        {
            "piso" => ".866 .5 -.866 .5",
            "piso-largo" => ".866 -.5 .866 .5",
            _ => ".866 .5 0 1"
        };
        return $"matrix({ejes} {N(a)} {N(b)})";
    }

    /// <summary>Con punto decimal, como lo exigen SVG y CSS.</summary>
    public static string N(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);
}
