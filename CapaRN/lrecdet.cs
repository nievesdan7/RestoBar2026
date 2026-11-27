using CapaAD;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaRN
{
    
    public class lrecdet
    {
        #region Variables
        private decimal _cardcaning;
        private DateTime _cardfeccre;
        private DateTime _cardfecmod;
        private string _pardcoddet;
        private string _fardcodrec;
        private string _fardcoding;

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
        public decimal cardcaning
        {
            get { return this._cardcaning; }
            set { this._cardcaning = value; }
        }
        public DateTime cardfeccre
        {
            get { return this._cardfeccre; }
            set { this._cardfeccre = value; }
        }
        public DateTime cardfecmod
        {
            get { return this._cardfecmod; }
            set { this._cardfecmod = value; }
        }
        public string pardcoddet
        {
            get { return this._pardcoddet; }
            set { this._pardcoddet = value; }
        }
        public string fardcodrec
        {
            get { return this._fardcodrec; }
            set { this._fardcodrec = value; }
        }
        public string fardcoding
        {
            get { return this._fardcoding; }
            set { this._fardcoding = value; }
        }



        public bool caigesting
        {
            get { return this._caigesting; }
            set { this._caigesting = value; }
        }
        public decimal caigcaning
        {
            get { return this._caigcaning; }
            set { this._caigcaning = value; }
        }
        public DateTime caigfeccre
        {
            get { return this._caigfeccre; }
            set { this._caigfeccre = value; }
        }
        public DateTime caigfecmod
        {
            get { return this._caigfecmod; }
            set { this._caigfecmod = value; }
        }
        public string paigcoding
        {
            get { return this._paigcoding; }
            set { this._paigcoding = value; }
        }
        public string caignoming
        {
            get { return this._caignoming; }
            set { this._caignoming = value; }
        }
        #endregion



        #region Constructor
        public lrecdet()
        {
            this._cardcaning = 0;
            this._cardfeccre = DateTime.Now;
            this._cardfecmod = DateTime.Now;
            this._pardcoddet = "";
            this._fardcodrec = "";
            this._fardcoding = "";

            this._caigesting = true;
            this._caigcaning = 0;
            this._caigfeccre = DateTime.Now;
            this._caigfecmod = DateTime.Now;
            this._paigcoding = "";
            this._caignoming = "";
            this.Conexion = new CLConexionPGSQL();
        }
        #endregion

        #region Metodos
        public List<lrecdet> Lista(string where)
        {
            List<lrecdet> ListaResultado = new List<lrecdet>();
            this.Conexion.Conectar();
            string sql = "select " +
                            "cardcaning, cardfeccre, cardfecmod, pardcoddet, fardcodrec, fardcoding, " +
                            "caigesting, caigcaning, caigfeccre, caigfecmod, paigcoding, caignoming " +
                         "from arecdet, aingred " +
                         "where fardcoding = paigcoding";

            if (where.Replace(" ", "") != "")
            {
                sql += " and " + where;
            }

            this.Conexion.PrepararComando(sql);
            DbDataReader r = Conexion.EjecutarConsulta();

            if (r != null)
            {
                while (r.Read())
                {
                    lrecdet a = new lrecdet();
                    a.cardcaning = r.GetDecimal(0);
                    a.cardfeccre = r.GetDateTime(1);
                    a.cardfecmod = r.GetDateTime(2);
                    a.pardcoddet = r.GetString(3);
                    a.fardcodrec = r.GetString(4);
                    a.fardcoding = r.GetString(5);
                    a.caigesting = r.GetBoolean(6);
                    a.caigcaning = r.GetDecimal(7);
                    a.caigfeccre = r.GetDateTime(8);
                    a.caigfecmod = r.GetDateTime(9);
                    a.paigcoding = r.GetString(10);
                    a.caignoming = r.GetString(11);
                    ListaResultado.Add(a);
                }
            }
            this.Conexion.Desconectar();
            return ListaResultado;
        }
        #endregion
    }

}
