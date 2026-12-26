using System.Text;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>
/// Convierte un ticket en bytes ESC/POS, el lenguaje de las impresoras térmicas.
/// Cada orden empieza con el byte ESC (27) o GS (29), seguido de una letra y un valor.
/// </summary>
public static class EscPos
{
    const byte ESC = 27, GS = 29;

    // Tabla de letras 850: tiene tildes, ñ y signos ¿ ¡ en un solo byte
    static readonly Encoding letras = CodePagesEncodingProvider.Instance.GetEncoding(850)!;

    public static byte[] Convertir(Ticket ticket, int columnas)
    {
        using var salida = new MemoryStream();
        void Orden(params byte[] bytes) => salida.Write(bytes);
        void Linea(string texto) => salida.Write(letras.GetBytes(texto + "\n"));

        Orden(ESC, (byte)'@');     // reiniciar
        Orden(ESC, (byte)'t', 2);  // usar la tabla 850

        foreach (var l in ticket.Lineas)
        {
            bool titulo = l.Estilo == Estilo.Titulo;
            bool centrado = titulo || l.Estilo == Estilo.Centrado;
            Orden(ESC, (byte)'a', (byte)(centrado ? 1 : 0));                             // alinear
            Orden(ESC, (byte)'E', (byte)(titulo || l.Estilo == Estilo.Negrita ? 1 : 0)); // negrita
            Orden(GS, (byte)'!', (byte)(titulo ? 0x11 : 0));                             // doble ancho y alto

            if (l.Estilo == Estilo.Separador)
                Linea(new string('-', columnas));
            else
                foreach (string renglon in Renglones(l, titulo ? columnas / 2 : columnas)) Linea(renglon);
        }

        Orden(ESC, (byte)'d', 4);     // avanzar 4 líneas
        Orden(GS, (byte)'V', 66, 0);  // cortar el papel
        return salida.ToArray();
    }

    /// <summary>Parte el texto en renglones sin cortar palabras y pone el monto a la derecha del primero.</summary>
    static IEnumerable<string> Renglones(LineaTicket l, int ancho)
    {
        int libre = l.Derecha == "" ? ancho : Math.Max(8, ancho - l.Derecha.Length - 1);
        var renglones = new List<string>();
        string actual = "";
        foreach (string palabra in l.Texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            string resto = palabra;
            if (actual != "" && actual.Length + 1 + resto.Length > libre)
            {
                renglones.Add(actual);
                actual = "";
            }
            while (resto.Length > libre) // una palabra más larga que el papel
            {
                renglones.Add(resto[..libre]);
                resto = resto[libre..];
            }
            actual = actual == "" ? resto : $"{actual} {resto}";
        }
        renglones.Add(actual);

        if (l.Derecha != "") renglones[0] = renglones[0].PadRight(Math.Max(0, ancho - l.Derecha.Length)) + l.Derecha;
        return renglones;
    }
}
