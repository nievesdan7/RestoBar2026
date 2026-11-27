using System;
using System.Collections.Generic;
using System.Text;
//Libreria para acceso a datos
using System.Data.Common; 
//Libreria para acceso a Capa de Acceso a Datos
using CapaAD;

namespace CapaRN
{
	public class arecdet {

		#region Campos
            private decimal _cardcaning;
            private DateTime _cardfeccre;
            private DateTime _cardfecmod;
            private string _pardcoddet;
            private string _fardcodrec;
            private string _fardcoding;
            //Instancia para conexion a PostgreSQL 8.2
            private CLConexionPGSQL Conexion;
		#endregion 

		#region Propiedades
		    public decimal cardcaning
            { 
                get{ return this._cardcaning;}
                set{ this._cardcaning = value;}
            } 
		    public DateTime cardfeccre
            { 
                get{ return this._cardfeccre;}
                set{ this._cardfeccre = value;}
            } 
		    public DateTime cardfecmod
            { 
                get{ return this._cardfecmod;}
                set{ this._cardfecmod = value;}
            } 
		    public string pardcoddet
            { 
                get{ return this._pardcoddet;}
                set{ this._pardcoddet = value;}
            } 
		    public string fardcodrec
            { 
                get{ return this._fardcodrec;}
                set{ this._fardcodrec = value;}
            } 
		    public string fardcoding
            { 
                get{ return this._fardcoding;}
                set{ this._fardcoding = value;}
            } 
        #endregion

        #region Constructor
            public arecdet()
            { 
		        this._cardcaning = 0;
		        this._cardfeccre = DateTime.Now;
		        this._cardfecmod = DateTime.Now;
		        this._pardcoddet = "";
		        this._fardcodrec = "";
		        this._fardcoding = "";
                this.Conexion = new CLConexionPGSQL();            } 
        #endregion

        #region Metodos
            public bool ObtenerDatos() 
            { 
                this.Conexion.Conectar();
			    string sql = "select " +
                                     "cardcaning," +
                                     "cardfeccre," +
                                     "cardfecmod," +
                                     "pardcoddet," +
                                     "fardcodrec," +
                                     "fardcoding " + 
                             "from arecdet " +
                             "where "+
                                    "pardcoddet = @pardcoddet";

                this.Conexion.PrepararComando(sql);

                this.Conexion.AsignarParametroCadena("@pardcoddet",this._pardcoddet);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._cardcaning=ResultadoConsulta.GetDecimal(0);
                    this._cardfeccre=ResultadoConsulta.GetDateTime(1);
                    this._cardfecmod=ResultadoConsulta.GetDateTime(2);
                    this._pardcoddet=ResultadoConsulta.GetString(3);
                    this._fardcodrec=ResultadoConsulta.GetString(4);
                    this._fardcoding=ResultadoConsulta.GetString(5);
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
                                     "cardcaning," +
                                     "cardfeccre," +
                                     "cardfecmod," +
                                     "pardcoddet," +
                                     "fardcodrec," +
                                     "fardcoding " + 
                             "from arecdet " +
                             "where " +
                                    "pardcoddet = @pardcoddet";
 
                this.Conexion.PrepararComando(sql); 

                this.Conexion.AsignarParametroCadena("@pardcoddet",this._pardcoddet);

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
			        string sql = "insert into arecdet (" +
                                                       "cardcaning," +
                                                       "cardfeccre," +
                                                       "cardfecmod," +
                                                       "pardcoddet," +
                                                       "fardcodrec," +
                                                       "fardcoding" +
                                                       ") " +
	                             "values (" + 
                                          "@cardcaning," +
                                          "@cardfeccre," +
                                          "@cardfecmod," +
                                          "@pardcoddet," +
                                          "@fardcodrec," +
                                          "@fardcoding" +
                                                       ")";

                    this.Conexion.PrepararComando(sql);

                    this.Conexion.AsignarParametroDecimal("@cardcaning",this._cardcaning);
                    this.Conexion.AsignarParametroFechaHora("@cardfeccre",this._cardfeccre);
                    this.Conexion.AsignarParametroFechaHora("@cardfecmod",this._cardfecmod);
                    this.Conexion.AsignarParametroCadena("@pardcoddet",this._pardcoddet);
                    this.Conexion.AsignarParametroCadena("@fardcodrec",this._fardcodrec);
                    this.Conexion.AsignarParametroCadena("@fardcoding",this._fardcoding);

                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();

                    return true;
                } 
            }


            public bool Grabar(List<lrecdet> Lista)
            {
                this.Conexion.Conectar();
                string sql = "insert into arecdet (" +
                                                   "cardcaning," +
                                                   "cardfeccre," +
                                                   "cardfecmod," +
                                                   "pardcoddet," +
                                                   "fardcodrec," +
                                                   "fardcoding" +
                                                   ") " +
                          "values ";

                foreach (lrecdet item in Lista)
                {
                    sql += "(" +
                            "@cardcaning," +
                            "@cardfeccre," +
                            "@cardfecmod," +
                            "@pardcoddet," +
                            "@fardcodrec," +
                            "@fardcoding" +
                            "),";
                this.Conexion.PrepararComando(sql);
                    this.Conexion.AsignarParametroDecimal("@cardcaning", item.cardcaning);
                    this.Conexion.AsignarParametroFechaHora("@cardfeccre", item.cardfeccre);
                    this.Conexion.AsignarParametroFechaHora("@cardfecmod", item.cardfecmod);
                    this.Conexion.AsignarParametroCadena("@pardcoddet", item.pardcoddet);
                    this.Conexion.AsignarParametroCadena("@fardcodrec", item.fardcodrec);
                    this.Conexion.AsignarParametroCadena("@fardcoding", item.fardcoding);
            
                    sql = this.Conexion.GetComandoSQL();
                }

                sql = sql.Substring(0, sql.Length - 1) + ";";
                this.Conexion.PrepararComando(sql);

                try
                {
                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();
                    return true;
                }
                catch (Exception ex)
                {
                    this.Conexion.Desconectar();
                    return false;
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
			            string sql = "update arecdet set " +
                                                         "cardcaning = @cardcaning, " +
                                                         "cardfeccre = @cardfeccre, " +
                                                         "cardfecmod = @cardfecmod, " +
                                                         "fardcodrec = @fardcodrec, " +
                                                         "fardcoding = @fardcoding" +
                                     " where " +
                                            "pardcoddet = @pardcoddet";
 
                    this.Conexion.PrepararComando(sql); 

                        this.Conexion.AsignarParametroDecimal("@cardcaning",this._cardcaning);
                        this.Conexion.AsignarParametroFechaHora("@cardfeccre",this._cardfeccre);
                        this.Conexion.AsignarParametroFechaHora("@cardfecmod",this._cardfecmod);
                        this.Conexion.AsignarParametroCadena("@pardcoddet",this._pardcoddet);
                        this.Conexion.AsignarParametroCadena("@fardcodrec",this._fardcodrec);
                        this.Conexion.AsignarParametroCadena("@fardcoding",this._fardcoding);

                        this.Conexion.EjecutarTransaccion();
                        this.Conexion.Desconectar();

                        return true;
                    }
                }
            public List<arecdet> Lista(string where)
            { 
                List<arecdet> ListaResultado = new List<arecdet>();
                this.Conexion.Conectar(); 
			    string sql = "select " + 
                                     "cardcaning," +
                                     "cardfeccre," +
                                     "cardfecmod," +
                                     "pardcoddet," +
                                     "fardcodrec," +
                                     "fardcoding " + 
                             "from arecdet " ;
 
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
                          arecdet Auxiliar = new arecdet();
                          Auxiliar.cardcaning = ResultadoConsulta.GetDecimal(0);
                          Auxiliar.cardfeccre = ResultadoConsulta.GetDateTime(1);
                          Auxiliar.cardfecmod = ResultadoConsulta.GetDateTime(2);
                          Auxiliar.pardcoddet = ResultadoConsulta.GetString(3);
                          Auxiliar.fardcodrec = ResultadoConsulta.GetString(4);
                          Auxiliar.fardcoding = ResultadoConsulta.GetString(5);
                          ListaResultado.Add(Auxiliar);
                    }

                }
                this.Conexion.Desconectar();
                return ListaResultado;
            }


            public bool EliminarPorReceta(string codReceta)
            {
                try
                {
                    this.Conexion.Conectar();
                    string sql = "delete from arecdet where fardcodrec = @fardcodrec";
                    this.Conexion.PrepararComando(sql);
                    this.Conexion.AsignarParametroCadena("@fardcodrec", codReceta);
                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();
                    return true;
                }
                catch
                {
                    this.Conexion.Desconectar();
                    return false;
                }
            }
        #endregion

    }
}

