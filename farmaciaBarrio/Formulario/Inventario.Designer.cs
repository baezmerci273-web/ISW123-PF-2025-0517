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
            tbpUsuario = new TabPage();
            tbpVenta = new TabPage();
            tbpInventario = new TabPage();
            statusStrip1 = new StatusStrip();
            lblAlertaEstado = new ToolStripStatusLabel();
            gpbNedicamentos = new GroupBox();
            lblNombre = new Label();
            lblCategoria = new Label();
            lblPrecio = new Label();
            lblStock = new Label();
            lblFecha = new Label();
            chkReceta = new CheckBox();
            txtMedNombre = new TextBox();
            cmbMedCategoria = new ComboBox();
            nudMedPrecio = new NumericUpDown();
            nudMedStock = new NumericUpDown();
            dtpMedVencimiento = new DateTimePicker();
            btnMedGuardar = new Button();
            btnMedActualizar = new Button();
            btnMedEliminar = new Button();
            btnMedReporte = new Button();
            groupBox2 = new GroupBox();
            gpbListMedicamento = new GroupBox();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblCargar = new Button();
            dgvMedicamentos = new DataGridView();
            tbpMenu = new TabControl();
            groupBox1 = new GroupBox();
            tbpVenta.SuspendLayout();
            tbpInventario.SuspendLayout();
            statusStrip1.SuspendLayout();
            gpbNedicamentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMedPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMedStock).BeginInit();
            gpbListMedicamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            tbpMenu.SuspendLayout();
            SuspendLayout();
            // 
            // tbpUsuario
            // 
            tbpUsuario.Location = new Point(4, 29);
            tbpUsuario.Name = "tbpUsuario";
            tbpUsuario.Padding = new Padding(3);
            tbpUsuario.Size = new Size(1235, 612);
            tbpUsuario.TabIndex = 2;
            tbpUsuario.Text = "Usuario";
            tbpUsuario.UseVisualStyleBackColor = true;
            // 
            // tbpVenta
            // 
            tbpVenta.Controls.Add(groupBox1);
            tbpVenta.Location = new Point(4, 29);
            tbpVenta.Name = "tbpVenta";
            tbpVenta.Padding = new Padding(3);
            tbpVenta.Size = new Size(1235, 612);
            tbpVenta.TabIndex = 1;
            tbpVenta.Text = "Ventas";
            tbpVenta.UseVisualStyleBackColor = true;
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
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(6, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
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
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(6, 130);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(56, 20);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio:";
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
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(6, 224);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(159, 20);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha de Vencimiento";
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
            // txtMedNombre
            // 
            txtMedNombre.Location = new Point(126, 42);
            txtMedNombre.Name = "txtMedNombre";
            txtMedNombre.Size = new Size(125, 27);
            txtMedNombre.TabIndex = 6;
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
            // nudMedPrecio
            // 
            nudMedPrecio.DecimalPlaces = 2;
            nudMedPrecio.Location = new Point(126, 128);
            nudMedPrecio.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMedPrecio.Name = "nudMedPrecio";
            nudMedPrecio.Size = new Size(150, 27);
            nudMedPrecio.TabIndex = 8;
            // 
            // nudMedStock
            // 
            nudMedStock.Location = new Point(127, 169);
            nudMedStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMedStock.Name = "nudMedStock";
            nudMedStock.Size = new Size(150, 27);
            nudMedStock.TabIndex = 9;
            // 
            // dtpMedVencimiento
            // 
            dtpMedVencimiento.Format = DateTimePickerFormat.Short;
            dtpMedVencimiento.Location = new Point(171, 219);
            dtpMedVencimiento.Name = "dtpMedVencimiento";
            dtpMedVencimiento.Size = new Size(130, 27);
            dtpMedVencimiento.TabIndex = 10;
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
            // groupBox2
            // 
            groupBox2.Location = new Point(417, 23);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(8, 8);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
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
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 42);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(59, 20);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(85, 39);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(163, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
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
            // tbpMenu
            // 
            tbpMenu.Controls.Add(tbpInventario);
            tbpMenu.Controls.Add(tbpVenta);
            tbpMenu.Controls.Add(tbpUsuario);
            tbpMenu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbpMenu.Location = new Point(-2, 0);
            tbpMenu.Name = "tbpMenu";
            tbpMenu.SelectedIndex = 0;
            tbpMenu.Size = new Size(1243, 645);
            tbpMenu.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(24, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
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
            tbpInventario.ResumeLayout(false);
            tbpInventario.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            gpbNedicamentos.ResumeLayout(false);
            gpbNedicamentos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMedPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMedStock).EndInit();
            gpbListMedicamento.ResumeLayout(false);
            gpbListMedicamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            tbpMenu.ResumeLayout(false);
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
        private GroupBox groupBox1;
    }
}