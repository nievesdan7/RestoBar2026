using CapaRN;
using DevExpress.XtraLayout.Customization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoBar2026
{
    public partial class FRMPrincipal : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        public aususis usuario = new aususis();
        public aperson persona = new aperson();
        public static string codigoUsuario = "";
        public string rol="";
        #endregion

        #region Constructor
        public FRMPrincipal()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos
        private void Estado_1()
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMInicio a = new FRMInicio();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
            BTNLogin.Enabled = true;
            BTNActualizarPassword.Enabled = false;
            BTNCerrarSesion.Enabled = false;
            //RTBAdministracion.Enabled = false;
            //RPInventario.Enabled = false;
           
            timer1.Enabled = false;
            STSPie.Enabled = false;
            STSPie.Items[0].Text = "Usuario: SIN USUARIO";
            STSPie.Items[1].Text = "Fecha y Hora: SIN FECHA";
        }

        private void Estado_Administrador()
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMMenuPrincipal a = new FRMMenuPrincipal();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            
            a.Show();
            BTNLogin.Enabled = false;
            BTNActualizarPassword.Enabled = true;
            BTNCerrarSesion.Enabled = true;            
            RTBPersonal.Enabled = false;            
            RPInventario.Enabled = true;
            timer1.Enabled = true;
            lblUsuario.Text = "Usuario: " +
                            persona.capsapepat + " " +
                            persona.capsapemat + " " +
                            persona.capsnomper;
            STSPie.Enabled = true;
        }

        private void Estado_Gerente()
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMMenuPrincipal a = new FRMMenuPrincipal();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;

            a.Show();
            BTNLogin.Enabled = false;
            BTNActualizarPassword.Enabled = true;
            BTNCerrarSesion.Enabled = true;
            RTBPersonal.Enabled = true;
            RPInventario.Enabled = true;
            timer1.Enabled = true;
            lblUsuario.Text = "Usuario: " +
                            persona.capsapepat + " " +
                            persona.capsapemat + " " +
                            persona.capsnomper;
            STSPie.Enabled = true;
        }


        #endregion

        #region Eventos

        private void FRMPrincipal_Load(object sender, EventArgs e)
        {
            Estado_1();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFechaHora.Text = "Fecha y Hora: " + DateTime.Now.ToString("F");
        }


        private void BTNLogin_Click(object sender, EventArgs e)
        {
            FRMIniciarSesion a = new FRMIniciarSesion();
            a.ShowDialog();
            if (a.actualizar_password)
            {
                FRMModificarPassword b = new FRMModificarPassword();
                b.usuario = a.usuario;
                b.persona = a.persona;
                b.Login = a.usuario.causnomlog;
                b.ShowDialog();
                BTNLogin_Click(sender, e);
            }
            if (a.login_exitoso)
            {
                this.persona = a.persona;
                this.usuario = a.usuario;
                if (a.Rol == "Administrador")
                    Estado_Administrador();
                else if (a.Rol == "Gerente")
                    Estado_Gerente();                
                else
                {
                    MessageBox.Show("Su tipo de empleado no tiene acceso al sistema.",
                                    "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }
        private void BTNActualizarPassword_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cambiar su contraseña?",
                                "Actualizar Contraseña",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Estado_1();

                usuario.ObtenerDatos();
                usuario.causactpas = true;
                if (usuario.Modificar())
                {
                    MessageBox.Show("Password borrado correctamente.",
                                    "Éxito",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al borrar la contraseña.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }

                BTNLogin_Click(sender, e);
            }
        }
        private void BTNCerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cerrar sesión?",
                               "Cerrar Sesión",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Estado_1();
            }
        }


        private void BTNInicio_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMInicio a = new FRMInicio();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }


        private void BTNPersonas_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMPersonaLista a = new FRMPersonaLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNEmpleados_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMEmpleadoLista a = new FRMEmpleadoLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNProveedores_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMProveedorLista a = new FRMProveedorLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNUsuarios_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMUsuarioLista a = new FRMUsuarioLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }


        private void BTNProductos_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMProductoLista a = new FRMProductoLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNIngredientes_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMIngredienteLista a = new FRMIngredienteLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNRecetas_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMRecetaLista a = new FRMRecetaLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
        private void BTNCategorias_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMCategoriaLista a = new FRMCategoriaLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }





        #endregion

        private void BTNPedidos_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMPedidosLista a = new FRMPedidosLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }

        private void BTNCompras_Click(object sender, EventArgs e)
        {
            foreach (Form s in this.MdiChildren)
            {
                s.Close();
            }
            FRMComprasLista a = new FRMComprasLista();
            a.MdiParent = this;
            a.Dock = DockStyle.Fill;
            a.Show();
        }
    }
}
