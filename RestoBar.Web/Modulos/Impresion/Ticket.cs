namespace RestoBar.Web.Modulos.Impresion;

public enum Estilo { Normal, Negrita, Centrado, Titulo, Separador }

/// <param name="Derecha">Texto alineado a la derecha en la misma línea, como un monto.</param>
public record LineaTicket(string Texto, string Derecha = "", Estilo Estilo = Estilo.Normal);

/// <summary>
/// Contenido de una comanda o un recibo, sin decidir cómo se imprime. La página lo muestra
/// como HTML y EscPos lo convierte en órdenes para una térmica: así ambos salen iguales.
/// </summary>
public class Ticket(string nombre)
{
    /// <summary>Título de la página y nombre sugerido al guardar en PDF.</summary>
    public string Nombre { get; } = nombre;
    public List<LineaTicket> Lineas { get; } = [];

    public void Agregar(string texto, string derecha = "", Estilo estilo = Estilo.Normal) =>
        Lineas.Add(new(texto, derecha, estilo));

    /// <summary>Agrega la línea solo si hay algo que mostrar.</summary>
    public void SiHay(string? texto, string antes = "", Estilo estilo = Estilo.Centrado)
    {
        if (!string.IsNullOrWhiteSpace(texto)) Agregar(antes + texto.Trim(), estilo: estilo);
    }

    public void Separar() => Agregar("", estilo: Estilo.Separador);
}
