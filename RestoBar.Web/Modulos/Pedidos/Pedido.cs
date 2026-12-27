using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Pedidos;

/// <summary>Los mismos valores que acepta apedido.capeestped.</summary>
public static class EstadoPedido
{
    public const string EnPreparacion = "EN PREPARACION";
    public const string Entregado = "ENTREGADO";
    public const string Cancelado = "CANCELADO";

    public static string Texto(string estado) => estado switch
    {
        EnPreparacion => "En preparación",
        Entregado => "Entregado",
        _ => "Cancelado"
    };
}

/// <summary>No hay stock para el pedido. El mensaje nombra lo que falta y cuánto queda: es para el personal.</summary>
public class SinStockException(string mensaje) : ReglaException(mensaje);

/// <summary>Los mismos valores que acepta apagos.capgmetpag.</summary>
public static class MetodoPago
{
    public const string Efectivo = "EFECTIVO";
    public const string Qr = "QR";
    public static string Texto(string metodo) => metodo == Qr ? "QR" : "Efectivo";
}

/// <summary>Un pedido con sus productos y pagos.</summary>
public class Pedido
{
    public string Codigo { get; set; } = "";
    public string Mesa { get; set; } = "";
    public string NombreMesa { get; set; } = "";
    public string Estado { get; set; } = "";
    public string Observacion { get; set; } = "";
    public decimal Total { get; set; }
    public decimal Pagado { get; set; }
    public DateTime Fecha { get; set; }
    /// <summary>Quien lo registró. Vacío si lo hizo el cliente con el QR de su mesa.</summary>
    public string Usuario { get; set; } = "";
    public bool EsDeCliente => Usuario == "";
    public string Atendio => EsDeCliente ? "Cliente, desde su mesa" : Usuario;
    public List<LineaPedido> Lineas { get; } = [];

    public decimal Debe => Estado == EstadoPedido.Cancelado ? 0 : Total - Pagado;

    /// <summary>"apedido-000000000012" se muestra como "12".</summary>
    public string Numero => Codigo[(Codigo.IndexOf('-') + 1)..].TrimStart('0');

    public string Hace()
    {
        int minutos = Math.Max(0, (int)(DateTime.Now - Fecha).TotalMinutes);
        return minutos switch
        {
            < 1 => "ahora mismo",
            < 60 => $"hace {minutos} min",
            < 1440 => $"hace {minutos / 60} h {minutos % 60} min",
            _ => Fecha.ToString("dd/MM/yyyy HH:mm")
        };
    }
}

public record LineaPedido(string Producto, int Cantidad, decimal Precio)
{
    public decimal Subtotal => Cantidad * Precio;
}

public record Pago(string Codigo, string Metodo, decimal Monto, string Referencia, bool Valido, DateTime Fecha, string Usuario);

/// <summary>Una mesa en la pantalla principal de pedidos.</summary>
public record MesaEnSala(string Codigo, string Nombre, string Tipo, int Pedidos, int EnPreparacion, decimal Debe)
{
    public string Estado => Pedidos == 0 ? "Libre" : Debe > 0 ? Formato.Dinero(Debe) : "Pagada";
}

/// <summary>Un producto que se puede pedir.</summary>
/// <param name="Quedan">Cuántos se pueden vender con el stock actual. Null si no lleva control (falta su receta).</param>
public record ProductoEnCarta(string Codigo, string Nombre, string Descripcion, string Categoria, decimal Precio, string? RutaFoto, int? Quedan);
