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
    public partial class FRMIngredienteBuscar : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        public aingred ingrediente = new aingred();        
        private List<aingred> lista_ingredientes = new List<aingred>();
        public bool seleccionadoOK = false;        
        #endregion

        #region Constructor
        public FRMIngredienteBuscar()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos
        private void ActualizarGrid()
        {
            DTGLista.Rows.Clear();
            lista_ingredientes.Clear();

            lista_ingredientes = ingrediente.Lista("( caigesting = true AND caignoming like '%" + TXTFiltrar.Text + "%') limit " +
                                           IINFilas.Value.ToString()
                                           );
            foreach (aingred a in lista_ingredientes)
            {
                DTGLista.Rows.Add();

                if (!a.caigesting)
                {
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Salmon;
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                }

                DTGLista[0, DTGLista.Rows.Count - 1].Value = a.paigcoding;
                DTGLista[1, DTGLista.Rows.Count - 1].Value = a.caigesting;
                DTGLista[2, DTGLista.Rows.Count - 1].Value = a.caignoming;
                DTGLista[3, DTGLista.Rows.Count - 1].Value = a.caigcaning;

            }
        }
        #endregion

        #region Eventos
        private void FRMIngredienteBuscar_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        private void BTNAgregar_Click(object sender, EventArgs e)
        {
            FRMIngredienteRegistrar a = new FRMIngredienteRegistrar();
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
                ingrediente.paigcoding = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                if (ingrediente.ObtenerDatos())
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
                ingrediente.paigcoding = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                if (ingrediente.ObtenerDatos())
                {
                    seleccionadoOK = true;
                    this.Close();
                }

            }
        }
        private void TXTFiltrar_TextChanged(object sender, EventArgs e)
        {
            TXTFiltrar.SelectAll();
        }
        private void BTNBuscar_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        #endregion


    }
}
