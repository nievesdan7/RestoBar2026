using CapaRN;
using System;
using System.Data;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace RestoBar2026
{
    public partial class FRMPedidosLista : DevComponents.DotNetBar.Office2007Form
    {
        private apedido pedido = new apedido();
        private int enPreparacionPrevios = -1;
        private bool cargando = false;

        public FRMPedidosLista()
        {
            InitializeComponent();
        }

        private void FRMPedidosLista_Load(object sender, EventArgs e)
        {
            foreach (DataGridView g in new[] { DTGPedidos, DTGDetalle })
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.AllowUserToDeleteRows = false;
                g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                g.MultiSelect = false;
                g.RowHeadersVisible = false;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            CMBFiltro.Items.Add("En preparación");
            CMBFiltro.Items.Add("Últimos 2 días (todos)");
            CMBFiltro.SelectedIndex = 0;   // dispara Actualizar()

            TMRActualizar.Start();
        }

        private void FRMPedidoLista_FormClosing(object sender, FormClosingEventArgs e)
        {
            TMRActualizar.Stop();
        }

        private void TMRActualizar_Tick(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void CMBFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            enPreparacionPrevios = -1;
            Actualizar();
        }

        private string CodigoSeleccionado()
        {
            if (DTGPedidos.CurrentRow == null) return null;
            return DTGPedidos.CurrentRow.Cells["papecodped"].Value as string;
        }

        private void Actualizar()
        {
            if (cargando) return;
            cargando = true;
            TMRActualizar.Stop();
            try
            {
                string seleccionado = CodigoSeleccionado();
                string where = CMBFiltro.SelectedIndex == 0
                    ? "capeestped = 'EN PREPARACION'"
                    : "capefeccre > now() - interval '2 days'";

                DataTable dt = pedido.ListaCabecera(where);

                int enPreparacion = 0;
                foreach (DataRow r in dt.Rows)
                    if ((string)r["capeestped"] == "EN PREPARACION") enPreparacion++;

                if (enPreparacionPrevios >= 0 && enPreparacion > enPreparacionPrevios)
                    SystemSounds.Exclamation.Play();
                enPreparacionPrevios = enPreparacion;
                LBLPendientes.Text = "En preparación: " + enPreparacion;

                DTGPedidos.DataSource = dt;
                ConfigurarColumnas();
                PintarFilas();

                if (seleccionado != null)
                {
                    foreach (DataGridViewRow fila in DTGPedidos.Rows)
                    {
                        if ((string)fila.Cells["papecodped"].Value == seleccionado)
                        {
                            DTGPedidos.CurrentCell = fila.Cells["capecodmes"];
                            break;
                        }
                    }
                }
                CargarDetalle();
            }
            catch (Exception ex)
            {
                LBLPendientes.Text = "Sin conexión con la base de datos";
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                cargando = false;
                TMRActualizar.Start();
            }
        }

        private void ConfigurarColumnas()
        {
            DTGPedidos.Columns["papecodped"].Visible = false;
            DTGPedidos.Columns["capecodmes"].HeaderText = "Mesa";
            DTGPedidos.Columns["capeestped"].HeaderText = "Estado";
            DTGPedidos.Columns["capeobsped"].HeaderText = "Observación";
            DTGPedidos.Columns["capetotped"].HeaderText = "Total";
            DTGPedidos.Columns["capetotped"].DefaultCellStyle.Format = "N2";
            DTGPedidos.Columns["capefeccre"].HeaderText = "Hora";
            DTGPedidos.Columns["capefeccre"].DefaultCellStyle.Format = "dd/MM HH:mm:ss";
        }

        private void PintarFilas()
        {
            foreach (DataGridViewRow fila in DTGPedidos.Rows)
            {
                switch ((string)fila.Cells["capeestped"].Value)
                {
                    case "EN PREPARACION": fila.DefaultCellStyle.BackColor = Color.LightSkyBlue; break;
                    case "ENTREGADO": fila.DefaultCellStyle.BackColor = Color.Honeydew; break;
                    case "CANCELADO":
                        fila.DefaultCellStyle.BackColor = Color.Salmon;
                        fila.DefaultCellStyle.ForeColor = Color.White;
                        break;
                }
            }
        }

        private void DTGPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            CargarDetalle();
        }

        private void CargarDetalle()
        {
            string cod = CodigoSeleccionado();
            if (cod == null)
            {
                DTGDetalle.DataSource = null;
                LBLPedido.Text = "";
                return;
            }

            DataGridViewRow fila = DTGPedidos.CurrentRow;
            LBLPedido.Text = "Mesa " + fila.Cells["capecodmes"].Value +
                             "  |  " + fila.Cells["capeobsped"].Value;

            try
            {
                DTGDetalle.DataSource = pedido.ListaDetalle(cod);
                DTGDetalle.Columns["capdnompro"].HeaderText = "Producto";
                DTGDetalle.Columns["cpdecanpro"].HeaderText = "Cant.";
                DTGDetalle.Columns["cpdepreuni"].HeaderText = "P. unit.";
                DTGDetalle.Columns["cpdepreuni"].DefaultCellStyle.Format = "N2";
                DTGDetalle.Columns["subtotal"].HeaderText = "Subtotal";
                DTGDetalle.Columns["subtotal"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }
}