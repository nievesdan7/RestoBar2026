using AForge.Video.DirectShow;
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
    public partial class FRMRecetaRegistrar : DevComponents.DotNetBar.Office2007Form
    {
        #region Variables
        private areceta receta = new areceta();
        private aproduc producto = new aproduc();
        private aingred ingrediente = new aingred();

        private arecdet detalle = new arecdet();
        private xnumcor correlativo = new xnumcor();
        public bool modificar = false;
        public String codTabMod = "";

        public bool productoOK = false;
        public bool ingredienteOK = false;

        private FilterInfoCollection CaptureDevice;
        private VideoCaptureDevice FinalFrame;
        public bool actualizar = false;
        private bool TieneFoto = false;
        

        private String nombreMin = "Receta";
        private String nombreMay = "RECETA";

        private List<lrecdet> listaItems = new List<lrecdet>();


        private lrecdet ingredModificar = new lrecdet();
        private bool modificarIngred = false;


        private double pesoTotal = 0;
        #endregion

        #region Constructor
        public FRMRecetaRegistrar()
        {
            InitializeComponent();
        }
        #endregion

        #region Métodos
        
        private void LimpiarCasillas()
        {
            GPIngrediente.Enabled = false;
            DTGLista.Rows.Clear();
            TXTNombreIngrediente.Text = "";
            DINCantidad.Value = 0;
            BTNModificarIngrediente.Enabled = false;

            PCBFoto.Image = Resources.icFlashDesactivado;
            TXTNombreProducto.Text = "";
            DINPrecioVenta.Value = 0;
            TXTDescripcionPlato.Text = "";
            productoOK = false;
            ingredienteOK = false;
            LBLTotalNumeral.Text = "Peso Total: 0.00 gr";

        }
        private void JalarDatos()
        {
            receta.parecodrec = this.codTabMod;
            if (!receta.ObtenerDatos())
            {
                MessageBox.Show("No se encontró la receta '" + this.codTabMod + "'.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            producto.papdcodpro = receta.farecodpro;
            if (!producto.ObtenerDatos())
            {
                MessageBox.Show("No se encontró el producto '" + receta.farecodpro + "'.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            productoOK = true;

            TXTNombreProducto.Text = producto.capdnompro;
            DINPrecioVenta.Value = (double)producto.capdpreven;
            TXTDescripcionPlato.Text = producto.capddespro;
            SWBEstado.Value = receta.careestrec;

            if (string.IsNullOrWhiteSpace(producto.capdfotpro))
            {
                TieneFoto = false;
                PCBFoto.Image = Resources.icFlashDesactivado;
            }
            else
            {
                TieneFoto = true;
                PCBFoto.Image = MetodosGenerales.ConvertBase64StringToImage(producto.capdfotpro);
            }

            listaItems = new lrecdet().Lista("fardcodrec = '" + this.codTabMod + "'");
            ActualizarGridItems();
            ActualizarPesoTotal();

            GPIngrediente.Enabled = true;
        }
        private bool VerificarIntegridad()
        {
            if (!productoOK)
            {
                MessageBox.Show("Seleccione un plato.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (listaItems.Count == 0)
            {
                MessageBox.Show("Agregue al menos un ingrediente.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            foreach (lrecdet item in listaItems)
            {
                if (item.cardcaning <= 0)
                {
                    MessageBox.Show("La cantidad de '" + item.caignoming + "' debe ser mayor a 0.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private void ActualizarPesoTotal()
        {
            pesoTotal = 0;
            foreach (lrecdet a in listaItems)
            {
                pesoTotal += (double)a.cardcaning;
            }
            LBLTotalNumeral.Text = "Total: " + pesoTotal.ToString("N2") + " gr";
           
        }
        private void ActualizarGridItems()
        {
            DTGLista.Rows.Clear();


            foreach (lrecdet a in listaItems)
            {
                DTGLista.Rows.Add();

                DTGLista[0, DTGLista.Rows.Count - 1].Value = a.paigcoding;
                DTGLista[1, DTGLista.Rows.Count - 1].Value = a.caignoming;
                DTGLista[2, DTGLista.Rows.Count - 1].Value = a.cardcaning;
            }
        }
        private void AgregarItem(aingred ing)
        {

            lrecdet item = new lrecdet();
            item = listaItems.Find(x => x.paigcoding == ing.paigcoding);

            if (item != null)
            {                
                item.cardcaning += 1;                  
                        
            }
            else
            {                
                item = new lrecdet();
                item.paigcoding = ing.paigcoding;
                item.caignoming = ing.caignoming;
                item.caigcaning = ing.caigcaning;
                item.cardcaning = 1;
                    
                listaItems.Add(item);
                               
            }
            ActualizarGridItems();
            ActualizarPesoTotal();

        }
        #endregion

        #region Eventos
        private void LBLAgregarPlato_MouseHover(object sender, EventArgs e)
        {
            LBLAgregarPlato.ForeColor = Color.LightCoral;
            LBLAgregarPlato.Font = new Font(LBLAgregarPlato.Font, FontStyle.Underline);
        }
        private void LBLAgregarPlato_Click(object sender, EventArgs e)
        {
            FRMProductoBuscar a = new FRMProductoBuscar();
            a.condicion = "papdcodpro not in (select papdcodpro from aproduc,areceta where papdcodpro=farecodpro)";
            a.ShowDialog();
            if (a.seleccionadoOK)
            {
                this.producto = a.producto;
                this.productoOK = true;

                TXTNombreProducto.Text = this.producto.capdnompro;
                DINPrecioVenta.Value = (double)this.producto.capdpreven;
                TXTDescripcionPlato.Text = this.producto.capddespro;
                if (string.IsNullOrWhiteSpace(producto.capdfotpro))
                {
                    TieneFoto = false;
                    PCBFoto.Image = Resources.icFlashDesactivado;
                }
                else
                {
                    TieneFoto = true;
                    PCBFoto.Image = MetodosGenerales.ConvertBase64StringToImage(this.producto.capdfotpro);
                }
                GPIngrediente.Enabled = true;
            }
            else
            {
                this.productoOK = false;
                TXTNombreProducto.Text = "";
                DINPrecioVenta.Value = 0;
                TXTDescripcionPlato.Text = "";
                PCBFoto.Image = Resources.icFlashDesactivado;
                GPIngrediente.Enabled = false;

            }
        }
        private void LBLAgregarPlato_MouseLeave(object sender, EventArgs e)
        {
            LBLAgregarPlato.ForeColor = Color.OrangeRed;
            LBLAgregarPlato.Font = new Font(LBLAgregarPlato.Font, FontStyle.Regular);
        }
        private void LBLAgregarIngrediente_Click(object sender, EventArgs e)
        {
            FRMIngredienteBuscar a = new FRMIngredienteBuscar();
            a.ShowDialog();
            if (a.seleccionadoOK)
            {
                this.ingrediente = a.ingrediente;
                this.ingredienteOK = true;
                AgregarItem(ingrediente);
            }
            else
            {
                this.ingredienteOK = false;

            }

        }
        private void LBLAgregarIngrediente_MouseHover(object sender, EventArgs e)
        {
            LBLAgregarIngrediente.ForeColor = Color.LightCoral;
            LBLAgregarIngrediente.Font = new Font(LBLAgregarIngrediente.Font, FontStyle.Underline);
        }
        private void LBLAgregarIngrediente_MouseLeave(object sender, EventArgs e)
        {
            LBLAgregarIngrediente.ForeColor = Color.OrangeRed;
            LBLAgregarIngrediente.Font = new Font(LBLAgregarIngrediente.Font, FontStyle.Regular);

        }


        private void FRMRecetaRegistrar_Load(object sender, EventArgs e)
        {
            GPIngrediente.Enabled = false;
            if (this.modificar)
            {
                LBLAgregarPlato.Enabled = false;
                JalarDatos();
                BTNGrabar.Text = "&Modificar";
                this.Text = "Modificar " + nombreMin;
                GPPanelReceta.Text = "Modificar " + nombreMin;
                LBLAgregarPlato.Focus();
            }
            else
            {
                LBLAgregarPlato.Enabled = true;
                LimpiarCasillas();
                BTNGrabar.Text = "&Guardar";
                this.Text = "Registrar " + nombreMin;
                GPPanelReceta.Text = "Registrar " + nombreMin;
                LBLAgregarPlato.Focus();

            }
        }
        private void FRMRecetaRegistrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cerrar el formulario?",
                                "Pregunta",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button2) == DialogResult.No)
            {
                e.Cancel = true;
            }

        }
        private void BTNGrabar_Click(object sender, EventArgs e)
        {
            if (!VerificarIntegridad()) return;

            if (!modificar)
            {
                receta = new areceta();
                correlativo.pxnctipcor = "areceta";
                if (!correlativo.ObtenerSiguiente())
                {
                    MessageBox.Show("No se pudo generar el código de la receta.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                receta.parecodrec = correlativo.pxnctipcor + "-" +
                                    correlativo.cxncnumcor.ToString("D12");
                receta.carefeccre = DateTime.Now;
                receta.farecodpro = this.producto.papdcodpro;
            }
            // En modificación, receta ya viene cargada con su código, producto y fecha de creación
            receta.careestrec = SWBEstado.Value;
            receta.carefecmod = DateTime.Now;
            receta.carecaning = (decimal)pesoTotal;

            correlativo.pxnctipcor = "arecdet";
            if (!correlativo.ObtenerSiguiente(listaItems.Count))
            {
                MessageBox.Show("No se pudo generar los códigos del detalle.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            correlativo.cxncnumcor -= listaItems.Count - 1;
            foreach (lrecdet item in listaItems)
            {
                item.pardcoddet = correlativo.pxnctipcor + "-" +
                                  correlativo.cxncnumcor.ToString("D12");
                item.fardcoding = item.paigcoding;
                item.fardcodrec = receta.parecodrec;
                correlativo.cxncnumcor++;
                item.cardfeccre = DateTime.Now;
                item.cardfecmod = DateTime.Now;
            }

            bool ok;
            if (modificar)
                ok = receta.Modificar() && detalle.EliminarPorReceta(receta.parecodrec) && detalle.Grabar(listaItems);
            else
                ok = receta.Grabar() && detalle.Grabar(listaItems);

            if (ok)
            {
                MessageBox.Show(nombreMay + (modificar ? " modificada" : " guardada") + " correctamente!!",
                                "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.actualizar = true;
                this.FormClosing -= FRMRecetaRegistrar_FormClosing;
                this.Close();
            }
            else
            {
                MessageBox.Show(nombreMin + " no se pudo guardar!!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        private void DTGLista_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < listaItems.Count)
            {
                ingredModificar = listaItems[e.RowIndex];
                TXTNombreIngrediente.Text = ingredModificar.caignoming;
                DINCantidad.Value = (double)ingredModificar.cardcaning;
                modificarIngred = true;                
                DINCantidad.Enabled = true;
                BTNModificarIngrediente.Enabled = true;
            }
        }
        private void BTNModificarIngrediente_Click(object sender, EventArgs e)
        {                      
            if (modificarIngred)
            {
                ingredModificar.cardcaning = (decimal)DINCantidad.Value;
                ingredModificar.caignoming = TXTNombreIngrediente.Text;
            }
            
            ActualizarGridItems();
            ActualizarPesoTotal();
            BTNModificarIngrediente.Enabled = false;
            TXTNombreIngrediente.Text = "";
            DINCantidad.Value = 0;

        }
        private void inhabilitarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DTGLista.SelectedRows.Count > 0)
            {
                int index = DTGLista.SelectedRows[0].Index;
                if (index >= 0 && index < listaItems.Count)
                {
                    listaItems.RemoveAt(index);
                    ActualizarGridItems();
                    ActualizarPesoTotal();
                }
            }
        }
        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BTNModificarIngrediente_Click(sender, e);
        }
        private void BTNLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCasillas();
        }

        private void SWBEstado_ValueChanged(object sender, EventArgs e)
        {
            if (SWBEstado.Value)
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
