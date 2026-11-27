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
    public partial class FRMIngredienteLista : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        private aingred ingrediente = new aingred();
        private List<aingred> lista_ingredientes = new List<aingred>();
        private string nombreMin = "Ingrediente";
        private string nombreMay = "INGREDIENTE";
        #endregion

        #region Constructor
        public FRMIngredienteLista()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos
        private void ActualizarGrid()
        {
            DTGLista.Rows.Clear();
            lista_ingredientes.Clear();

            lista_ingredientes = ingrediente.Lista("(caignoming like '%" + TXTFiltrar.Text + "%') limit " +
                                           IIN_Filas.Value.ToString()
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
                DTGLista[4, DTGLista.Rows.Count - 1].Value = a.caigfeccre;
                DTGLista[5, DTGLista.Rows.Count - 1].Value = a.caigfecmod;

            }

        }
        #endregion

        #region Eventos

        #endregion

        private void FRMIngredienteLista_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        private void BTN_Registrar_Click(object sender, EventArgs e)
        {
            FRMIngredienteRegistrar a = new FRMIngredienteRegistrar();
            a.modificar = false;
            a.ShowDialog();
            if (a.actualizar)
            {
                ActualizarGrid();
            }
        }
        private void BTN_Modificar_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                FRMIngredienteRegistrar a = new FRMIngredienteRegistrar();
                a.modificar = true;
                a.codTabMod = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                a.ShowDialog();
                if (a.actualizar)
                {
                    ActualizarGrid();
                }
            }
            else
            {
                MessageBox.Show("No hay elementos en la tabla", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                FRMIngredienteRegistrar F1 = new FRMIngredienteRegistrar();
                F1.modificar = true;
                F1.codTabMod = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                F1.ShowDialog();
                if (F1.actualizar)
                {
                    ActualizarGrid();
                }
            }
        }
        private void inhabilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ingrediente.paigcoding = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ingrediente.ObtenerDatos())
                {
                    ingrediente.caigesting = false;
                    if (ingrediente.Modificar())
                    {
                        MessageBox.Show(nombreMin+" inhabilitado");
                        ActualizarGrid();
                    }
                }
            }
        }
        private void habilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ingrediente.paigcoding = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ingrediente.ObtenerDatos())
                {
                    ingrediente.caigesting = true;
                    if (ingrediente.Modificar())
                    {
                        MessageBox.Show(nombreMin+" habilitado");
                        ActualizarGrid();
                    }
                }
            }
        }
        private void CMSMenu_Opening(object sender, CancelEventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ingrediente.paigcoding = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ingrediente.ObtenerDatos())
                {
                    if (ingrediente.caigesting)
                    {
                        CMSMenu.Items[1].Visible = true;
                        CMSMenu.Items[2].Visible = false;
                    }
                    else
                    {
                        CMSMenu.Items[1].Visible = false;
                        CMSMenu.Items[2].Visible = true;
                    }
                }
            }
            else
            {
                e.Cancel = true;
            }
        }
        private void DTGLista_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (DTGLista.SelectedRows.Count > 0)
                {
                    FRMIngredienteRegistrar F1 = new FRMIngredienteRegistrar();
                    F1.modificar = true;
                    F1.codTabMod = DTGLista[0, e.RowIndex].Value.ToString();
                    F1.ShowDialog();
                    if (F1.actualizar)
                    {
                        ActualizarGrid();
                    }
                }
            }
        }
    }
}
