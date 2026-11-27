using CapaRN;
using RestoBar2026.Properties;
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
    public partial class FRMIngredienteRegistrar : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        private xnumcor correlativo = new xnumcor();
        private aingred tabla = new aingred();
        public String codTabMod = "";
        public bool modificar = false;
        public bool actualizar = false;
        private String nombreMin = "Ingrediente";
        private String nombreMay = "INGREDIENTE";
        #endregion

        #region Constructor
        public FRMIngredienteRegistrar()
        {
            InitializeComponent();
        }
        #endregion

        #region Métodos
        private bool VerificarIntegridad()
        {
            bool respuesta = true;

            if (TXTNombreIngrediente.Text.Replace(" ", "") == "")
            {
                MessageBox.Show("Introduzca el nombre de " + nombreMay, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXTNombreIngrediente.Focus();
                respuesta = false;
            }

            aingred tabla2 = new aingred();
            tabla2.caignoming = TXTNombreIngrediente.Text;

            if (tabla2.ObtenerDatosNombre(modificar, tabla.caignoming))
            {
                MessageBox.Show("Ya existe un " + nombreMay + " con ese nombre", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXTNombreIngrediente.Focus();
                respuesta = false;
            }
            

            return respuesta;
        }
        private void LimpiarCasillas()
        {
            SWBEstado.Value = true;
            TXTNombreIngrediente.Text = "";
        }
        private void JalarDatos()
        {
            tabla.paigcoding = this.codTabMod;
            tabla.ObtenerDatos();

            SWBEstado.Value = tabla.caigesting;
            TXTNombreIngrediente.Text = tabla.caignoming;
            DINCantidadIngrediente.Value = (double)tabla.caigcaning;

        }
        #endregion

        #region Eventos

        #endregion

        private void BTNGrabar_Click(object sender, EventArgs e)
        {
            if (VerificarIntegridad())
            {

                tabla = new aingred();

                if (!this.modificar)
                {
                    correlativo.pxnctipcor = "aingred";

                    if (correlativo.ObtenerSiguiente())
                    {
                        tabla.paigcoding = correlativo.pxnctipcor + "-" + correlativo.cxncnumcor.ToString("D5");
                        tabla.caigfeccre = DateTime.Now;
                        tabla.caigcaning = 0;
                    }
                }
                else
                {
                    tabla.paigcoding = this.codTabMod;
                }
                tabla.caigesting = SWBEstado.Value;
                tabla.caignoming = TXTNombreIngrediente.Text.Trim();
                tabla.caigfecmod = DateTime.Now;
                tabla.caigcaning = (decimal)DINCantidadIngrediente.Value;


                if (!this.modificar)
                {
                    if (tabla.Grabar())
                    {
                        MessageBox.Show("Éxito en el guardado de " + nombreMay,
                                        "Mensaje",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        LimpiarCasillas();
                        this.actualizar = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error en el guardado de " + nombreMay,
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    if (tabla.Modificar())
                    {
                        MessageBox.Show("Éxito en la modificacìón de " + nombreMay,
                                        "Mensaje",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        LimpiarCasillas();
                        this.actualizar = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error en el modificación de " + nombreMay,
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Warning);
                    }
                }

            }
        }

        private void BTNLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCasillas();
        }

        private void BTNSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FRMIngredienteRegistrar_Load(object sender, EventArgs e)
        {
            if (this.modificar)
            {
                JalarDatos();
                BTNGrabar.Text = "&Modificar";
                this.Text = "Modificar " + nombreMin;
                GPPanelIngrediente.Text = "Modificar " + nombreMin;
                TXTNombreIngrediente.Focus();
            }
            else
            {
                LimpiarCasillas();
                BTNGrabar.Text = "&Agregar";
                BTNGrabar.Image = Resources.icAgregar;
                this.Text = "Registrar " + nombreMin;
                GPPanelIngrediente.Text = "Registrar " + nombreMin;
                TXTNombreIngrediente.Focus();
            }
        }

        private void SWBEstado_ValueChanged(object sender, EventArgs e)
        {
            if(SWBEstado.Value)
            {
                LBLEstado.Text = "Habilitado";
            }
            else
            {
                LBLEstado.Text = "Inhabilitado";
            }
        }
    }
}
