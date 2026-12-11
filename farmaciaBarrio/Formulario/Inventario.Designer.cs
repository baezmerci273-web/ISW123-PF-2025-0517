namespace farmaciaBarrio.Formulario
{
    partial class Inventario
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
            tbpVenta = new TabPage();
            gpbHistorialVentas = new GroupBox();
            dgvVentas = new DataGridView();
            btnReporteVentas = new Button();
            btnCargarVentas = new Button();
            gpbRegistrarVenta = new GroupBox();
            btnRegistrarVenta = new Button();
            lblVentaTotal = new Label();
            chkVentaReceta = new CheckBox();
            nudVentaCantidad = new NumericUpDown();
            cmbVentaMedicamento = new ComboBox();
            lblVentaCantidad = new Label();
            lblVentaMed = new Label();
            tbpInventario = new TabPage();
            gpbListMedicamento = new GroupBox();
            dgvMedicamentos = new DataGridView();
            lblCargar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            gpbNedicamentos = new GroupBox();
            groupBox2 = new GroupBox();
            btnMedReporte = new Button();
            btnMedEliminar = new Button();
            btnMedActualizar = new Button();
            btnMedGuardar = new Button();
            dtpMedVencimiento = new DateTimePicker();
            nudMedStock = new NumericUpDown();
            nudMedPrecio = new NumericUpDown();
            cmbMedCategoria = new ComboBox();
            txtMedNombre = new TextBox();
            chkReceta = new CheckBox();
            lblFecha = new Label();
            lblStock = new Label();
            lblPrecio = new Label();
            lblCategoria = new Label();
            lblNombre = new Label();
            statusStrip1 = new StatusStrip();
            lblAlertaEstado = new ToolStripStatusLabel();
            tbpMenu = new TabControl();
            tbpUsuarios = new TabPage();
            gpbDatosUsuario = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            tbpVenta.SuspendLayout();
            gpbHistorialVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            gpbRegistrarVenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudVentaCantidad).BeginInit();
            tbpInventario.SuspendLayout();
            gpbListMedicamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            gpbNedicamentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMedStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMedPrecio).BeginInit();
            statusStrip1.SuspendLayout();
            tbpMenu.SuspendLayout();
            tbpUsuarios.SuspendLayout();
            gpbDatosUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tbpVenta
            // 
            tbpVenta.BackColor = Color.Azure;
            tbpVenta.Controls.Add(gpbHistorialVentas);
            tbpVenta.Controls.Add(gpbRegistrarVenta);
            tbpVenta.Location = new Point(4, 29);
            tbpVenta.Name = "tbpVenta";
            tbpVenta.Padding = new Padding(3);
            tbpVenta.Size = new Size(1235, 612);
            tbpVenta.TabIndex = 1;
            tbpVenta.Text = "Ventas";
            tbpVenta.Click += tbpVenta_Click;
            // 
            // gpbHistorialVentas
            // 
            gpbHistorialVentas.Controls.Add(dgvVentas);
            gpbHistorialVentas.Controls.Add(btnReporteVentas);
            gpbHistorialVentas.Controls.Add(btnCargarVentas);
            gpbHistorialVentas.Location = new Point(505, 15);
            gpbHistorialVentas.Name = "gpbHistorialVentas";
            gpbHistorialVentas.Size = new Size(686, 469);
            gpbHistorialVentas.TabIndex = 1;
            gpbHistorialVentas.TabStop = false;
            gpbHistorialVentas.Text = "Historial de ventas";
            // 
            // dgvVentas
            // 
            dgvVentas.BackgroundColor = Color.Azure;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(34, 78);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersWidth = 51;
            dgvVentas.Size = new Size(632, 362);
            dgvVentas.TabIndex = 2;
            // 
            // btnReporteVentas
            // 
            btnReporteVentas.BackColor = Color.DarkCyan;
            btnReporteVentas.ForeColor = SystemColors.ButtonHighlight;
            btnReporteVentas.Location = new Point(484, 26);
            btnReporteVentas.Name = "btnReporteVentas";
            btnReporteVentas.Size = new Size(148, 37);
            btnReporteVentas.TabIndex = 1;
            btnReporteVentas.Text = "Reportes de Ventas";
            btnReporteVentas.UseVisualStyleBackColor = false;
            btnReporteVentas.Click += btnReporteVentas_Click;
            // 
            // btnCargarVentas
            // 
            btnCargarVentas.BackColor = Color.DarkCyan;
            btnCargarVentas.ForeColor = SystemColors.ButtonHighlight;
            btnCargarVentas.Location = new Point(332, 26);
            btnCargarVentas.Name = "btnCargarVentas";
            btnCargarVentas.Size = new Size(130, 37);
            btnCargarVentas.TabIndex = 0;
            btnCargarVentas.Text = "Cargar Ventas ";
            btnCargarVentas.UseVisualStyleBackColor = false;
            btnCargarVentas.Click += btnCargarVentas_Click;
            // 
            // gpbRegistrarVenta
            // 
            gpbRegistrarVenta.BackColor = Color.Azure;
            gpbRegistrarVenta.Controls.Add(btnRegistrarVenta);
            gpbRegistrarVenta.Controls.Add(lblVentaTotal);
            gpbRegistrarVenta.Controls.Add(chkVentaReceta);
            gpbRegistrarVenta.Controls.Add(nudVentaCantidad);
            gpbRegistrarVenta.Controls.Add(cmbVentaMedicamento);
            gpbRegistrarVenta.Controls.Add(lblVentaCantidad);
            gpbRegistrarVenta.Controls.Add(lblVentaMed);
            gpbRegistrarVenta.Location = new Point(24, 15);
            gpbRegistrarVenta.Name = "gpbRegistrarVenta";
            gpbRegistrarVenta.Size = new Size(422, 357);
            gpbRegistrarVenta.TabIndex = 0;
            gpbRegistrarVenta.TabStop = false;
            gpbRegistrarVenta.Text = "Registrar Ventas";
            // 
            // btnRegistrarVenta
            // 
            btnRegistrarVenta.BackColor = Color.CadetBlue;
            btnRegistrarVenta.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarVenta.Location = new Point(16, 287);
            btnRegistrarVenta.Name = "btnRegistrarVenta";
            btnRegistrarVenta.Size = new Size(190, 53);
            btnRegistrarVenta.TabIndex = 7;
            btnRegistrarVenta.Text = "Registrar Venta";
            btnRegistrarVenta.UseVisualStyleBackColor = false;
            btnRegistrarVenta.Click += btnRegistrarVenta_Click;
            // 
            // lblVentaTotal
            // 
            lblVentaTotal.AutoSize = true;
            lblVentaTotal.Location = new Point(6, 241);
            lblVentaTotal.Name = "lblVentaTotal";
            lblVentaTotal.Size = new Size(167, 20);
            lblVentaTotal.TabIndex = 6;
            lblVentaTotal.Text = "Total a pagar: RD$ 0.00";
            // 
            // chkVentaReceta
            // 
            chkVentaReceta.AutoSize = true;
            chkVentaReceta.Location = new Point(6, 205);
            chkVentaReceta.Name = "chkVentaReceta";
            chkVentaReceta.Size = new Size(200, 24);
            chkVentaReceta.TabIndex = 5;
            chkVentaReceta.Text = "Receta médica verificada";
            chkVentaReceta.UseVisualStyleBackColor = true;
            // 
            // nudVentaCantidad
            // 
            nudVentaCantidad.Location = new Point(6, 152);
            nudVentaCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudVentaCantidad.Name = "nudVentaCantidad";
            nudVentaCantidad.Size = new Size(150, 27);
            nudVentaCantidad.TabIndex = 4;
            nudVentaCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudVentaCantidad.ValueChanged += nudVentaCantidad_ValueChanged;
            // 
            // cmbVentaMedicamento
            // 
            cmbVentaMedicamento.FormattingEnabled = true;
            cmbVentaMedicamento.Location = new Point(6, 78);
            cmbVentaMedicamento.Name = "cmbVentaMedicamento";
            cmbVentaMedicamento.Size = new Size(151, 28);
            cmbVentaMedicamento.TabIndex = 2;
            cmbVentaMedicamento.SelectedIndexChanged += cmbVentaMedicamento_SelectedIndexChanged;
            // 
            // lblVentaCantidad
            // 
            lblVentaCantidad.AutoSize = true;
            lblVentaCantidad.Location = new Point(6, 119);
            lblVentaCantidad.Name = "lblVentaCantidad";
            lblVentaCantidad.Size = new Size(74, 20);
            lblVentaCantidad.TabIndex = 1;
            lblVentaCantidad.Text = "Cantidad:";
            lblVentaCantidad.Click += lblVentaCantidad_Click;
            // 
            // lblVentaMed
            // 
            lblVentaMed.AutoSize = true;
            lblVentaMed.Location = new Point(6, 43);
            lblVentaMed.Name = "lblVentaMed";
            lblVentaMed.Size = new Size(107, 20);
            lblVentaMed.TabIndex = 0;
            lblVentaMed.Text = "Medicamento:";
            lblVentaMed.Click += lblVentaMed_Click;
            // 
            // tbpInventario
            // 
            tbpInventario.BackColor = Color.Azure;
            tbpInventario.Controls.Add(gpbListMedicamento);
            tbpInventario.Controls.Add(gpbNedicamentos);
            tbpInventario.Controls.Add(statusStrip1);
            tbpInventario.Location = new Point(4, 29);
            tbpInventario.Name = "tbpInventario";
            tbpInventario.Padding = new Padding(3);
            tbpInventario.Size = new Size(1235, 612);
            tbpInventario.TabIndex = 0;
            tbpInventario.Text = "Inventario";
            // 
            // gpbListMedicamento
            // 
            gpbListMedicamento.Controls.Add(dgvMedicamentos);
            gpbListMedicamento.Controls.Add(lblCargar);
            gpbListMedicamento.Controls.Add(txtBuscar);
            gpbListMedicamento.Controls.Add(lblBuscar);
            gpbListMedicamento.Location = new Point(613, 15);
            gpbListMedicamento.Name = "gpbListMedicamento";
            gpbListMedicamento.Size = new Size(527, 536);
            gpbListMedicamento.TabIndex = 2;
            gpbListMedicamento.TabStop = false;
            gpbListMedicamento.Text = "Listado de Medicamentos";
            // 
            // dgvMedicamentos
            // 
            dgvMedicamentos.BackgroundColor = Color.Azure;
            dgvMedicamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicamentos.Location = new Point(20, 87);
            dgvMedicamentos.Name = "dgvMedicamentos";
            dgvMedicamentos.RowHeadersWidth = 51;
            dgvMedicamentos.Size = new Size(471, 294);
            dgvMedicamentos.TabIndex = 3;
            dgvMedicamentos.CellContentClick += dgvMedicamentos_CellContentClick;
            // 
            // lblCargar
            // 
            lblCargar.BackColor = Color.DarkCyan;
            lblCargar.ForeColor = SystemColors.Control;
            lblCargar.Location = new Point(274, 32);
            lblCargar.Name = "lblCargar";
            lblCargar.Size = new Size(96, 41);
            lblCargar.TabIndex = 2;
            lblCargar.Text = "Cargar";
            lblCargar.UseVisualStyleBackColor = false;
            lblCargar.Click += lblCargar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(85, 39);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(163, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 42);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(59, 20);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // gpbNedicamentos
            // 
            gpbNedicamentos.Controls.Add(groupBox2);
            gpbNedicamentos.Controls.Add(btnMedReporte);
            gpbNedicamentos.Controls.Add(btnMedEliminar);
            gpbNedicamentos.Controls.Add(btnMedActualizar);
            gpbNedicamentos.Controls.Add(btnMedGuardar);
            gpbNedicamentos.Controls.Add(dtpMedVencimiento);
            gpbNedicamentos.Controls.Add(nudMedStock);
            gpbNedicamentos.Controls.Add(nudMedPrecio);
            gpbNedicamentos.Controls.Add(cmbMedCategoria);
            gpbNedicamentos.Controls.Add(txtMedNombre);
            gpbNedicamentos.Controls.Add(chkReceta);
            gpbNedicamentos.Controls.Add(lblFecha);
            gpbNedicamentos.Controls.Add(lblStock);
            gpbNedicamentos.Controls.Add(lblPrecio);
            gpbNedicamentos.Controls.Add(lblCategoria);
            gpbNedicamentos.Controls.Add(lblNombre);
            gpbNedicamentos.Location = new Point(10, 15);
            gpbNedicamentos.Name = "gpbNedicamentos";
            gpbNedicamentos.Size = new Size(459, 438);
            gpbNedicamentos.TabIndex = 1;
            gpbNedicamentos.TabStop = false;
            gpbNedicamentos.Text = "Datos del Medicamento";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(417, 23);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(8, 8);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // btnMedReporte
            // 
            btnMedReporte.BackColor = Color.Goldenrod;
            btnMedReporte.ForeColor = SystemColors.ButtonHighlight;
            btnMedReporte.Location = new Point(157, 379);
            btnMedReporte.Name = "btnMedReporte";
            btnMedReporte.Size = new Size(119, 41);
            btnMedReporte.TabIndex = 14;
            btnMedReporte.Text = "Reporte";
            btnMedReporte.UseVisualStyleBackColor = false;
            btnMedReporte.Click += btnMedReporte_Click;
            // 
            // btnMedEliminar
            // 
            btnMedEliminar.BackColor = Color.Brown;
            btnMedEliminar.ForeColor = SystemColors.ButtonHighlight;
            btnMedEliminar.Location = new Point(6, 379);
            btnMedEliminar.Name = "btnMedEliminar";
            btnMedEliminar.Size = new Size(114, 41);
            btnMedEliminar.TabIndex = 13;
            btnMedEliminar.Text = "Eliminar";
            btnMedEliminar.UseVisualStyleBackColor = false;
            btnMedEliminar.Click += btnMedEliminar_Click;
            // 
            // btnMedActualizar
            // 
            btnMedActualizar.BackColor = Color.LimeGreen;
            btnMedActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnMedActualizar.Location = new Point(157, 319);
            btnMedActualizar.Name = "btnMedActualizar";
            btnMedActualizar.Size = new Size(120, 43);
            btnMedActualizar.TabIndex = 12;
            btnMedActualizar.Text = "Actualizar";
            btnMedActualizar.UseVisualStyleBackColor = false;
            btnMedActualizar.Click += btnMedActualizar_Click;
            // 
            // btnMedGuardar
            // 
            btnMedGuardar.BackColor = Color.DodgerBlue;
            btnMedGuardar.ForeColor = SystemColors.ButtonHighlight;
            btnMedGuardar.Location = new Point(6, 319);
            btnMedGuardar.Name = "btnMedGuardar";
            btnMedGuardar.Size = new Size(114, 43);
            btnMedGuardar.TabIndex = 11;
            btnMedGuardar.Text = "Guardar ";
            btnMedGuardar.UseVisualStyleBackColor = false;
            btnMedGuardar.Click += btnMedGuardar_Click;
            // 
            // dtpMedVencimiento
            // 
            dtpMedVencimiento.Format = DateTimePickerFormat.Short;
            dtpMedVencimiento.Location = new Point(171, 219);
            dtpMedVencimiento.Name = "dtpMedVencimiento";
            dtpMedVencimiento.Size = new Size(130, 27);
            dtpMedVencimiento.TabIndex = 10;
            // 
            // nudMedStock
            // 
            nudMedStock.Location = new Point(127, 169);
            nudMedStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMedStock.Name = "nudMedStock";
            nudMedStock.Size = new Size(150, 27);
            nudMedStock.TabIndex = 9;
            // 
            // nudMedPrecio
            // 
            nudMedPrecio.DecimalPlaces = 2;
            nudMedPrecio.Location = new Point(126, 128);
            nudMedPrecio.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMedPrecio.Name = "nudMedPrecio";
            nudMedPrecio.Size = new Size(150, 27);
            nudMedPrecio.TabIndex = 8;
            // 
            // cmbMedCategoria
            // 
            cmbMedCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedCategoria.FormattingEnabled = true;
            cmbMedCategoria.Location = new Point(126, 84);
            cmbMedCategoria.Name = "cmbMedCategoria";
            cmbMedCategoria.Size = new Size(151, 28);
            cmbMedCategoria.TabIndex = 7;
            // 
            // txtMedNombre
            // 
            txtMedNombre.Location = new Point(126, 42);
            txtMedNombre.Name = "txtMedNombre";
            txtMedNombre.Size = new Size(125, 27);
            txtMedNombre.TabIndex = 6;
            // 
            // chkReceta
            // 
            chkReceta.AutoSize = true;
            chkReceta.Location = new Point(6, 265);
            chkReceta.Name = "chkReceta";
            chkReceta.Size = new Size(141, 24);
            chkReceta.TabIndex = 5;
            chkReceta.Text = "Requiere Receta";
            chkReceta.UseVisualStyleBackColor = true;
            chkReceta.CheckedChanged += chkReceta_CheckedChanged;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(6, 224);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(159, 20);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha de Vencimiento";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(6, 176);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(46, 20);
            lblStock.TabIndex = 3;
            lblStock.Text = "Stock";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(6, 130);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(56, 20);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(6, 87);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(79, 20);
            lblCategoria.TabIndex = 1;
            lblCategoria.Text = "Categoria:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(6, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblAlertaEstado });
            statusStrip1.Location = new Point(3, 583);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1229, 26);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblAlertaEstado
            // 
            lblAlertaEstado.Name = "lblAlertaEstado";
            lblAlertaEstado.Size = new Size(40, 20);
            lblAlertaEstado.Text = "Listo";
            // 
            // tbpMenu
            // 
            tbpMenu.Controls.Add(tbpInventario);
            tbpMenu.Controls.Add(tbpVenta);
            tbpMenu.Controls.Add(tbpUsuarios);
            tbpMenu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbpMenu.Location = new Point(-2, 0);
            tbpMenu.Name = "tbpMenu";
            tbpMenu.SelectedIndex = 0;
            tbpMenu.Size = new Size(1243, 645);
            tbpMenu.TabIndex = 0;
            tbpMenu.SelectedIndexChanged += tbpMenu_SelectedIndexChanged;
            // 
            // tbpUsuarios
            // 
            tbpUsuarios.BackColor = Color.Azure;
            tbpUsuarios.Controls.Add(dataGridView1);
            tbpUsuarios.Controls.Add(gpbDatosUsuario);
            tbpUsuarios.Location = new Point(4, 29);
            tbpUsuarios.Name = "tbpUsuarios";
            tbpUsuarios.Size = new Size(1235, 612);
            tbpUsuarios.TabIndex = 3;
            tbpUsuarios.Text = "Usuarios";
            tbpUsuarios.Click += tbpUsuarios_Click;
            // 
            // gpbDatosUsuario
            // 
            gpbDatosUsuario.Controls.Add(button3);
            gpbDatosUsuario.Controls.Add(button2);
            gpbDatosUsuario.Controls.Add(button1);
            gpbDatosUsuario.Controls.Add(comboBox1);
            gpbDatosUsuario.Controls.Add(textBox2);
            gpbDatosUsuario.Controls.Add(textBox1);
            gpbDatosUsuario.Controls.Add(label3);
            gpbDatosUsuario.Controls.Add(label2);
            gpbDatosUsuario.Controls.Add(label1);
            gpbDatosUsuario.Location = new Point(10, 26);
            gpbDatosUsuario.Name = "gpbDatosUsuario";
            gpbDatosUsuario.Size = new Size(392, 388);
            gpbDatosUsuario.TabIndex = 0;
            gpbDatosUsuario.TabStop = false;
            gpbDatosUsuario.Text = "Datos de Usuarios";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 55);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 126);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 197);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 2;
            label3.Text = "label3";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(89, 55);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(89, 126);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(89, 197);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(16, 264);
            button1.Name = "button1";
            button1.Size = new Size(94, 41);
            button1.TabIndex = 6;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(146, 264);
            button2.Name = "button2";
            button2.Size = new Size(94, 41);
            button2.TabIndex = 7;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(269, 264);
            button3.Name = "button3";
            button3.Size = new Size(101, 41);
            button3.TabIndex = 8;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Azure;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(495, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(483, 388);
            dataGridView1.TabIndex = 1;
            // 
            // Inventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 657);
            Controls.Add(tbpMenu);
            Name = "Inventario";
            Text = "FarmaciaBarrio";
            tbpVenta.ResumeLayout(false);
            gpbHistorialVentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            gpbRegistrarVenta.ResumeLayout(false);
            gpbRegistrarVenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudVentaCantidad).EndInit();
            tbpInventario.ResumeLayout(false);
            tbpInventario.PerformLayout();
            gpbListMedicamento.ResumeLayout(false);
            gpbListMedicamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            gpbNedicamentos.ResumeLayout(false);
            gpbNedicamentos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMedStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMedPrecio).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tbpMenu.ResumeLayout(false);
            tbpUsuarios.ResumeLayout(false);
            gpbDatosUsuario.ResumeLayout(false);
            gpbDatosUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabPage tbpUsuario;
        private TabPage tbpVenta;
        private TabPage tbpInventario;
        private GroupBox gpbListMedicamento;
        private DataGridView dgvMedicamentos;
        private Button lblCargar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private GroupBox gpbNedicamentos;
        private GroupBox groupBox2;
        private Button btnMedReporte;
        private Button btnMedEliminar;
        private Button btnMedActualizar;
        private Button btnMedGuardar;
        private DateTimePicker dtpMedVencimiento;
        private NumericUpDown nudMedStock;
        private NumericUpDown nudMedPrecio;
        private ComboBox cmbMedCategoria;
        private TextBox txtMedNombre;
        private CheckBox chkReceta;
        private Label lblFecha;
        private Label lblStock;
        private Label lblPrecio;
        private Label lblCategoria;
        private Label lblNombre;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblAlertaEstado;
        private TabControl tbpMenu;
        private GroupBox gpbRegistrarVenta;
        private Label lblVentaMed;
        private Label lblVentaCantidad;
        private ComboBox cmbVentaMedicamento;
        private NumericUpDown nudVentaCantidad;
        private CheckBox chkVentaReceta;
        private Button btnRegistrarVenta;
        private Label lblVentaTotal;
        private GroupBox gpbHistorialVentas;
        private Button btnCargarVentas;
        private DataGridView dgvVentas;
        private Button btnReporteVentas;
        private TabPage tbpUsuarios;
        private GroupBox gpbDatosUsuario;
        private DataGridView dataGridView1;
        private Button button3;
        private Button button2;
        private Button button1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}