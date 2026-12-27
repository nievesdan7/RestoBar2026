using System.Globalization;
using RestoBar.Web.Modulos.Mesas;

namespace RestoBar.Web.Modulos.Pedidos;

/// <summary>
/// Ubica las mesas en el dibujo del salón. El piso es una cuadrícula que crece con la cantidad de mesas.
/// Las medidas del piso (x hacia la derecha y abajo, y hacia la izquierda y abajo, z la altura) se pasan
/// a la pantalla con la vista isométrica: <see cref="Punto"/>.
/// </summary>
public class Salon
{
    /// <summary>Lado de cada lugar. El mueble ocupa 100 y el resto es pasillo.</summary>
    public const int Lugar = 120;
    /// <summary>Espacio entre las paredes y la primera fila.</summary>
    public const int Pasillo = 34;
    public const int AltoPared = 150;
    const double Margen = 10;

    public int Columnas { get; }
    public int Filas { get; }
    public int Ancho => Pasillo + Columnas * Lugar;
    public int Fondo => Pasillo + Filas * Lugar;
    public List<MesaUbicada> Mesas { get; } = [];
    public List<(int Columna, int Fila)> Libres { get; } = [];

    public Salon(List<MesaEnSala> mesas)
    {
        Columnas = Math.Max(3, (int)Math.Ceiling(Math.Sqrt(mesas.Count)));
        Filas = Math.Max(2, (mesas.Count + Columnas - 1) / Columnas);

        // Las barras van primero, contra la pared de las botellas. Las demás, en su orden
        var lugares = Enumerable.Range(0, Columnas * Filas).Select(i => (Columna: i % Columnas, Fila: i / Columnas)).ToList();
        var orden = mesas.OrderBy(m => m.Tipo != TipoMesa.Barra).ToList();
        for (int i = 0; i < lugares.Count; i++)
        {
            if (i < orden.Count) Mesas.Add(new(orden[i], lugares[i].Columna, lugares[i].Fila));
            else Libres.Add(lugares[i]);
        }
    }

    /// <summary>De medidas del salón a coordenadas del dibujo.</summary>
    public static (double X, double Y) Punto(double x, double y, double z = 0) => ((x - y) * 0.866, (x + y) / 2 - z);

    /// <summary>Esquina de un lugar, donde empieza su mueble.</summary>
    public static (double X, double Y) Esquina(int columna, int fila) =>
        Punto(Pasillo + columna * Lugar, Pasillo + fila * Lugar);

    public double Izquierda => Punto(0, Fondo).X - Margen;
    public double Arriba => -AltoPared - Margen;
    public double AnchoDibujo => Punto(Ancho, 0).X + Margen - Izquierda;
    public double AltoDibujo => Punto(Ancho, Fondo).Y + 2 * Margen - Arriba;

    /// <summary>Lugar que se toca para abrir la mesa, en porcentajes del dibujo.</summary>
    public string Zona(MesaUbicada m)
    {
        var (x, y) = Esquina(m.Columna, m.Fila);
        double ancho = Lugar * 1.732, alto = Lugar;
        return $"left:{N((x - ancho / 2 - Izquierda) / AnchoDibujo * 100)}%;top:{N((y - 15 - Arriba) / AltoDibujo * 100)}%;" +
               $"width:{N(ancho / AnchoDibujo * 100)}%;height:{N(alto / AltoDibujo * 100)}%";
    }

    /// <summary>Contorno para un "path" de SVG.</summary>
    public static string Contorno(params (double X, double Y, double Z)[] puntos) =>
        "M" + string.Join("L", puntos.Select(p => Punto(p.X, p.Y, p.Z)).Select(p => $"{N(p.X)} {N(p.Y)}")) + "z";

    public static string Mover((double X, double Y) p) => $"translate({N(p.X)} {N(p.Y)})";

    /// <summary>Con punto decimal, como lo exigen SVG y CSS.</summary>
    public static string N(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);
}

public record MesaUbicada(MesaEnSala Mesa, int Columna, int Fila);
