using CapaRN;
using DevExpress.Emf;
using Npgsql.Replication.PgOutput.Messages;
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
    public partial class FRMIniciarSesion : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        public aemplea empleado= new aemplea();
        public aususis usuario = new aususis();
        public aperson persona = new aperson();
        public bool login_exitoso = false;
        public bool actualizar_password = false;
        public string Rol = "";
        #endregion

        #region Constructor

        public FRMIniciarSesion()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodos
        private bool VerificarIntegridad()
        {
            bool respuesta = true;

            if (TXT_Login.Text.Replace(" ", "") == "")
            {
                MessageBox.Show("Introduzca el Login", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXT_Login.Focus();
                respuesta = false;
            }
            else if (TXT_Password.Text.Replace(" ", "") == "")
            {
                MessageBox.Show("Introduzca el Password", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXT_Password.Focus();
                respuesta = false;
            }

            return respuesta;
        }
        #endregion

        #region Eventos

        private void BTNPassword_Click(object sender, EventArgs e)
        {
            if (TXT_Password.PasswordChar == '*')
            {
                TXT_Password.PasswordChar = '\0';
            }
            else
            {
                TXT_Password.PasswordChar = '*';
            }
        }
        private void BTN_Cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BTN_Ingresar_Click(object sender, EventArgs e)
        {
            if (!VerificarIntegridad()) return;

            usuario = new aususis();     // evita arrastrar datos de un intento anterior
            persona = new aperson();

            usuario.causnomlog = TXT_Login.Text;
            if (!usuario.ObtenerDatosLogin(false, TXT_Login.Text))
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            persona.papscodper = usuario.fauscodper;
            persona.ObtenerDatos();

            if (!usuario.causestusu || !persona.capsestper)
            {
                MessageBox.Show("El usuario está inhabilitado", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            bool correcto;
            if (usuario.causactpas)
                correcto = TXT_Password.Text == persona.capsnumdoc;
            else
                correcto = MetodosGenerales.Encriptar(TXT_Password.Text) == usuario.causpasswo;

            if (!correcto)
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DESPUÉS
            if (persona.capsnumdoc == "12121212")
            {
                Rol = "Gerente";
            }
            else
            {
                empleado.faelcodper = persona.papscodper;
                empleado.ObtenerDatosPorCodigoPersona();
                if(empleado.caeltipemp=="ADMIN")
                {
                    Rol = "Administrador";
                }
                else
                {
                    Rol = "";
                }
            }

            MessageBox.Show("Bienvenido "+ Rol + " " + persona.capsnomper + " " +
                            persona.capsapepat + " " + persona.capsapemat,
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            login_exitoso = !usuario.causactpas;
            actualizar_password = usuario.causactpas;
            FRMPrincipal.codigoUsuario = usuario.pauscodusu;
            this.Close();
        }
        #endregion
    }
}
