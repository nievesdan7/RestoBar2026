namespace RestoBar.Web.Modulos.Reportes;

/// <summary>Fechas de un reporte. Llegan en la dirección: ?desde=2026-12-01&amp;hasta=2026-12-31</summary>
public class Rango
{
    /// <summary>
    /// Hora en que termina la noche. Lo que pasa antes de esta hora cuenta para el día anterior:
    /// con 6, un pedido del domingo a la 1:00 es una venta del sábado.
    /// </summary>
    public static readonly TimeSpan Cierre = TimeSpan.FromHours(6);

    const int MaximoDias = 366 * 5;
    static readonly DateOnly primera = new(2000, 1, 1);

    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }

    public DateOnly Inicio => Desde!.Value;
    public DateOnly Fin => Hasta!.Value;
    public int Dias => Fin.DayNumber - Inicio.DayNumber + 1;

    /// <summary>Con muchos días el gráfico no se entendería, así que se agrupa por mes.</summary>
    public bool PorMes => Dias > 62;

    /// <summary>Completa lo que falte y corrige lo que no tenga sentido. Sin fechas, son los últimos 7 días.</summary>
    public void Completar()
    {
        // La fecha mínima también protege a la base: para PostgreSQL, el 01/01/0001 es "menos infinito"
        DateOnly Limitar(DateOnly fecha) => fecha < primera ? primera : fecha > Hoy ? Hoy : fecha;

        Hasta = Limitar(Hasta ?? Hoy);
        Desde = Limitar(Desde ?? Fin.AddDays(-6));
        if (Desde > Hasta) (Desde, Hasta) = (Hasta, Desde);
        if (Dias > MaximoDias) Desde = Fin.AddDays(1 - MaximoDias);
    }

    /// <summary>Rangos de un toque.</summary>
    public static (string Nombre, DateOnly Desde, DateOnly Hasta)[] Rapidos()
    {
        var hoy = Hoy;
        var mes = new DateOnly(hoy.Year, hoy.Month, 1);
        return
        [
            ("Hoy", hoy, hoy),
            ("7 días", hoy.AddDays(-6), hoy),
            ("Este mes", mes, hoy),
            ("Mes pasado", mes.AddMonths(-1), mes.AddDays(-1)),
            ("Este año", new(hoy.Year, 1, 1), hoy)
        ];
    }

    static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Now - Cierre);
}
