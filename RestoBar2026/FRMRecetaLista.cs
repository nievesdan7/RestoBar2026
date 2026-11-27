using CapaRN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoBar2026
{
    public partial class FRMRecetaLista : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        private lreceta lreceta = new lreceta();
        private areceta receta = new areceta();
        private List<lreceta> lista_recetas= new List<lreceta>();
        private string nombreMin = "Receta";
        private string nombreMay = "RECETA";
        #endregion

        #region Constructor
        public FRMRecetaLista()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos
        private void ActualizarGrid()
        {
            DTGLista.Rows.Clear();
            lista_recetas.Clear();

            lista_recetas = lreceta.Lista("(capdnompro like '%" + TXTFiltrar.Text + "%') limit " +
                                           IIN_Filas.Value.ToString()
                                           );
            foreach (lreceta a in lista_recetas)
            {
                DTGLista.Rows.Add();

                if (!a.careestrec)
                {
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Salmon;
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                }

                DTGLista[0, DTGLista.Rows.Count - 1].Value = a.parecodrec;
                DTGLista[1, DTGLista.Rows.Count - 1].Value = a.careestrec;
                DTGLista[2, DTGLista.Rows.Count - 1].Value = a.capdnompro;
                DTGLista[3, DTGLista.Rows.Count - 1].Value = a.carecaning;
                DTGLista[4, DTGLista.Rows.Count - 1].Value = a.carefeccre;
                DTGLista[5, DTGLista.Rows.Count - 1].Value = a.carefecmod;
                
                

            }

        }
        #endregion

        #region Eventos

        #endregion

        private void FRMRecetaLista_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void BTN_Registrar_Click(object sender, EventArgs e)
        {
            FRMRecetaRegistrar a = new FRMRecetaRegistrar();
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
                FRMRecetaRegistrar F1 = new FRMRecetaRegistrar();
                F1.modificar = true;
                F1.codTabMod = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                F1.ShowDialog();
                if (F1.actualizar)
                {
                    ActualizarGrid();
                }
            }
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                FRMRecetaRegistrar F1 = new FRMRecetaRegistrar();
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
                receta.parecodrec = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (receta.ObtenerDatos())
                {
                    receta.careestrec = false;
                    if (receta.Modificar())
                    {
                        MessageBox.Show(nombreMin + " inhabilitada");
                        ActualizarGrid();
                    }
                }
            }
        }

        private void habilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                receta.parecodrec = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (receta.ObtenerDatos())
                {
                    receta.careestrec = true;
                    if (receta.Modificar())
                    {
                        MessageBox.Show(nombreMin + " habilitada");
                        ActualizarGrid();
                    }
                }
            }
        }

        private void CMSMenu_Opening(object sender, CancelEventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                receta.parecodrec = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (receta.ObtenerDatos())
                {
                    if (receta.careestrec)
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
                    FRMRecetaRegistrar F1 = new FRMRecetaRegistrar();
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
