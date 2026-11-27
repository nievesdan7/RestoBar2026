using System;
using System.Data;
using CapaAD;

namespace CapaRN
{
    public class apedido
    {
        private CLConexionPGSQL Conexion = new CLConexionPGSQL();

        public DataTable ListaCabecera(string where)
        {
            string sql = "select papecodped, capecodmes, capeestped, capeobsped, " +
                         "capetotped, capefeccre from apedido";
            if (where.Replace(" ", "") != "")
                sql += " where " + where;
            sql += " order by capefeccre";

            Conexion.Conectar();
            Conexion.PrepararComando(sql);
            try { return Conexion.EjecutarConsulta("apedido"); }
            finally { Conexion.Desconectar(); }
        }

        public DataTable ListaDetalle(string codPedido)
        {
            string sql = "select p.capdnompro, d.cpdecanpro, d.cpdepreuni, " +
                         "(d.cpdecanpro * d.cpdepreuni) as subtotal " +
                         "from apeddet d join aproduc p on p.papdcodpro = d.fpdecodpro " +
                         "where d.fpdecodped = @cod order by d.ppdecoddet";

            Conexion.Conectar();
            Conexion.PrepararComando(sql);
            Conexion.AsignarParametroCadena("@cod", codPedido);
            try { return Conexion.EjecutarConsulta("apeddet"); }
            finally { Conexion.Desconectar(); }
        }

        /// <summary>
        /// Cambia el estado solo si el pedido sigue en el estado esperado
        /// (evita pisar un cambio hecho desde otra PC). Devuelve filas afectadas.
        /// </summary>
        public int CambiarEstado(string codPedido, string estadoActual, string estadoNuevo)
        {
            string sql = "update apedido set capeestped = @nuevo, capefecmod = @fec " +
                         "where papecodped = @cod and capeestped = @actual";

            Conexion.Conectar();
            Conexion.PrepararComando(sql);
            Conexion.AsignarParametroCadena("@nuevo", estadoNuevo);
            Conexion.AsignarParametroFechaHora("@fec", DateTime.Now);
            Conexion.AsignarParametroCadena("@cod", codPedido);
            Conexion.AsignarParametroCadena("@actual", estadoActual);
            int filas = Conexion.EjecutarNoConsulta();
            Conexion.Desconectar();
            return filas;
        }
    }
}