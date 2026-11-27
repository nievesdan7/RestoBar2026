namespace RestoBar2026
{
    partial class FRMRecetaRegistrar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GPPanelReceta = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.SWBEstado = new DevComponents.DotNetBar.Controls.SwitchButton();
            this.LBLEstado = new DevComponents.DotNetBar.LabelX();
            this.GPIngrediente = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.BTNModificarIngrediente = new DevComponents.DotNetBar.ButtonX();
            this.TXTNombreIngrediente = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.LBLTotalNumeral = new DevComponents.DotNetBar.LabelX();
            this.LBLCantidadIngrediente = new DevComponents.DotNetBar.LabelX();
            this.DINCantidad = new DevComponents.Editors.DoubleInput();
            this.LBLAgregarIngrediente = new DevComponents.DotNetBar.LabelX();
            this.DTGLista = new System.Windows.Forms.DataGridView();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new DevComponents.DotNetBar.Controls.DataGridViewIntegerInputColumn();
            this.GPPlato = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.DINPrecioVenta = new DevComponents.Editors.DoubleInput();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.PCBFoto = new System.Windows.Forms.PictureBox();
            this.TXTDescripcionPlato = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.TXTNombreProducto = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.LBLAgregarPlato = new DevComponents.DotNetBar.LabelX();
            this.BTNSalir = new DevComponents.DotNetBar.ButtonX();
            this.BTNLimpiar = new DevComponents.DotNetBar.ButtonX();
            this.BTNGrabar = new DevComponents.DotNetBar.ButtonX();
            this.CMSMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.modificarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inhabilitarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.GPPanelReceta.SuspendLayout();
            this.GPIngrediente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DINCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DTGLista)).BeginInit();
            this.GPPlato.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DINPrecioVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBFoto)).BeginInit();
            this.CMSMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // GPPanelReceta
            // 
            this.GPPanelReceta.BackColor = System.Drawing.Color.Gainsboro;
            this.GPPanelReceta.CanvasColor = System.Drawing.Color.Transparent;
            this.GPPanelReceta.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.GPPanelReceta.Controls.Add(this.SWBEstado);
            this.GPPanelReceta.Controls.Add(this.LBLEstado);
            this.GPPanelReceta.Controls.Add(this.GPIngrediente);
            this.GPPanelReceta.Controls.Add(this.GPPlato);
            this.GPPanelReceta.Controls.Add(this.BTNSalir);
            this.GPPanelReceta.Controls.Add(this.BTNLimpiar);
            this.GPPanelReceta.Controls.Add(this.BTNGrabar);
            this.GPPanelReceta.DisabledBackColor = System.Drawing.Color.Empty;
            this.GPPanelReceta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GPPanelReceta.Location = new System.Drawing.Point(0, 0);
            this.GPPanelReceta.Name = "GPPanelReceta";
            this.GPPanelReceta.Size = new System.Drawing.Size(756, 393);
            // 
            // 
            // 
            this.GPPanelReceta.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.GPPanelReceta.Style.BackColorGradientAngle = 90;
            this.GPPanelReceta.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.GPPanelReceta.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPanelReceta.Style.BorderBottomWidth = 1;
            this.GPPanelReceta.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.GPPanelReceta.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPanelReceta.Style.BorderLeftWidth = 1;
            this.GPPanelReceta.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPanelReceta.Style.BorderRightWidth = 1;
            this.GPPanelReceta.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPanelReceta.Style.BorderTopWidth = 1;
            this.GPPanelReceta.Style.CornerDiameter = 4;
            this.GPPanelReceta.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.GPPanelReceta.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.GPPanelReceta.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.GPPanelReceta.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.GPPanelReceta.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.GPPanelReceta.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.GPPanelReceta.TabIndex = 1;
            this.GPPanelReceta.Text = "Receta";
            // 
            // SWBEstado
            // 
            // 
            // 
            // 
            this.SWBEstado.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.SWBEstado.Location = new System.Drawing.Point(202, 3);
            this.SWBEstado.Name = "SWBEstado";
            this.SWBEstado.OffBackColor = System.Drawing.Color.OrangeRed;
            this.SWBEstado.OffText = "";
            this.SWBEstado.OffTextColor = System.Drawing.Color.DarkGoldenrod;
            this.SWBEstado.OnBackColor = System.Drawing.Color.Blue;
            this.SWBEstado.OnText = "";
            this.SWBEstado.OnTextColor = System.Drawing.Color.Aqua;
            this.SWBEstado.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.SWBEstado.Size = new System.Drawing.Size(57, 14);
            this.SWBEstado.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.SWBEstado.SwitchBackColor = System.Drawing.Color.Silver;
            this.SWBEstado.SwitchBorderColor = System.Drawing.Color.Silver;
            this.SWBEstado.TabIndex = 23;
            this.SWBEstado.Value = true;
            this.SWBEstado.ValueObject = "Y";
            this.SWBEstado.ValueChanged += new System.EventHandler(this.SWBEstado_ValueChanged);
            // 
            // LBLEstado
            // 
            this.LBLEstado.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.LBLEstado.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LBLEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEstado.ForeColor = System.Drawing.Color.Black;
            this.LBLEstado.Location = new System.Drawing.Point(126, 3);
            this.LBLEstado.Name = "LBLEstado";
            this.LBLEstado.Size = new System.Drawing.Size(70, 14);
            this.LBLEstado.TabIndex = 24;
            this.LBLEstado.Text = "Habilitado";
            // 
            // GPIngrediente
            // 
            this.GPIngrediente.BackColor = System.Drawing.Color.Gainsboro;
            this.GPIngrediente.CanvasColor = System.Drawing.SystemColors.Control;
            this.GPIngrediente.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.GPIngrediente.Controls.Add(this.BTNModificarIngrediente);
            this.GPIngrediente.Controls.Add(this.TXTNombreIngrediente);
            this.GPIngrediente.Controls.Add(this.LBLTotalNumeral);
            this.GPIngrediente.Controls.Add(this.LBLCantidadIngrediente);
            this.GPIngrediente.Controls.Add(this.DINCantidad);
            this.GPIngrediente.Controls.Add(this.LBLAgregarIngrediente);
            this.GPIngrediente.Controls.Add(this.DTGLista);
            this.GPIngrediente.DisabledBackColor = System.Drawing.Color.Empty;
            this.GPIngrediente.Location = new System.Drawing.Point(396, 3);
            this.GPIngrediente.Name = "GPIngrediente";
            this.GPIngrediente.Size = new System.Drawing.Size(347, 360);
            // 
            // 
            // 
            this.GPIngrediente.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.GPIngrediente.Style.BackColorGradientAngle = 90;
            this.GPIngrediente.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.GPIngrediente.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPIngrediente.Style.BorderBottomWidth = 1;
            this.GPIngrediente.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.GPIngrediente.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPIngrediente.Style.BorderLeftWidth = 1;
            this.GPIngrediente.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPIngrediente.Style.BorderRightWidth = 1;
            this.GPIngrediente.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPIngrediente.Style.BorderTopWidth = 1;
            this.GPIngrediente.Style.CornerDiameter = 4;
            this.GPIngrediente.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.GPIngrediente.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.GPIngrediente.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.GPIngrediente.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.GPIngrediente.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.GPIngrediente.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.GPIngrediente.TabIndex = 9;
            this.GPIngrediente.Text = "Ingredientes";
            // 
            // BTNModificarIngrediente
            // 
            this.BTNModificarIngrediente.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTNModificarIngrediente.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTNModificarIngrediente.Enabled = false;
            this.BTNModificarIngrediente.Image = global::RestoBar2026.Properties.Resources.icAceptar1;
            this.BTNModificarIngrediente.ImageFixedSize = new System.Drawing.Size(20, 20);
            this.BTNModificarIngrediente.Location = new System.Drawing.Point(225, 31);
            this.BTNModificarIngrediente.Name = "BTNModificarIngrediente";
            this.BTNModificarIngrediente.Size = new System.Drawing.Size(113, 22);
            this.BTNModificarIngrediente.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTNModificarIngrediente.TabIndex = 140;
            this.BTNModificarIngrediente.Text = "M&odificar";
            this.BTNModificarIngrediente.Click += new System.EventHandler(this.BTNModificarIngrediente_Click);
            // 
            // TXTNombreIngrediente
            // 
            this.TXTNombreIngrediente.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.TXTNombreIngrediente.Border.Class = "TextBoxBorder";
            this.TXTNombreIngrediente.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTNombreIngrediente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TXTNombreIngrediente.DisabledBackColor = System.Drawing.Color.White;
            this.TXTNombreIngrediente.Enabled = false;
            this.TXTNombreIngrediente.ForeColor = System.Drawing.Color.Black;
            this.TXTNombreIngrediente.Location = new System.Drawing.Point(3, 3);
            this.TXTNombreIngrediente.Multiline = true;
            this.TXTNombreIngrediente.Name = "TXTNombreIngrediente";
            this.TXTNombreIngrediente.PreventEnterBeep = true;
            this.TXTNombreIngrediente.ReadOnly = true;
            this.TXTNombreIngrediente.Size = new System.Drawing.Size(212, 22);
            this.TXTNombreIngrediente.TabIndex = 139;
            this.TXTNombreIngrediente.WatermarkText = "Nombre de Ingrediente";
            // 
            // LBLTotalNumeral
            // 
            this.LBLTotalNumeral.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.LBLTotalNumeral.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LBLTotalNumeral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLTotalNumeral.Location = new System.Drawing.Point(196, 311);
            this.LBLTotalNumeral.Name = "LBLTotalNumeral";
            this.LBLTotalNumeral.Size = new System.Drawing.Size(142, 23);
            this.LBLTotalNumeral.TabIndex = 138;
            this.LBLTotalNumeral.Text = "Peso Total: 0.00 gr";
            // 
            // LBLCantidadIngrediente
            // 
            this.LBLCantidadIngrediente.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.LBLCantidadIngrediente.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LBLCantidadIngrediente.ForeColor = System.Drawing.Color.Black;
            this.LBLCantidadIngrediente.Location = new System.Drawing.Point(3, 31);
            this.LBLCantidadIngrediente.Name = "LBLCantidadIngrediente";
            this.LBLCantidadIngrediente.Size = new System.Drawing.Size(58, 22);
            this.LBLCantidadIngrediente.TabIndex = 27;
            this.LBLCantidadIngrediente.Text = "Cantidad:";
            this.LBLCantidadIngrediente.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // DINCantidad
            // 
            // 
            // 
            // 
            this.DINCantidad.BackgroundStyle.Class = "DateTimeInputBackground";
            this.DINCantidad.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.DINCantidad.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.DINCantidad.Enabled = false;
            this.DINCantidad.Increment = 1D;
            this.DINCantidad.InputMouseWheelEnabled = false;
            this.DINCantidad.Location = new System.Drawing.Point(67, 31);
            this.DINCantidad.Name = "DINCantidad";
            this.DINCantidad.ShowUpDown = true;
            this.DINCantidad.Size = new System.Drawing.Size(148, 22);
            this.DINCantidad.TabIndex = 26;
            // 
            // LBLAgregarIngrediente
            // 
            this.LBLAgregarIngrediente.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.LBLAgregarIngrediente.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LBLAgregarIngrediente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLAgregarIngrediente.ForeColor = System.Drawing.Color.OrangeRed;
            this.LBLAgregarIngrediente.Location = new System.Drawing.Point(225, 3);
            this.LBLAgregarIngrediente.Name = "LBLAgregarIngrediente";
            this.LBLAgregarIngrediente.Size = new System.Drawing.Size(113, 14);
            this.LBLAgregarIngrediente.TabIndex = 137;
            this.LBLAgregarIngrediente.Text = ">Agregar Ingrediente...";
            this.LBLAgregarIngrediente.TextLineAlignment = System.Drawing.StringAlignment.Near;
            this.LBLAgregarIngrediente.Click += new System.EventHandler(this.LBLAgregarIngrediente_Click);
            this.LBLAgregarIngrediente.MouseLeave += new System.EventHandler(this.LBLAgregarIngrediente_MouseLeave);
            this.LBLAgregarIngrediente.MouseHover += new System.EventHandler(this.LBLAgregarIngrediente_MouseHover);
            // 
            // DTGLista
            // 
            this.DTGLista.AllowUserToAddRows = false;
            this.DTGLista.AllowUserToDeleteRows = false;
            this.DTGLista.AllowUserToResizeColumns = false;
            this.DTGLista.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuBar;
            this.DTGLista.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DTGLista.BackgroundColor = System.Drawing.Color.White;
            this.DTGLista.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DTGLista.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DTGLista.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DTGLista.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DTGLista.ColumnHeadersHeight = 35;
            this.DTGLista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DTGLista.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column9,
            this.Column2,
            this.Column1});
            this.DTGLista.ContextMenuStrip = this.CMSMenu;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DTGLista.DefaultCellStyle = dataGridViewCellStyle3;
            this.DTGLista.EnableHeadersVisualStyles = false;
            this.DTGLista.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.DTGLista.Location = new System.Drawing.Point(3, 59);
            this.DTGLista.MultiSelect = false;
            this.DTGLista.Name = "DTGLista";
            this.DTGLista.ReadOnly = true;
            this.DTGLista.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DTGLista.RowHeadersVisible = false;
            this.DTGLista.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DTGLista.RowTemplate.Height = 35;
            this.DTGLista.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DTGLista.Size = new System.Drawing.Size(335, 246);
            this.DTGLista.TabIndex = 136;
            this.DTGLista.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DTGLista_CellDoubleClick);
            // 
            // Column9
            // 
            this.Column9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column9.HeaderText = "Código";
            this.Column9.MinimumWidth = 60;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Visible = false;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Nombre";
            this.Column2.MinimumWidth = 180;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            // 
            // 
            // 
            this.Column1.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column1.HeaderText = "Cantidad (gr)";
            this.Column1.MinimumWidth = 70;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // GPPlato
            // 
            this.GPPlato.BackColor = System.Drawing.Color.Gainsboro;
            this.GPPlato.CanvasColor = System.Drawing.SystemColors.Control;
            this.GPPlato.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.GPPlato.Controls.Add(this.DINPrecioVenta);
            this.GPPlato.Controls.Add(this.labelX2);
            this.GPPlato.Controls.Add(this.PCBFoto);
            this.GPPlato.Controls.Add(this.TXTDescripcionPlato);
            this.GPPlato.Controls.Add(this.TXTNombreProducto);
            this.GPPlato.Controls.Add(this.LBLAgregarPlato);
            this.GPPlato.DisabledBackColor = System.Drawing.Color.Empty;
            this.GPPlato.Location = new System.Drawing.Point(6, 23);
            this.GPPlato.Name = "GPPlato";
            this.GPPlato.Size = new System.Drawing.Size(384, 293);
            // 
            // 
            // 
            this.GPPlato.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.GPPlato.Style.BackColorGradientAngle = 90;
            this.GPPlato.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.GPPlato.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPlato.Style.BorderBottomWidth = 1;
            this.GPPlato.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.GPPlato.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPlato.Style.BorderLeftWidth = 1;
            this.GPPlato.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPlato.Style.BorderRightWidth = 1;
            this.GPPlato.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPlato.Style.BorderTopWidth = 1;
            this.GPPlato.Style.CornerDiameter = 4;
            this.GPPlato.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.GPPlato.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.GPPlato.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.GPPlato.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.GPPlato.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.GPPlato.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.GPPlato.TabIndex = 8;
            this.GPPlato.Text = "Plato";
            // 
            // DINPrecioVenta
            // 
            // 
            // 
            // 
            this.DINPrecioVenta.BackgroundStyle.Class = "DateTimeInputBackground";
            this.DINPrecioVenta.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.DINPrecioVenta.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.DINPrecioVenta.Increment = 0D;
            this.DINPrecioVenta.InputMouseWheelEnabled = false;
            this.DINPrecioVenta.Location = new System.Drawing.Point(262, 171);
            this.DINPrecioVenta.Name = "DINPrecioVenta";
            this.DINPrecioVenta.ShowUpDown = true;
            this.DINPrecioVenta.Size = new System.Drawing.Size(113, 22);
            this.DINPrecioVenta.TabIndex = 25;
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(154, 171);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(102, 22);
            this.labelX2.TabIndex = 24;
            this.labelX2.Text = "Precio:";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // PCBFoto
            // 
            this.PCBFoto.BackColor = System.Drawing.Color.Gainsboro;
            this.PCBFoto.Image = global::RestoBar2026.Properties.Resources.icFlashDesactivado;
            this.PCBFoto.Location = new System.Drawing.Point(95, 3);
            this.PCBFoto.Name = "PCBFoto";
            this.PCBFoto.Size = new System.Drawing.Size(189, 129);
            this.PCBFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PCBFoto.TabIndex = 23;
            this.PCBFoto.TabStop = false;
            // 
            // TXTDescripcionPlato
            // 
            this.TXTDescripcionPlato.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.TXTDescripcionPlato.Border.Class = "TextBoxBorder";
            this.TXTDescripcionPlato.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTDescripcionPlato.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TXTDescripcionPlato.DisabledBackColor = System.Drawing.Color.White;
            this.TXTDescripcionPlato.Enabled = false;
            this.TXTDescripcionPlato.ForeColor = System.Drawing.Color.Black;
            this.TXTDescripcionPlato.Location = new System.Drawing.Point(3, 199);
            this.TXTDescripcionPlato.Multiline = true;
            this.TXTDescripcionPlato.Name = "TXTDescripcionPlato";
            this.TXTDescripcionPlato.PreventEnterBeep = true;
            this.TXTDescripcionPlato.ReadOnly = true;
            this.TXTDescripcionPlato.Size = new System.Drawing.Size(372, 68);
            this.TXTDescripcionPlato.TabIndex = 22;
            this.TXTDescripcionPlato.WatermarkText = "Descripcion";
            // 
            // TXTNombreProducto
            // 
            this.TXTNombreProducto.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.TXTNombreProducto.Border.Class = "TextBoxBorder";
            this.TXTNombreProducto.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTNombreProducto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TXTNombreProducto.DisabledBackColor = System.Drawing.Color.White;
            this.TXTNombreProducto.Enabled = false;
            this.TXTNombreProducto.ForeColor = System.Drawing.Color.Black;
            this.TXTNombreProducto.Location = new System.Drawing.Point(3, 143);
            this.TXTNombreProducto.Multiline = true;
            this.TXTNombreProducto.Name = "TXTNombreProducto";
            this.TXTNombreProducto.PreventEnterBeep = true;
            this.TXTNombreProducto.ReadOnly = true;
            this.TXTNombreProducto.Size = new System.Drawing.Size(372, 22);
            this.TXTNombreProducto.TabIndex = 21;
            this.TXTNombreProducto.WatermarkText = "Nombre de Plato";
            // 
            // LBLAgregarPlato
            // 
            this.LBLAgregarPlato.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.LBLAgregarPlato.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LBLAgregarPlato.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLAgregarPlato.ForeColor = System.Drawing.Color.OrangeRed;
            this.LBLAgregarPlato.Location = new System.Drawing.Point(301, 3);
            this.LBLAgregarPlato.Name = "LBLAgregarPlato";
            this.LBLAgregarPlato.Size = new System.Drawing.Size(74, 14);
            this.LBLAgregarPlato.TabIndex = 1;
            this.LBLAgregarPlato.Text = ">Elegir Plato...";
            this.LBLAgregarPlato.TextLineAlignment = System.Drawing.StringAlignment.Near;
            this.LBLAgregarPlato.Click += new System.EventHandler(this.LBLAgregarPlato_Click);
            this.LBLAgregarPlato.MouseLeave += new System.EventHandler(this.LBLAgregarPlato_MouseLeave);
            this.LBLAgregarPlato.MouseHover += new System.EventHandler(this.LBLAgregarPlato_MouseHover);
            // 
            // BTNSalir
            // 
            this.BTNSalir.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTNSalir.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTNSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BTNSalir.Image = global::RestoBar2026.Properties.Resources.icCancelarRedondo;
            this.BTNSalir.ImageFixedSize = new System.Drawing.Size(30, 30);
            this.BTNSalir.Location = new System.Drawing.Point(265, 319);
            this.BTNSalir.Name = "BTNSalir";
            this.BTNSalir.Size = new System.Drawing.Size(125, 44);
            this.BTNSalir.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTNSalir.TabIndex = 3;
            this.BTNSalir.Text = "&Salir";
            // 
            // BTNLimpiar
            // 
            this.BTNLimpiar.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTNLimpiar.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTNLimpiar.Image = global::RestoBar2026.Properties.Resources.icLimpiar;
            this.BTNLimpiar.ImageFixedSize = new System.Drawing.Size(30, 30);
            this.BTNLimpiar.Location = new System.Drawing.Point(137, 319);
            this.BTNLimpiar.Name = "BTNLimpiar";
            this.BTNLimpiar.Size = new System.Drawing.Size(122, 44);
            this.BTNLimpiar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTNLimpiar.TabIndex = 2;
            this.BTNLimpiar.Text = "&Limpiar";
            this.BTNLimpiar.Click += new System.EventHandler(this.BTNLimpiar_Click);
            // 
            // BTNGrabar
            // 
            this.BTNGrabar.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTNGrabar.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTNGrabar.Image = global::RestoBar2026.Properties.Resources.icGuardar;
            this.BTNGrabar.ImageFixedSize = new System.Drawing.Size(30, 30);
            this.BTNGrabar.Location = new System.Drawing.Point(6, 319);
            this.BTNGrabar.Name = "BTNGrabar";
            this.BTNGrabar.Size = new System.Drawing.Size(125, 44);
            this.BTNGrabar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTNGrabar.TabIndex = 1;
            this.BTNGrabar.Text = "&Grabar";
            this.BTNGrabar.Click += new System.EventHandler(this.BTNGrabar_Click);
            // 
            // CMSMenu
            // 
            this.CMSMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modificarToolStripMenuItem,
            this.inhabilitarToolStripMenuItem});
            this.CMSMenu.Name = "CMSMenu";
            this.CMSMenu.Size = new System.Drawing.Size(126, 48);
            // 
            // modificarToolStripMenuItem
            // 
            this.modificarToolStripMenuItem.Name = "modificarToolStripMenuItem";
            this.modificarToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.modificarToolStripMenuItem.Text = "&Modificar";
            this.modificarToolStripMenuItem.Click += new System.EventHandler(this.modificarToolStripMenuItem_Click);
            // 
            // inhabilitarToolStripMenuItem
            // 
            this.inhabilitarToolStripMenuItem.Name = "inhabilitarToolStripMenuItem";
            this.inhabilitarToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.inhabilitarToolStripMenuItem.Text = "&Eliminar";
            this.inhabilitarToolStripMenuItem.Click += new System.EventHandler(this.inhabilitarToolStripMenuItem_Click);
            // 
            // FRMRecetaRegistrar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(756, 393);
            this.Controls.Add(this.GPPanelReceta);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FRMRecetaRegistrar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRMRecetaRegistrar";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FRMRecetaRegistrar_FormClosing);
            this.Load += new System.EventHandler(this.FRMRecetaRegistrar_Load);
            this.GPPanelReceta.ResumeLayout(false);
            this.GPIngrediente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DINCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DTGLista)).EndInit();
            this.GPPlato.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DINPrecioVenta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PCBFoto)).EndInit();
            this.CMSMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.GroupPanel GPPanelReceta;
        private DevComponents.DotNetBar.ButtonX BTNSalir;
        private DevComponents.DotNetBar.ButtonX BTNLimpiar;
        private DevComponents.DotNetBar.ButtonX BTNGrabar;
        private DevComponents.DotNetBar.Controls.GroupPanel GPPlato;
        private DevComponents.DotNetBar.LabelX LBLAgregarPlato;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTDescripcionPlato;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTNombreProducto;
        private System.Windows.Forms.PictureBox PCBFoto;
        private DevComponents.DotNetBar.Controls.GroupPanel GPIngrediente;
        private DevComponents.DotNetBar.LabelX LBLAgregarIngrediente;
        private System.Windows.Forms.DataGridView DTGLista;
        private DevComponents.Editors.DoubleInput DINPrecioVenta;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.LabelX LBLTotalNumeral;
        private DevComponents.DotNetBar.LabelX LBLCantidadIngrediente;
        private DevComponents.Editors.DoubleInput DINCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private DevComponents.DotNetBar.Controls.DataGridViewIntegerInputColumn Column1;
        private DevComponents.DotNetBar.ButtonX BTNModificarIngrediente;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTNombreIngrediente;
        private System.Windows.Forms.ContextMenuStrip CMSMenu;
        private System.Windows.Forms.ToolStripMenuItem modificarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inhabilitarToolStripMenuItem;
        private DevComponents.DotNetBar.Controls.SwitchButton SWBEstado;
        private DevComponents.DotNetBar.LabelX LBLEstado;
    }
}