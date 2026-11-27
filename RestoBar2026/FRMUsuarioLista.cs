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
    public partial class FRMUsuarioLista : DevComponents.DotNetBar.Office2007Form
    {
        #region Variable
        private lususis lusuario = new lususis();
        private aususis ausuario = new aususis();
        private List<lususis> lista_usuarios = new List<lususis>();
        #endregion

        #region Constructor

        public FRMUsuarioLista()
        {
            InitializeComponent();
        }

        #endregion

        #region Metodos

        private void ActualizarGrid()
        {
            DTGLista.Rows.Clear();
            lista_usuarios.Clear();
            lista_usuarios = lusuario.Lista("(capsnumdoc like '%" + TXTFiltrar.Text + "%' or " +
                                            "capsapepat like '%" + TXTFiltrar.Text + "%' or " +
                                            "capsapemat like '%" + TXTFiltrar.Text + "%' or " +
                                            "capsnomper like '%" + TXTFiltrar.Text + "%') limit " +
                                           IIN_Filas.Value.ToString()
                                           );
            foreach (lususis a in lista_usuarios)
            {
                DTGLista.Rows.Add();
                              

                if (!a.causestusu)
                {
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Salmon;
                    DTGLista.Rows[DTGLista.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                DTGLista[0, DTGLista.Rows.Count - 1].Value = a.pauscodusu;
                DTGLista[1, DTGLista.Rows.Count - 1].Value = a.causestusu;
                DTGLista[2, DTGLista.Rows.Count - 1].Value = a.capsnumdoc;
                DTGLista[3, DTGLista.Rows.Count - 1].Value = a.capsapepat + " " +
                                                               a.capsapemat + " " +
                                                               a.capsnomper;
                DTGLista[4, DTGLista.Rows.Count - 1].Value = a.causnomlog;


            }

        }
        #endregion

        #region Eventos

        private void FRMUsuarioLista_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
        private void BTN_Registrar_Click(object sender, EventArgs e)
        {
            FRMUsuarioRegistrar F1 = new FRMUsuarioRegistrar();
            F1.modificar = false;
            F1.ShowDialog();
            if (F1.actualizar)
            {
                ActualizarGrid();
            }
        }
        private void BTN_Modificar_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                FRMUsuarioRegistrar F1 = new FRMUsuarioRegistrar();
                F1.modificar = true;
                F1.codUsuMod = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                F1.ShowDialog();
                if (F1.actualizar)
                {
                    ActualizarGrid();
                }
            }
        }
        private void CMSMenu_Opening(object sender, CancelEventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ausuario.pauscodusu = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ausuario.ObtenerDatos())
                {
                    if (ausuario.causestusu)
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
                    FRMUsuarioRegistrar F1 = new FRMUsuarioRegistrar();
                    F1.modificar = true;
                    F1.codUsuMod = DTGLista[0, e.RowIndex].Value.ToString();
                    F1.ShowDialog();
                    if (F1.actualizar)
                    {
                        ActualizarGrid();
                    }
                }
            }
        }
        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                FRMUsuarioRegistrar F1 = new FRMUsuarioRegistrar();
                F1.modificar = true;
                F1.codUsuMod = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                F1.ShowDialog();
                if (F1.actualizar)
                {
                    ActualizarGrid();
                }
            }
        }
        private void habilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ausuario.pauscodusu = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ausuario.ObtenerDatos())
                {
                    ausuario.causestusu = true;
                    if (ausuario.Modificar())
                    {
                        MessageBox.Show("Persona habilitada");
                        ActualizarGrid();
                    }
                }
            }
        }
        private void inhabilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                ausuario.pauscodusu = DTGLista.SelectedRows[0].Cells[0].Value.ToString();
                if (ausuario.ObtenerDatos())
                {
                    ausuario.causestusu = false;
                    if (ausuario.Modificar())
                    {
                        MessageBox.Show("Persona inhabilitada");
                        ActualizarGrid();
                    }
                }
            }
        }
        private void BTN_Buscar_Click(object sender, EventArgs e)//filtrar click
        {
            ActualizarGrid();
        }
        private void BTN_Password_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Desea cambiar la contraseña del usuario" +
                                   DTGLista[3, DTGLista.SelectedRows[0].Index].Value.ToString() + "?",
                                   "Confirmación",
                                   MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question,
                                   MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    ausuario.pauscodusu = DTGLista[0, DTGLista.SelectedRows[0].Index].Value.ToString();
                    ausuario.ObtenerDatos();
                    ausuario.causactpas = true;
                    if (ausuario.Modificar())
                    {
                        MessageBox.Show("Password reseteado correctamente.",
                                        "Éxito",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error al resetear la contraseña.",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }

            }
        }

        



        #endregion
        /*
                private void BTN_Reporte_Click(object sender, EventArgs e)
                {
                    xreport reporte = new xreport();
                    reporte.titulo = "Reporte de Usuarios";
                    reporte.descripcion = "Listado de Usuarios registrados en el sistema surmarket";
                    reporte.hoja = false;
                    reporte.orientacion = true;
                    reporte.letra = 12;
                    int col = 5;
                    float[] anchoColumnas = { 30, 20, 20, 60, 20 };
                    List<string> titulosColumnas = new List<string>() { "Código", "Estado", "Documento", "Nombre Completo", "Login" };
                    reporte.generarReporte(col, anchoColumnas, titulosColumnas, lista_usuarios);
                }*/
    }
}
