using System;
using System.Collections.Generic;
using System.Text;
//Libreria para acceso a datos
using System.Data.Common; 
//Libreria para acceso a Capa de Acceso a Datos
using CapaAD;

namespace CapaRN
{
	public class aingred {

		#region Campos
            private bool _caigesting;
            private decimal _caigcaning;
            private DateTime _caigfeccre;
            private DateTime _caigfecmod;
            private string _paigcoding;
            private string _caignoming;
            //Instancia para conexion a PostgreSQL 8.2
            private CLConexionPGSQL Conexion;
		#endregion 

		#region Propiedades
		    public bool caigesting
            { 
                get{ return this._caigesting;}
                set{ this._caigesting = value;}
            } 
		    public decimal caigcaning
            { 
                get{ return this._caigcaning;}
                set{ this._caigcaning = value;}
            } 
		    public DateTime caigfeccre
            { 
                get{ return this._caigfeccre;}
                set{ this._caigfeccre = value;}
            } 
		    public DateTime caigfecmod
            { 
                get{ return this._caigfecmod;}
                set{ this._caigfecmod = value;}
            } 
		    public string paigcoding
            { 
                get{ return this._paigcoding;}
                set{ this._paigcoding = value;}
            } 
		    public string caignoming
            { 
                get{ return this._caignoming;}
                set{ this._caignoming = value;}
            } 
        #endregion

        #region Constructor
            public aingred()
            { 
		        this._caigesting = true;
		        this._caigcaning = 0;
		        this._caigfeccre = DateTime.Now;
		        this._caigfecmod = DateTime.Now;
		        this._paigcoding = "";
		        this._caignoming = "";
                this.Conexion = new CLConexionPGSQL();            } 
        #endregion

        #region Metodos
            public bool ObtenerDatos() 
            { 
                this.Conexion.Conectar();
			    string sql = "select " +
                                     "caigesting," +
                                     "caigcaning," +
                                     "caigfeccre," +
                                     "caigfecmod," +
                                     "paigcoding," +
                                     "caignoming " + 
                             "from aingred " +
                             "where "+
                                    "paigcoding = @paigcoding";

                this.Conexion.PrepararComando(sql);

                this.Conexion.AsignarParametroCadena("@paigcoding",this._paigcoding);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._caigesting=ResultadoConsulta.GetBoolean(0);
                    this._caigcaning=ResultadoConsulta.GetDecimal(1);
                    this._caigfeccre=ResultadoConsulta.GetDateTime(2);
                    this._caigfecmod=ResultadoConsulta.GetDateTime(3);
                    this._paigcoding=ResultadoConsulta.GetString(4);
                    this._caignoming=ResultadoConsulta.GetString(5);
                    this.Conexion.Desconectar();

                    return true;
                }
                else
                {
                    this.Conexion.Desconectar();
                    return false;
                }
            }
            public bool ObtenerDatosNombre(bool modificar, string nombre)
            {
                this.Conexion.Conectar();
                string sql = "select " +
                                     "caigesting," +
                                     "caigcaning," +
                                     "caigfeccre," +
                                     "caigfecmod," +
                                     "paigcoding," +
                                     "caignoming " +
                             "from aingred " +
                             "where " +
                                    "caignoming = @caignoming";
                if (modificar)
                {
                    sql += " and caignoming!='" + nombre + "'";
                }

                this.Conexion.PrepararComando(sql);

                this.Conexion.AsignarParametroCadena("@caignoming", this._caignoming);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._caigesting = ResultadoConsulta.GetBoolean(0);
                    this._caigcaning = ResultadoConsulta.GetDecimal(1);
                    this._caigfeccre = ResultadoConsulta.GetDateTime(2);
                    this._caigfecmod = ResultadoConsulta.GetDateTime(3);
                    this._paigcoding = ResultadoConsulta.GetString(4);
                    this._caignoming = ResultadoConsulta.GetString(5);
                    this.Conexion.Desconectar();

                    return true;
                }
                else
                {
                    this.Conexion.Desconectar();
                    return false;
                }
            }
            public bool VerificarExistencia()
            { 
                this.Conexion.Conectar(); 
			    string sql = "select " + 
                                     "caigesting," +
                                     "caigcaning," +
                                     "caigfeccre," +
                                     "caigfecmod," +
                                     "paigcoding," +
                                     "caignoming " + 
                             "from aingred " +
                             "where " +
                                    "paigcoding = @paigcoding";
 
                this.Conexion.PrepararComando(sql); 

                this.Conexion.AsignarParametroCadena("@paigcoding",this._paigcoding);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.HasRows)
                {
                this.Conexion.Desconectar();

                    return true;
                }
                else 
                { 

                this.Conexion.Desconectar();
                    return false;
                } 
            } 
            public bool Grabar()
            { 
                if (this.VerificarExistencia())
                {
                    return false;
                }
                else 
                { 
                    this.Conexion.Conectar();
			        string sql = "insert into aingred (" +
                                                       "caigesting," +
                                                       "caigcaning," +
                                                       "caigfeccre," +
                                                       "caigfecmod," +
                                                       "paigcoding," +
                                                       "caignoming" +
                                                       ") " +
	                             "values (" + 
                                          "@caigesting," +
                                          "@caigcaning," +
                                          "@caigfeccre," +
                                          "@caigfecmod," +
                                          "@paigcoding," +
                                          "@caignoming" +
                                                       ")";

                    this.Conexion.PrepararComando(sql);

                    this.Conexion.AsignarParametroLogico("@caigesting",this._caigesting);
                    this.Conexion.AsignarParametroDecimal("@caigcaning",this._caigcaning);
                    this.Conexion.AsignarParametroFechaHora("@caigfeccre",this._caigfeccre);
                    this.Conexion.AsignarParametroFechaHora("@caigfecmod",this._caigfecmod);
                    this.Conexion.AsignarParametroCadena("@paigcoding",this._paigcoding);
                    this.Conexion.AsignarParametroCadena("@caignoming",this._caignoming);

                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();

                    return true;
                } 
            } 
            public bool Modificar()
            { 
                if (!this.VerificarExistencia())
                {
                    return false;
                }
                else 
                { 
                    this.Conexion.Conectar();
			        string sql = "update aingred set " +
                                                     "caigesting = @caigesting, " +
                                                     "caigcaning = @caigcaning, " +
                                                     "caigfeccre = @caigfeccre, " +
                                                     "caigfecmod = @caigfecmod, " +
                                                     "caignoming = @caignoming" +
                                 " where " +
                                        "paigcoding = @paigcoding";
 
                this.Conexion.PrepararComando(sql); 

                    this.Conexion.AsignarParametroLogico("@caigesting",this._caigesting);
                    this.Conexion.AsignarParametroDecimal("@caigcaning",this._caigcaning);
                    this.Conexion.AsignarParametroFechaHora("@caigfeccre",this._caigfeccre);
                    this.Conexion.AsignarParametroFechaHora("@caigfecmod",this._caigfecmod);
                    this.Conexion.AsignarParametroCadena("@paigcoding",this._paigcoding);
                    this.Conexion.AsignarParametroCadena("@caignoming",this._caignoming);

                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();

                    return true;
                }
            }
            public List<aingred> Lista(string where)
            { 
                List<aingred> ListaResultado = new List<aingred>();
                this.Conexion.Conectar(); 
			    string sql = "select " + 
                                     "caigesting," +
                                     "caigcaning," +
                                     "caigfeccre," +
                                     "caigfecmod," +
                                     "paigcoding," +
                                     "caignoming " + 
                             "from aingred " ;
 
                if (where.Replace(" ", "") != "")
                {
                    sql+= "where " + where;
                }

 
                this.Conexion.PrepararComando(sql); 
                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta!=null)
                {
                    while (ResultadoConsulta.Read())
                    {
                          aingred Auxiliar = new aingred();
                          Auxiliar.caigesting = ResultadoConsulta.GetBoolean(0);
                          Auxiliar.caigcaning = ResultadoConsulta.GetDecimal(1);
                          Auxiliar.caigfeccre = ResultadoConsulta.GetDateTime(2);
                          Auxiliar.caigfecmod = ResultadoConsulta.GetDateTime(3);
                          Auxiliar.paigcoding = ResultadoConsulta.GetString(4);
                          Auxiliar.caignoming = ResultadoConsulta.GetString(5);
                          ListaResultado.Add(Auxiliar);
                    }

                }
                this.Conexion.Desconectar();
                return ListaResultado;
            }


            public bool actualizarPesos(List<aingred> listaIngredientes)
            {
                this.Conexion.Conectar();
                string sql = "";
                foreach (aingred ingrediente in listaIngredientes)
                {
                    sql += "update aingred set " +
                                 "caigcaning = @caigcaning " +
                                 "where " +
                                 "paigcoding = @paigcoding;";
                    this.Conexion.PrepararComando(sql);
                    this.Conexion.AsignarParametroDecimal("@caigcaning", ingrediente.caigcaning);
                    this.Conexion.AsignarParametroCadena("@paigcoding", ingrediente.paigcoding);

                    sql = this.Conexion.ObtenerSQL();
                }
                this.Conexion.EjecutarTransaccion();
                this.Conexion.Desconectar();
                return true;
            }
        #endregion

    }
}

