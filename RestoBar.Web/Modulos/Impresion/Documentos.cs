using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Negocio;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>Arma los tickets. Para cambiar qué dice una comanda o un recibo se edita solo este archivo.</summary>
public class Documentos(PedidoRepositorio pedidos, PagoRepositorio pagos, NegocioRepositorio negocio)
{
    /// <summary>Lo que lee la cocina: grande y sin precios. Null si el pedido no existe.</summary>
    public async Task<Ticket?> ComandaAsync(string codigo)
    {
        if (await pedidos.BuscarAsync(codigo) is not { } p) return null;

        var t = new Ticket($"Comanda {p.Numero}");
        t.Agregar(p.NombreMesa, estilo: Estilo.Titulo);
        if (p.Estado == EstadoPedido.Cancelado) t.Agregar("CANCELADO", estilo: Estilo.Titulo);
        t.Agregar($"Pedido {p.Numero}", p.Fecha.ToString("dd/MM HH:mm"));
        t.SiHay(p.Usuario, "Atiende: ", Estilo.Normal);
        t.Separar();
        foreach (var l in p.Lineas) t.Agregar($"{l.Cantidad} x {l.Producto}", estilo: Estilo.Negrita);
        if (p.Observacion != "")
        {
            t.Separar();
            t.Agregar($"OJO: {p.Observacion}", estilo: Estilo.Negrita);
        }
        return t;
    }

    /// <summary>
    /// Recibo de uno o varios pedidos de la misma mesa. Mientras se deba algo se llama
    /// "Cuenta". Null si no hay ningún pedido que mostrar.
    /// </summary>
    public async Task<Ticket?> ReciboAsync(string[] codigos)
    {
        var lista = (await pedidos.VariosAsync(codigos)).Where(p => p.Estado != EstadoPedido.Cancelado).ToList();
        if (lista.Count == 0 || lista.Any(p => p.Mesa != lista[0].Mesa)) return null;

        decimal total = lista.Sum(p => p.Total), debe = lista.Sum(p => p.Debe);
        string numeros = string.Join(", ", lista.Select(p => p.Numero));
        string tipo = debe > 0 ? "Cuenta" : "Recibo";
        var datos = await negocio.ObtenerAsync();

        var t = new Ticket($"{tipo} {numeros}");
        t.Agregar(datos.Nombre!, estilo: Estilo.Titulo);
        t.SiHay(datos.Direccion);
        t.SiHay(datos.Telefono, "Tel. ");
        t.SiHay(datos.Nit, "NIT ");
        t.Separar();
        t.Agregar(tipo.ToUpperInvariant(), DateTime.Now.ToString("dd/MM/yyyy HH:mm"), Estilo.Negrita);
        t.Agregar(lista[0].NombreMesa, $"{(lista.Count == 1 ? "Pedido" : "Pedidos")} {numeros}");
        t.SiHay(string.Join(", ", lista.Select(p => p.Usuario).Where(u => u != "").Distinct()), "Atendió: ", Estilo.Normal);
        t.Separar();

        // El mismo producto pedido dos veces sale en una sola línea
        foreach (var g in lista.SelectMany(p => p.Lineas).GroupBy(l => (l.Producto, l.Precio)))
            t.Agregar($"{g.Sum(l => l.Cantidad)} x {g.Key.Producto}", g.Sum(l => l.Subtotal).ToString("N2"));

        t.Separar();
        t.Agregar("TOTAL", Formato.Dinero(total), Estilo.Negrita);
        foreach (var (metodo, monto) in await pagos.PorMetodoAsync([.. lista.Select(p => p.Codigo)]))
            t.Agregar($"Pagado en {(metodo == MetodoPago.Qr ? "QR" : "efectivo")}", Formato.Dinero(monto));
        if (debe > 0) t.Agregar("DEBE", Formato.Dinero(debe), Estilo.Negrita);
        t.Separar();
        t.SiHay(datos.Pie);
        t.Agregar("Este documento no es una factura", estilo: Estilo.Centrado);
        return t;
    }
}
