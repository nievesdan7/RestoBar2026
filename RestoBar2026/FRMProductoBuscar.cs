using CapaRN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoBar2026
{
    public partial class FRMProductoBuscar : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        public aproduc producto = new aproduc();
        public lproduc lproducto = new lproduc();
        private List<lproduc> lista_productos = new List<lproduc>();
        public bool seleccionadoOK = false;
        public String condicion = "";
        #endregion

        #region Constructor
        public FRMProductoBuscar()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos

        private void ActualizarGrid()
        {
            DTGLista.Rows.Clear();
            lista_productos.Clear();
            lista_productos = lproducto.Lista(condicion + "and capdconinv=false and (capdnompro like '%" + TXTFiltrar.Text + "%' or " +
                                           "capddespro like '%" + TXTFiltrar.Text + "%') limit " +
                                           IINFilas.Value.ToString());
            foreach (lproduc a in lista_productos)
            {
                DTGLista.Rows.Add();
                if (!a.capdestpro)
                {
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Salmon;
                }
                DTGLista[0, DTGLista.Rows.Count - 1].Value = a.papdcodpro;
                DTGLista[1, DTGLista.Rows.Count - 1].Value = a.capdestpro;
                DTGLista[2, DTGLista.Rows.Count - 1].Value = a.capdnompro;
                DTGLista[3, DTGLista.Rows.Count - 1].Value = a.cacpnomcat;
                DTGLista[4, DTGLista.Rows.Count - 1].Value = a.capddespro;
                DTGLista[5, DTGLista.Rows.Count - 1].Value = a.capdpreven;
            }
        }
        #endregion

        private void BTNAgregar_Click(object sender, EventArgs e)
        {
            FRMProductoRegistrar a = new FRMProductoRegistrar();
            a.ShowDialog();
            if (a.actualizar)
            {
                ActualizarGrid();
            }
        }
        private void BTNElegir_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                producto.papdcodpro = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                
                if (producto.ObtenerDatos())
                {
                    seleccionadoOK = true;
                    this.Close();
                }
            }
        }
        private void DTGLista_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                producto.papdcodpro = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                if (producto.ObtenerDatos())
                {
                    seleccionadoOK = true;
                    this.Close();
                }

            }
        }
        private void FRMProductoBuscar_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        private void BTNBuscar_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        private void TXTFiltrar_TextChanged(object sender, EventArgs e)
        {
            TXTFiltrar.SelectAll();
        }
    }
}
