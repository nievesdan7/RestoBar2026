namespace RestoBar.Web.Comun;

/// <summary>Una regla del negocio no se cumplió. Su mensaje se le puede mostrar a la persona.</summary>
public class ReglaException(string mensaje) : Exception(mensaje);
