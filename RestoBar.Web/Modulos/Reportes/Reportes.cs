namespace RestoBar.Web.Modulos.Reportes;

/// <summary>Resumen de un día, o de un mes si el rango es largo.</summary>
/// <param name="Vendido">Total de los pedidos no cancelados que se tomaron en esa fecha.</param>
/// <param name="Efectivo">Pagos válidos recibidos en esa fecha, aunque el pedido sea de antes.</param>
public record VentasDeFecha(DateOnly Fecha, int Pedidos, decimal Vendido, decimal Efectivo, decimal Qr);

public record ProductoVendido(string Nombre, string Categoria, int Unidades, decimal Monto);

/// <param name="Codigo">Código del ingrediente o del producto, para enlazar a su página.</param>
public record ArticuloBajo(string Codigo, bool EsIngrediente, string Nombre, string Unidad, decimal Hay, decimal Minimo);
