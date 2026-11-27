namespace RestoBar2026
{
    partial class FRMPedidosLista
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TMRActualizar = new System.Windows.Forms.Timer(this.components);
            this.LBLPendientes = new System.Windows.Forms.Label();
            this.LBLPedido = new System.Windows.Forms.Label();
            this.DTGDetalle = new System.Windows.Forms.DataGridView();
            this.GPDetalle = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.expandablePanel1 = new DevComponents.DotNetBar.ExpandablePanel();
            this.groupPanelBusqueda = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.BTN_Buscar = new DevComponents.DotNetBar.ButtonX();
            this.TXTFiltrar = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.IIN_Filas = new DevComponents.Editors.IntegerInput();
            this.EPN_Opciones = new DevComponents.DotNetBar.ExpandablePanel();
            this.BTN_Reporte = new DevComponents.DotNetBar.ButtonX();
            this.GPPedidos = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.DTGPedidos = new System.Windows.Forms.DataGridView();
            this.CMBFiltro = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.DTGDetalle)).BeginInit();
            this.GPDetalle.SuspendLayout();
            this.expandablePanel1.SuspendLayout();
            this.groupPanelBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IIN_Filas)).BeginInit();
            this.EPN_Opciones.SuspendLayout();
            this.GPPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DTGPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // TMRActualizar
            // 
            this.TMRActualizar.Interval = 5000;
            this.TMRActualizar.Tick += new System.EventHandler(this.TMRActualizar_Tick);
            // 
            // LBLPendientes
            // 
            this.LBLPendientes.Dock = System.Windows.Forms.DockStyle.Top;
            this.LBLPendientes.Location = new System.Drawing.Point(0, 0);
            this.LBLPendientes.Name = "LBLPendientes";
            this.LBLPendientes.Size = new System.Drawing.Size(546, 27);
            this.LBLPendientes.TabIndex = 137;
            this.LBLPendientes.Text = "Contador de pendientes";
            this.LBLPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LBLPedido
            // 
            this.LBLPedido.Dock = System.Windows.Forms.DockStyle.Top;
            this.LBLPedido.Location = new System.Drawing.Point(0, 0);
            this.LBLPedido.Name = "LBLPedido";
            this.LBLPedido.Size = new System.Drawing.Size(368, 27);
            this.LBLPedido.TabIndex = 138;
            this.LBLPedido.Text = "Datos del pedido seleccionado";
            this.LBLPedido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DTGDetalle
            // 
            this.DTGDetalle.AllowUserToAddRows = false;
            this.DTGDetalle.AllowUserToDeleteRows = false;
            this.DTGDetalle.AllowUserToResizeColumns = false;
            this.DTGDetalle.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.MenuBar;
            this.DTGDetalle.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.DTGDetalle.BackgroundColor = System.Drawing.Color.White;
            this.DTGDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DTGDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DTGDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DTGDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.DTGDetalle.ColumnHeadersHeight = 35;
            this.DTGDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DTGDetalle.DefaultCellStyle = dataGridViewCellStyle9;
            this.DTGDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DTGDetalle.EnableHeadersVisualStyles = false;
            this.DTGDetalle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.DTGDetalle.Location = new System.Drawing.Point(0, 27);
            this.DTGDetalle.MultiSelect = false;
            this.DTGDetalle.Name = "DTGDetalle";
            this.DTGDetalle.ReadOnly = true;
            this.DTGDetalle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DTGDetalle.RowHeadersVisible = false;
            this.DTGDetalle.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DTGDetalle.RowTemplate.Height = 35;
            this.DTGDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DTGDetalle.Size = new System.Drawing.Size(368, 335);
            this.DTGDetalle.TabIndex = 134;
            // 
            // GPDetalle
            // 
            this.GPDetalle.BackColor = System.Drawing.Color.Gainsboro;
            this.GPDetalle.CanvasColor = System.Drawing.SystemColors.Control;
            this.GPDetalle.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.GPDetalle.Controls.Add(this.DTGDetalle);
            this.GPDetalle.Controls.Add(this.LBLPedido);
            this.GPDetalle.DisabledBackColor = System.Drawing.Color.Empty;
            this.GPDetalle.Dock = System.Windows.Forms.DockStyle.Right;
            this.GPDetalle.Location = new System.Drawing.Point(632, 99);
            this.GPDetalle.Name = "GPDetalle";
            this.GPDetalle.Size = new System.Drawing.Size(374, 385);
            // 
            // 
            // 
            this.GPDetalle.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.GPDetalle.Style.BackColorGradientAngle = 90;
            this.GPDetalle.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.GPDetalle.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPDetalle.Style.BorderBottomWidth = 1;
            this.GPDetalle.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.GPDetalle.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPDetalle.Style.BorderLeftWidth = 1;
            this.GPDetalle.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPDetalle.Style.BorderRightWidth = 1;
            this.GPDetalle.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPDetalle.Style.BorderTopWidth = 1;
            this.GPDetalle.Style.CornerDiameter = 4;
            this.GPDetalle.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.GPDetalle.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.GPDetalle.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.GPDetalle.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.GPDetalle.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.GPDetalle.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.GPDetalle.TabIndex = 137;
            this.GPDetalle.Text = "Detalle";
            // 
            // expandablePanel1
            // 
            this.expandablePanel1.CanvasColor = System.Drawing.SystemColors.Control;
            this.expandablePanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.expandablePanel1.Controls.Add(this.groupPanelBusqueda);
            this.expandablePanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.expandablePanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.expandablePanel1.HideControlsWhenCollapsed = true;
            this.expandablePanel1.Location = new System.Drawing.Point(80, 0);
            this.expandablePanel1.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.expandablePanel1.Name = "expandablePanel1";
            this.expandablePanel1.Size = new System.Drawing.Size(926, 99);
            this.expandablePanel1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.expandablePanel1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.expandablePanel1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.expandablePanel1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.expandablePanel1.Style.GradientAngle = 90;
            this.expandablePanel1.TabIndex = 145;
            this.expandablePanel1.TitleHeight = 32;
            this.expandablePanel1.TitleStyle.Alignment = System.Drawing.StringAlignment.Center;
            this.expandablePanel1.TitleStyle.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.expandablePanel1.TitleStyle.Border = DevComponents.DotNetBar.eBorderType.RaisedInner;
            this.expandablePanel1.TitleStyle.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.expandablePanel1.TitleStyle.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.expandablePanel1.TitleStyle.GradientAngle = 90;
            this.expandablePanel1.TitleText = "Filtrar";
            // 
            // groupPanelBusqueda
            // 
            this.groupPanelBusqueda.BackColor = System.Drawing.Color.Transparent;
            this.groupPanelBusqueda.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanelBusqueda.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanelBusqueda.Controls.Add(this.CMBFiltro);
            this.groupPanelBusqueda.Controls.Add(this.BTN_Buscar);
            this.groupPanelBusqueda.Controls.Add(this.TXTFiltrar);
            this.groupPanelBusqueda.Controls.Add(this.IIN_Filas);
            this.groupPanelBusqueda.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanelBusqueda.Location = new System.Drawing.Point(8, 32);
            this.groupPanelBusqueda.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.groupPanelBusqueda.Name = "groupPanelBusqueda";
            this.groupPanelBusqueda.Size = new System.Drawing.Size(510, 58);
            // 
            // 
            // 
            this.groupPanelBusqueda.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanelBusqueda.Style.BackColorGradientAngle = 90;
            this.groupPanelBusqueda.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanelBusqueda.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanelBusqueda.Style.BorderBottomWidth = 1;
            this.groupPanelBusqueda.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanelBusqueda.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanelBusqueda.Style.BorderLeftWidth = 1;
            this.groupPanelBusqueda.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanelBusqueda.Style.BorderRightWidth = 1;
            this.groupPanelBusqueda.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanelBusqueda.Style.BorderTopWidth = 1;
            this.groupPanelBusqueda.Style.CornerDiameter = 4;
            this.groupPanelBusqueda.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanelBusqueda.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanelBusqueda.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanelBusqueda.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanelBusqueda.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanelBusqueda.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanelBusqueda.TabIndex = 14;
            this.groupPanelBusqueda.Text = "Búsqueda";
            // 
            // BTN_Buscar
            // 
            this.BTN_Buscar.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTN_Buscar.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTN_Buscar.Image = global::RestoBar2026.Properties.Resources.icBuscar;
            this.BTN_Buscar.ImageFixedSize = new System.Drawing.Size(20, 20);
            this.BTN_Buscar.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.BTN_Buscar.Location = new System.Drawing.Point(344, 3);
            this.BTN_Buscar.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.BTN_Buscar.Name = "BTN_Buscar";
            this.BTN_Buscar.Size = new System.Drawing.Size(22, 22);
            this.BTN_Buscar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTN_Buscar.TabIndex = 14;
            // 
            // TXTFiltrar
            // 
            this.TXTFiltrar.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.TXTFiltrar.Border.Class = "TextBoxBorder";
            this.TXTFiltrar.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.TXTFiltrar.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TXTFiltrar.DisabledBackColor = System.Drawing.Color.White;
            this.TXTFiltrar.ForeColor = System.Drawing.Color.Black;
            this.TXTFiltrar.Location = new System.Drawing.Point(123, 3);
            this.TXTFiltrar.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.TXTFiltrar.Name = "TXTFiltrar";
            this.TXTFiltrar.PreventEnterBeep = true;
            this.TXTFiltrar.Size = new System.Drawing.Size(213, 22);
            this.TXTFiltrar.TabIndex = 13;
            this.TXTFiltrar.WatermarkText = "Datos a Buscar...";
            // 
            // IIN_Filas
            // 
            // 
            // 
            // 
            this.IIN_Filas.BackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText;
            this.IIN_Filas.BackgroundStyle.Class = "DateTimeInputBackground";
            this.IIN_Filas.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.IIN_Filas.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.IIN_Filas.Increment = 10;
            this.IIN_Filas.Location = new System.Drawing.Point(9, 3);
            this.IIN_Filas.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.IIN_Filas.MaxValue = 1000;
            this.IIN_Filas.MinValue = 0;
            this.IIN_Filas.Name = "IIN_Filas";
            this.IIN_Filas.ShowUpDown = true;
            this.IIN_Filas.Size = new System.Drawing.Size(107, 22);
            this.IIN_Filas.TabIndex = 10;
            this.IIN_Filas.Value = 50;
            // 
            // EPN_Opciones
            // 
            this.EPN_Opciones.CanvasColor = System.Drawing.SystemColors.Control;
            this.EPN_Opciones.CollapseDirection = DevComponents.DotNetBar.eCollapseDirection.RightToLeft;
            this.EPN_Opciones.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.EPN_Opciones.Controls.Add(this.BTN_Reporte);
            this.EPN_Opciones.DisabledBackColor = System.Drawing.Color.Empty;
            this.EPN_Opciones.Dock = System.Windows.Forms.DockStyle.Left;
            this.EPN_Opciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EPN_Opciones.HideControlsWhenCollapsed = true;
            this.EPN_Opciones.Location = new System.Drawing.Point(0, 0);
            this.EPN_Opciones.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.EPN_Opciones.Name = "EPN_Opciones";
            this.EPN_Opciones.Size = new System.Drawing.Size(80, 484);
            this.EPN_Opciones.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.EPN_Opciones.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.EPN_Opciones.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.EPN_Opciones.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemText;
            this.EPN_Opciones.Style.GradientAngle = 90;
            this.EPN_Opciones.TabIndex = 144;
            this.EPN_Opciones.TitleHeight = 32;
            this.EPN_Opciones.TitleStyle.Alignment = System.Drawing.StringAlignment.Center;
            this.EPN_Opciones.TitleStyle.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.EPN_Opciones.TitleStyle.Border = DevComponents.DotNetBar.eBorderType.RaisedInner;
            this.EPN_Opciones.TitleStyle.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.EPN_Opciones.TitleStyle.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.EPN_Opciones.TitleStyle.GradientAngle = 90;
            this.EPN_Opciones.TitleStyleMouseDown.BackColor1.Color = System.Drawing.Color.Transparent;
            this.EPN_Opciones.TitleText = "Opciones";
            // 
            // BTN_Reporte
            // 
            this.BTN_Reporte.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BTN_Reporte.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.BTN_Reporte.Dock = System.Windows.Forms.DockStyle.Top;
            this.BTN_Reporte.Image = global::RestoBar2026.Properties.Resources.icCalendario;
            this.BTN_Reporte.ImageFixedSize = new System.Drawing.Size(60, 60);
            this.BTN_Reporte.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.BTN_Reporte.Location = new System.Drawing.Point(0, 32);
            this.BTN_Reporte.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.BTN_Reporte.Name = "BTN_Reporte";
            this.BTN_Reporte.Size = new System.Drawing.Size(80, 90);
            this.BTN_Reporte.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BTN_Reporte.TabIndex = 8;
            this.BTN_Reporte.Text = "&Reporte";
            // 
            // GPPedidos
            // 
            this.GPPedidos.BackColor = System.Drawing.Color.Gainsboro;
            this.GPPedidos.CanvasColor = System.Drawing.SystemColors.Control;
            this.GPPedidos.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.GPPedidos.Controls.Add(this.DTGPedidos);
            this.GPPedidos.Controls.Add(this.LBLPendientes);
            this.GPPedidos.DisabledBackColor = System.Drawing.Color.Empty;
            this.GPPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GPPedidos.Location = new System.Drawing.Point(80, 99);
            this.GPPedidos.Name = "GPPedidos";
            this.GPPedidos.Size = new System.Drawing.Size(552, 385);
            // 
            // 
            // 
            this.GPPedidos.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.GPPedidos.Style.BackColorGradientAngle = 90;
            this.GPPedidos.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.GPPedidos.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPedidos.Style.BorderBottomWidth = 1;
            this.GPPedidos.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.GPPedidos.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPedidos.Style.BorderLeftWidth = 1;
            this.GPPedidos.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPedidos.Style.BorderRightWidth = 1;
            this.GPPedidos.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.GPPedidos.Style.BorderTopWidth = 1;
            this.GPPedidos.Style.CornerDiameter = 4;
            this.GPPedidos.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.GPPedidos.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.GPPedidos.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.GPPedidos.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.GPPedidos.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.GPPedidos.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.GPPedidos.TabIndex = 146;
            this.GPPedidos.Text = "Pedidos";
            // 
            // DTGPedidos
            // 
            this.DTGPedidos.AllowUserToAddRows = false;
            this.DTGPedidos.AllowUserToDeleteRows = false;
            this.DTGPedidos.AllowUserToResizeColumns = false;
            this.DTGPedidos.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.MenuBar;
            this.DTGPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.DTGPedidos.BackgroundColor = System.Drawing.Color.White;
            this.DTGPedidos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DTGPedidos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DTGPedidos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DTGPedidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.DTGPedidos.ColumnHeadersHeight = 35;
            this.DTGPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DTGPedidos.DefaultCellStyle = dataGridViewCellStyle12;
            this.DTGPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DTGPedidos.EnableHeadersVisualStyles = false;
            this.DTGPedidos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.DTGPedidos.Location = new System.Drawing.Point(0, 27);
            this.DTGPedidos.MultiSelect = false;
            this.DTGPedidos.Name = "DTGPedidos";
            this.DTGPedidos.ReadOnly = true;
            this.DTGPedidos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DTGPedidos.RowHeadersVisible = false;
            this.DTGPedidos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DTGPedidos.RowTemplate.Height = 35;
            this.DTGPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DTGPedidos.Size = new System.Drawing.Size(546, 335);
            this.DTGPedidos.TabIndex = 136;
            // 
            // CMBFiltro
            // 
            this.CMBFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMBFiltro.FormattingEnabled = true;
            this.CMBFiltro.Location = new System.Drawing.Point(374, 2);
            this.CMBFiltro.Name = "CMBFiltro";
            this.CMBFiltro.Size = new System.Drawing.Size(121, 24);
            this.CMBFiltro.TabIndex = 137;
            // 
            // FRMPedidosLista
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 484);
            this.Controls.Add(this.GPPedidos);
            this.Controls.Add(this.GPDetalle);
            this.Controls.Add(this.expandablePanel1);
            this.Controls.Add(this.EPN_Opciones);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FRMPedidosLista";
            this.Text = "FRMPedidosLista";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FRMPedidoLista_FormClosing);
            this.Load += new System.EventHandler(this.FRMPedidosLista_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DTGDetalle)).EndInit();
            this.GPDetalle.ResumeLayout(false);
            this.expandablePanel1.ResumeLayout(false);
            this.groupPanelBusqueda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IIN_Filas)).EndInit();
            this.EPN_Opciones.ResumeLayout(false);
            this.GPPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DTGPedidos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer TMRActualizar;
        private System.Windows.Forms.Label LBLPendientes;
        private System.Windows.Forms.Label LBLPedido;
        private System.Windows.Forms.DataGridView DTGDetalle;
        private DevComponents.DotNetBar.Controls.GroupPanel GPDetalle;
        private DevComponents.DotNetBar.ExpandablePanel expandablePanel1;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanelBusqueda;
        private DevComponents.DotNetBar.ButtonX BTN_Buscar;
        private DevComponents.DotNetBar.Controls.TextBoxX TXTFiltrar;
        private DevComponents.Editors.IntegerInput IIN_Filas;
        private DevComponents.DotNetBar.ExpandablePanel EPN_Opciones;
        private DevComponents.DotNetBar.ButtonX BTN_Reporte;
        private DevComponents.DotNetBar.Controls.GroupPanel GPPedidos;
        private System.Windows.Forms.DataGridView DTGPedidos;
        private System.Windows.Forms.ComboBox CMBFiltro;
    }
}