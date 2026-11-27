using CapaAD;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaRN
{
    public class lususis
    {
        #region Campos
            private bool _causestusu;
            private bool _causactpas;
            private string _pauscodusu;
            private string _fauscodper;
            private string _causnomlog;
            private string _causpasswo;

            private bool _capsestper;
            private DateTime _capsfeccre;
            private DateTime _capsfecmod;
            private string _capsnumdoc;
            private string _capsnomper;
            private string _papscodper;
            private string _capsapemat;
            private string _capsdirper;
            private string _capstelper;
            private string _capscorele;
            private string _capsapepat;
            private string _capstipper;
            private string _capstipdoc;
            //Instancia para conexion a PostgreSQL 8.2
            private CLConexionPGSQL Conexion;
        #endregion

        #region Propiedades
        public bool causestusu
        {
            get { return this._causestusu; }
            set { this._causestusu = value; }
        }
        public bool causactpas
        {
            get { return this._causactpas; }
            set { this._causactpas = value; }
        }
        public string pauscodusu
        {
            get { return this._pauscodusu; }
            set { this._pauscodusu = value; }
        }
        public string fauscodper
        {
            get { return this._fauscodper; }
            set { this._fauscodper = value; }
        }
        public string causnomlog
        {
            get { return this._causnomlog; }
            set { this._causnomlog = value; }
        }
        public string causpasswo
        {
            get { return this._causpasswo; }
            set { this._causpasswo = value; }
        }



        public bool capsestper
        {
            get { return this._capsestper; }
            set { this._capsestper = value; }
        }
        public DateTime capsfeccre
        {
            get { return this._capsfeccre; }
            set { this._capsfeccre = value; }
        }
        public DateTime capsfecmod
        {
            get { return this._capsfecmod; }
            set { this._capsfecmod = value; }
        }
        public string capsnumdoc
        {
            get { return this._capsnumdoc; }
            set { this._capsnumdoc = value; }
        }
        public string capsnomper
        {
            get { return this._capsnomper; }
            set { this._capsnomper = value; }
        }
        public string papscodper
        {
            get { return this._papscodper; }
            set { this._papscodper = value; }
        }
        public string capsapemat
        {
            get { return this._capsapemat; }
            set { this._capsapemat = value; }
        }
        public string capsdirper
        {
            get { return this._capsdirper; }
            set { this._capsdirper = value; }
        }
        public string capstelper
        {
            get { return this._capstelper; }
            set { this._capstelper = value; }
        }
        public string capscorele
        {
            get { return this._capscorele; }
            set { this._capscorele = value; }
        }
        public string capsapepat
        {
            get { return this._capsapepat; }
            set { this._capsapepat = value; }
        }
        public string capstipper
        {
            get { return this._capstipper; }
            set { this._capstipper = value; }
        }
        public string capstipdoc
        {
            get { return this._capstipdoc; }
            set { this._capstipdoc = value; }
        }
        #endregion

        #region Constructor
        public lususis()
        {
            this._causestusu = true;
            this._causactpas = true;
            this._pauscodusu = "";
            this._fauscodper = "";
            this._causnomlog = "";
            this._causpasswo = "";

            this._capsestper = true;
            this._capsfeccre = DateTime.Now;
            this._capsfecmod = DateTime.Now;
            this._capsnumdoc = "";
            this._capsnomper = "";
            this._papscodper = "";
            this._capsapemat = "";
            this._capsdirper = "";
            this._capstelper = "";
            this._capscorele = "";
            this._capsapepat = "";
            this._capstipper = "";
            this._capstipdoc = "";
            this.Conexion = new CLConexionPGSQL();
        }
        #endregion

        #region Metodos
        public List<lususis> Lista(string where)
        {
            List<lususis> ListaResultado = new List<lususis>();
            this.Conexion.Conectar();
            string sql = "select " +
                                 "causestusu," +
                                     "causactpas," +
                                     "pauscodusu," +
                                     "fauscodper," +
                                     "causnomlog," +
                                     "causpasswo, " +

                                     "capsestper," +
                                     "capsfeccre," +
                                     "capsfecmod," +
                                     "capsnumdoc," +
                                     "capsnomper," +
                                     "papscodper," +
                                     "capsapemat," +
                                     "capsdirper," +
                                     "capstelper," +
                                     "capscorele," +
                                     "capsapepat," +
                                     "capstipper," +
                                     "capstipdoc " +
                                 
                         "from aususis,aperson " +
                         "where papscodper=fauscodper";

            if (where.Replace(" ", "") != "")
            {
                sql += " and " + where;
            }


            this.Conexion.PrepararComando(sql);
            DbDataReader ResultadoConsulta = Conexion.EjecutarConsulta();

            if (ResultadoConsulta != null)
            {
                while (ResultadoConsulta.Read())
                {
                    lususis Auxiliar = new lususis();
                    Auxiliar.causestusu = ResultadoConsulta.GetBoolean(0);
                    Auxiliar.causactpas = ResultadoConsulta.GetBoolean(1);
                    Auxiliar.pauscodusu = ResultadoConsulta.GetString(2);
                    Auxiliar.fauscodper = ResultadoConsulta.GetString(3);
                    Auxiliar.causnomlog = ResultadoConsulta.GetString(4);
                    Auxiliar.causpasswo = ResultadoConsulta.GetString(5);
                    Auxiliar.capsestper = ResultadoConsulta.GetBoolean(6);
                    Auxiliar.capsfeccre = ResultadoConsulta.GetDateTime(7);
                    Auxiliar.capsfecmod = ResultadoConsulta.GetDateTime(8);
                    Auxiliar.capsnumdoc = ResultadoConsulta.GetString(9);
                    Auxiliar.capsnomper = ResultadoConsulta.GetString(10);
                    Auxiliar.papscodper = ResultadoConsulta.GetString(11);
                    Auxiliar.capsapemat = ResultadoConsulta.GetString(12);
                    Auxiliar.capsdirper = ResultadoConsulta.GetString(13);
                    Auxiliar.capstelper = ResultadoConsulta.GetString(14);
                    Auxiliar.capscorele = ResultadoConsulta.GetString(15);
                    Auxiliar.capsapepat = ResultadoConsulta.GetString(16);
                    Auxiliar.capstipper = ResultadoConsulta.GetString(17);
                    Auxiliar.capstipdoc = ResultadoConsulta.GetString(18);
                    ListaResultado.Add(Auxiliar);
                }

            }
            this.Conexion.Desconectar();
            return ListaResultado;
        }
        #endregion
    }
}
