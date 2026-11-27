using System;
using System.Collections.Generic;
using System.Text;
//Libreria para acceso a datos
using System.Data.Common; 
//Libreria para acceso a Capa de Acceso a Datos
using CapaAD;

namespace CapaRN
{
	public class aususis {

		#region Campos
            private bool _causestusu;
            private bool _causactpas;
            private string _pauscodusu;
            private string _fauscodper;
            private string _causnomlog;
            private string _causpasswo;
            //Instancia para conexion a PostgreSQL 8.2
            private CLConexionPGSQL Conexion;
		#endregion 

		#region Propiedades
		    public bool causestusu
            { 
                get{ return this._causestusu;}
                set{ this._causestusu = value;}
            } 
		    public bool causactpas
            { 
                get{ return this._causactpas;}
                set{ this._causactpas = value;}
            } 
		    public string pauscodusu
            { 
                get{ return this._pauscodusu;}
                set{ this._pauscodusu = value;}
            } 
		    public string fauscodper
            { 
                get{ return this._fauscodper;}
                set{ this._fauscodper = value;}
            } 
		    public string causnomlog
            { 
                get{ return this._causnomlog;}
                set{ this._causnomlog = value;}
            } 
		    public string causpasswo
            { 
                get{ return this._causpasswo;}
                set{ this._causpasswo = value;}
            } 
        #endregion

        #region Constructor
            public aususis()
            { 
		        this._causestusu = true;
		        this._causactpas = true;
		        this._pauscodusu = "";
		        this._fauscodper = "";
		        this._causnomlog = "";
		        this._causpasswo = "";
                this.Conexion = new CLConexionPGSQL();            
            } 
        #endregion

        #region Metodos
            public bool ObtenerDatos() 
            { 
                this.Conexion.Conectar();
			    string sql = "select " +
                                     "causestusu," +
                                     "causactpas," +
                                     "pauscodusu," +
                                     "fauscodper," +
                                     "causnomlog," +
                                     "causpasswo " + 
                             "from aususis " +
                             "where "+
                                    "pauscodusu = @pauscodusu";

                this.Conexion.PrepararComando(sql);

                this.Conexion.AsignarParametroCadena("@pauscodusu",this._pauscodusu);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._causestusu=ResultadoConsulta.GetBoolean(0);
                    this._causactpas=ResultadoConsulta.GetBoolean(1);
                    this._pauscodusu=ResultadoConsulta.GetString(2);
                    this._fauscodper=ResultadoConsulta.GetString(3);
                    this._causnomlog=ResultadoConsulta.GetString(4);
                    this._causpasswo=ResultadoConsulta.GetString(5);
                    this.Conexion.Desconectar();

                    return true;
                }
                else
                {
                    this.Conexion.Desconectar();
                    return false;
                }
            }
            public bool ObtenerDatosLogin(bool modificar, string login)
            {
                this.Conexion.Conectar();
                string sql = "select " +
                                      "causestusu," +
                                         "causactpas," +
                                         "pauscodusu," +
                                         "fauscodper," +
                                         "causnomlog," +
                                         "causpasswo " +
                             "from aususis " +
                             "where " +
                                    "causnomlog = @causnomlog";

                if (modificar)
                {
                    sql += " and causnomlog!='" + login + "'";
                }

                this.Conexion.PrepararComando(sql);
                this.Conexion.AsignarParametroCadena("@causnomlog", this._causnomlog);

                DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                if (ResultadoConsulta.Read())
                {
                    this._causestusu = ResultadoConsulta.GetBoolean(0);
                    this._causactpas = ResultadoConsulta.GetBoolean(1);
                    this._pauscodusu = ResultadoConsulta.GetString(2);
                    this._fauscodper = ResultadoConsulta.GetString(3);
                    this._causnomlog = ResultadoConsulta.GetString(4);
                    this._causpasswo = ResultadoConsulta.GetString(5);
                    this.Conexion.Desconectar();

                    return true;
                }
                else
                {
                    this.Conexion.Desconectar();
                    return false;
                }
            }
            public bool ObtenerDatosDoc(bool modificar, string doc)
                {
                    this.Conexion.Conectar();
                    string sql = "select " +
                                         "causestusu," +
                                         "causactpas," +
                                         "pauscodusu," +
                                         "fauscodper," +
                                         "causnomlog," +
                                         "causpasswo " +
                                 "from aususis " +
                                 "where " +
                                        "pauscodusu = @pauscodusu";

                    if (modificar)
                    {
                        sql += " and pauscodusu!='" + doc + "'";
                    }

                    this.Conexion.PrepararComando(sql);

                    this.Conexion.AsignarParametroCadena("@pauscodusu", this._pauscodusu);

                    DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

                    if (ResultadoConsulta.Read())
                    {
                        this._causestusu = ResultadoConsulta.GetBoolean(0);
                        this._causactpas = ResultadoConsulta.GetBoolean(1);
                        this._pauscodusu = ResultadoConsulta.GetString(2);
                        this._fauscodper = ResultadoConsulta.GetString(3);
                        this._causnomlog = ResultadoConsulta.GetString(4);
                        this._causpasswo = ResultadoConsulta.GetString(5);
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
                                         "causestusu," +
                                         "causactpas," +
                                         "pauscodusu," +
                                         "fauscodper," +
                                         "causnomlog," +
                                         "causpasswo " + 
                                 "from aususis " +
                                 "where " +
                                        "pauscodusu = @pauscodusu";
 
                    this.Conexion.PrepararComando(sql); 

                    this.Conexion.AsignarParametroCadena("@pauscodusu",this._pauscodusu);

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
			        string sql = "insert into aususis (" +
                                                       "causestusu," +
                                                       "causactpas," +
                                                       "pauscodusu," +
                                                       "fauscodper," +
                                                       "causnomlog," +
                                                       "causpasswo" +
                                                       ") " +
	                             "values (" + 
                                          "@causestusu," +
                                          "@causactpas," +
                                          "@pauscodusu," +
                                          "@fauscodper," +
                                          "@causnomlog," +
                                          "@causpasswo" +
                                                       ")";

                    this.Conexion.PrepararComando(sql);

                    this.Conexion.AsignarParametroLogico("@causestusu",this._causestusu);
                    this.Conexion.AsignarParametroLogico("@causactpas",this._causactpas);
                    this.Conexion.AsignarParametroCadena("@pauscodusu",this._pauscodusu);
                    this.Conexion.AsignarParametroCadena("@fauscodper",this._fauscodper);
                    this.Conexion.AsignarParametroCadena("@causnomlog",this._causnomlog);
                    this.Conexion.AsignarParametroCadena("@causpasswo",this._causpasswo);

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
			        string sql = "update aususis set " +
                                                     "causestusu = @causestusu, " +
                                                     "causactpas = @causactpas, " +
                                                     "fauscodper = @fauscodper, " +
                                                     "causnomlog = @causnomlog, " +
                                                     "causpasswo = @causpasswo" +
                                 " where " +
                                        "pauscodusu = @pauscodusu";
 
                this.Conexion.PrepararComando(sql); 

                    this.Conexion.AsignarParametroLogico("@causestusu",this._causestusu);
                    this.Conexion.AsignarParametroLogico("@causactpas",this._causactpas);
                    this.Conexion.AsignarParametroCadena("@pauscodusu",this._pauscodusu);
                    this.Conexion.AsignarParametroCadena("@fauscodper",this._fauscodper);
                    this.Conexion.AsignarParametroCadena("@causnomlog",this._causnomlog);
                    this.Conexion.AsignarParametroCadena("@causpasswo",this._causpasswo);

                    this.Conexion.EjecutarTransaccion();
                    this.Conexion.Desconectar();

                    return true;
                }
            }
            public List<aususis> Lista(string where)
            { 
                List<aususis> ListaResultado = new List<aususis>();
                this.Conexion.Conectar(); 
			    string sql = "select " + 
                                     "causestusu," +
                                     "causactpas," +
                                     "pauscodusu," +
                                     "fauscodper," +
                                     "causnomlog," +
                                     "causpasswo " + 
                             "from aususis " ;
 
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
                          aususis Auxiliar = new aususis();
                          Auxiliar.causestusu = ResultadoConsulta.GetBoolean(0);
                          Auxiliar.causactpas = ResultadoConsulta.GetBoolean(1);
                          Auxiliar.pauscodusu = ResultadoConsulta.GetString(2);
                          Auxiliar.fauscodper = ResultadoConsulta.GetString(3);
                          Auxiliar.causnomlog = ResultadoConsulta.GetString(4);
                          Auxiliar.causpasswo = ResultadoConsulta.GetString(5);
                          ListaResultado.Add(Auxiliar);
                    }

                }
                this.Conexion.Desconectar();
                return ListaResultado;
            } 
        #endregion 

	}
}

