using System;
using System.Collections.Generic;
using System.Text;
//Libreria para acceso a datos
using System.Data.Common; 
//Libreria para acceso a Capa de Acceso a Datos
using CapaAD;

namespace CapaRN
{
	public class areceta {

		#region Campos
            private bool _careestrec;
            private decimal _carecaning;
            private DateTime _carefeccre;
            private DateTime _carefecmod;
            private string _parecodrec;
            private string _farecodpro;
            //Instancia para conexion a PostgreSQL 8.2
            private CLConexionPGSQL Conexion;
		#endregion 

		#region Propiedades
		    public bool careestrec
            { 
                get{ return this._careestrec;}
                set{ this._careestrec = value;}
            }
            public decimal carecaning
            {
                get { return this._carecaning; }
                set { this._carecaning = value; }
            }
            public DateTime carefeccre
            { 
                get{ return this._carefeccre;}
                set{ this._carefeccre = value;}
            } 
		    public DateTime carefecmod
            { 
                get{ return this._carefecmod;}
                set{ this._carefecmod = value;}
            } 
		    public string parecodrec
            { 
                get{ return this._parecodrec;}
                set{ this._parecodrec = value;}
            } 
		    public string farecodpro
            { 
                get{ return this._farecodpro;}
                set{ this._farecodpro = value;}
            } 
        #endregion

        #region Constructor
            public areceta()
            { 
		        this._careestrec = true;
                this._carecaning = 0;
                this._carefeccre = DateTime.Now;
		        this._carefecmod = DateTime.Now;
		        this._parecodrec = "";
		        this._farecodpro = "";
                this.Conexion = new CLConexionPGSQL();            } 
        #endregion

        #region Metodos
            public bool ObtenerDatos() 
            { 
                this.Conexion.Conectar();
			    string sql = "select " +
                                     "careestrec," +
                                     "carecaning," +
                                     "carefeccre," +
                                     "carefecmod," +
                                     "parecodrec," +
                                     "farecodpro " + 
                             "from areceta " +
                             "where "+
                                    "parecodrec = @parecodrec";

                this.Conexion.PrepararComando(sql);

                this.Conexion.AsignarParametroCadena("@parecodrec",this._parecodrec);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._careestrec=ResultadoConsulta.GetBoolean(0);
                    this._carecaning = ResultadoConsulta.GetDecimal(1);
                    this._carefeccre=ResultadoConsulta.GetDateTime(2);
                    this._carefecmod=ResultadoConsulta.GetDateTime(3);
                    this._parecodrec=ResultadoConsulta.GetString(4);
                    this._farecodpro=ResultadoConsulta.GetString(5);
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
                                     "careestrec," +
                                     "carecaning," +
                                     "carefeccre," +
                                     "carefecmod," +
                                     "parecodrec," +
                                     "farecodpro " + 
                             "from areceta " +
                             "where " +
                                    "parecodrec = @parecodrec";
 
                this.Conexion.PrepararComando(sql); 

                this.Conexion.AsignarParametroCadena("@parecodrec",this._parecodrec);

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
			        string sql = "insert into areceta (" +
                                                       "careestrec," +
                                                       "carecaning," +
                                                       "carefeccre," +
                                                       "carefecmod," +
                                                       "parecodrec," +
                                                       "farecodpro" +
                                                       ") " +
	                             "values (" + 
                                          "@careestrec," +
                                          "@carecaning," +
                                          "@carefeccre," +
                                          "@carefecmod," +
                                          "@parecodrec," +
                                          "@farecodpro" +
                                                       ")";

                    this.Conexion.PrepararComando(sql);

                    this.Conexion.AsignarParametroLogico("@careestrec",this._careestrec);
                    this.Conexion.AsignarParametroDecimal("@carecaning", this._carecaning);
                    this.Conexion.AsignarParametroFechaHora("@carefeccre",this._carefeccre);
                    this.Conexion.AsignarParametroFechaHora("@carefecmod",this._carefecmod);
                    this.Conexion.AsignarParametroCadena("@parecodrec",this._parecodrec);
                    this.Conexion.AsignarParametroCadena("@farecodpro",this._farecodpro);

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
			        string sql = "update areceta set " +
                                                     "careestrec = @careestrec, " +
                                                     "carecaning = @carecaning, " +
                                                     "carefeccre = @carefeccre, " +
                                                     "carefecmod = @carefecmod, " +
                                                     "farecodpro = @farecodpro" +
                                 " where " +
                                        "parecodrec = @parecodrec";
 
                this.Conexion.PrepararComando(sql); 

                    this.Conexion.AsignarParametroLogico("@careestrec",this._careestrec);
                    this.Conexion.AsignarParametroDecimal("@carecaning", this._carecaning);
                    this.Conexion.AsignarParametroFechaHora("@carefeccre",this._carefeccre);
                    this.Conexion.AsignarParametroFechaHora("@carefecmod",this._carefecmod);
                    this.Conexion.AsignarParametroCadena("@parecodrec",this._parecodrec);
                    this.Conexion.AsignarParametroCadena("@farecodpro",this._farecodpro);

                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();

                    return true;
                }
            }
            public List<areceta> Lista(string where)
            { 
                List<areceta> ListaResultado = new List<areceta>();
                this.Conexion.Conectar(); 
			    string sql = "select " + 
                                     "careestrec," +
                                     "carecaning," +
                                     "carefeccre," +
                                     "carefecmod," +
                                     "parecodrec," +
                                     "farecodpro " + 
                             "from areceta " ;
 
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
                        areceta Auxiliar = new areceta();
                        Auxiliar.careestrec = ResultadoConsulta.GetBoolean(0);
                        Auxiliar.carecaning = ResultadoConsulta.GetDecimal(1);
                        Auxiliar.carefeccre = ResultadoConsulta.GetDateTime(2);
                        Auxiliar.carefecmod = ResultadoConsulta.GetDateTime(3);
                        Auxiliar.parecodrec = ResultadoConsulta.GetString(4);
                        Auxiliar.farecodpro = ResultadoConsulta.GetString(5);
                        ListaResultado.Add(Auxiliar);
                    }

                }
                this.Conexion.Desconectar();
                return ListaResultado;
            } 
        #endregion 

	}
}

