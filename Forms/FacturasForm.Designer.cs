namespace TP_1_PROGRAMACION_II.Forms
{
    partial class FacturasForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblTitulo = new Label();
            panel2 = new Panel();
            btnLimpiarFiltros = new Button();
            btnFiltrar = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            dtpFechaFin = new DateTimePicker();
            lblFechaFin = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblFechaInicio = new Label();
            panel3 = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnVer = new Button();
            btnNueva = new Button();
            dgvFacturas = new DataGridView();
            panel4 = new Panel();
            lblPagadas = new Label();
            lblPendientes = new Label();
            lblFacturasHoy = new Label();
            lblTotalVentas = new Label();
            lblTotalFacturas = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(231, 76, 60);
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1300, 60);
            panel1.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(235, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Facturas";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(btnLimpiarFiltros);
            panel2.Controls.Add(btnFiltrar);
            panel2.Controls.Add(cmbEstado);
            panel2.Controls.Add(lblEstado);
            panel2.Controls.Add(dtpFechaFin);
            panel2.Controls.Add(lblFechaFin);
            panel2.Controls.Add(dtpFechaInicio);
            panel2.Controls.Add(lblFechaInicio);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(1300, 60);
            panel2.TabIndex = 1;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Segoe UI", 10F);
            lblFechaInicio.Location = new Point(20, 20);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(107, 23);
            lblFechaInicio.TabIndex = 0;
            lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Font = new Font("Segoe UI", 9F);
            dtpFechaInicio.Location = new Point(130, 18);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(150, 27);
            dtpFechaInicio.TabIndex = 1;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Segoe UI", 10F);
            lblFechaFin.Location = new Point(300, 20);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(86, 23);
            lblFechaFin.TabIndex = 2;
            lblFechaFin.Text = "Fecha Fin:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Font = new Font("Segoe UI", 9F);
            dtpFechaFin.Location = new Point(390, 18);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(150, 27);
            dtpFechaFin.TabIndex = 3;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(560, 20);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(64, 23);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 9F);
            cmbEstado.Location = new Point(630, 18);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(150, 28);
            cmbEstado.TabIndex = 5;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(52, 152, 219);
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(800, 18);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(100, 30);
            btnFiltrar.TabIndex = 6;
            btnFiltrar.Text = "🔍 Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.BackColor = Color.FromArgb(149, 165, 166);
            btnLimpiarFiltros.FlatStyle = FlatStyle.Flat;
            btnLimpiarFiltros.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarFiltros.ForeColor = Color.White;
            btnLimpiarFiltros.Location = new Point(910, 18);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(100, 30);
            btnLimpiarFiltros.TabIndex = 7;
            btnLimpiarFiltros.Text = "🧹 Limpiar";
            btnLimpiarFiltros.UseVisualStyleBackColor = false;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.WhiteSmoke;
            panel3.Controls.Add(btnEliminar);
            panel3.Controls.Add(btnEditar);
            panel3.Controls.Add(btnVer);
            panel3.Controls.Add(btnNueva);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 120);
            panel3.Name = "panel3";
            panel3.Size = new Size(1300, 60);
            panel3.TabIndex = 2;
            // 
            // btnNueva
            // 
            btnNueva.BackColor = Color.FromArgb(231, 76, 60);
            btnNueva.FlatStyle = FlatStyle.Flat;
            btnNueva.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNueva.ForeColor = Color.White;
            btnNueva.Location = new Point(20, 15);
            btnNueva.Name = "btnNueva";
            btnNueva.Size = new Size(130, 35);
            btnNueva.TabIndex = 0;
            btnNueva.Text = "📄 Nueva";
            btnNueva.UseVisualStyleBackColor = false;
            btnNueva.Click += btnNueva_Click;
            // 
            // btnVer
            // 
            btnVer.BackColor = Color.FromArgb(52, 152, 219);
            btnVer.FlatStyle = FlatStyle.Flat;
            btnVer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnVer.ForeColor = Color.White;
            btnVer.Location = new Point(160, 15);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(130, 35);
            btnVer.TabIndex = 1;
            btnVer.Text = "👁️ Ver";
            btnVer.UseVisualStyleBackColor = false;
            btnVer.Click += btnVer_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(243, 156, 18);
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(300, 15);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(130, 35);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "✏️ Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(440, 15);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(130, 35);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvFacturas
            // 
            dgvFacturas.BackgroundColor = Color.White;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Dock = DockStyle.Fill;
            dgvFacturas.Location = new Point(0, 180);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.RowHeadersWidth = 51;
            dgvFacturas.Size = new Size(1300, 480);
            dgvFacturas.TabIndex = 3;
            dgvFacturas.CellDoubleClick += dgvFacturas_CellDoubleClick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(236, 240, 241);
            panel4.Controls.Add(lblPagadas);
            panel4.Controls.Add(lblPendientes);
            panel4.Controls.Add(lblFacturasHoy);
            panel4.Controls.Add(lblTotalVentas);
            panel4.Controls.Add(lblTotalFacturas);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 660);
            panel4.Name = "panel4";
            panel4.Size = new Size(1300, 40);
            panel4.TabIndex = 4;
            // 
            // lblTotalFacturas
            // 
            lblTotalFacturas.AutoSize = true;
            lblTotalFacturas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalFacturas.Location = new Point(20, 12);
            lblTotalFacturas.Name = "lblTotalFacturas";
            lblTotalFacturas.Size = new Size(138, 20);
            lblTotalFacturas.TabIndex = 0;
            lblTotalFacturas.Text = "Total facturas: 0";
            // 
            // lblTotalVentas
            // 
            lblTotalVentas.AutoSize = true;
            lblTotalVentas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalVentas.ForeColor = Color.FromArgb(46, 204, 113);
            lblTotalVentas.Location = new Point(200, 12);
            lblTotalVentas.Name = "lblTotalVentas";
            lblTotalVentas.Size = new Size(129, 20);
            lblTotalVentas.TabIndex = 1;
            lblTotalVentas.Text = "Total ventas: $0";
            // 
            // lblFacturasHoy
            // 
            lblFacturasHoy.AutoSize = true;
            lblFacturasHoy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFacturasHoy.ForeColor = Color.FromArgb(52, 152, 219);
            lblFacturasHoy.Location = new Point(400, 12);
            lblFacturasHoy.Name = "lblFacturasHoy";
            lblFacturasHoy.Size = new Size(118, 20);
            lblFacturasHoy.TabIndex = 2;
            lblFacturasHoy.Text = "Facturas hoy: 0";
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPendientes.ForeColor = Color.FromArgb(243, 156, 18);
            lblPendientes.Location = new Point(600, 12);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(104, 20);
            lblPendientes.TabIndex = 3;
            lblPendientes.Text = "Pendientes: 0";
            // 
            // lblPagadas
            // 
            lblPagadas.AutoSize = true;
            lblPagadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPagadas.ForeColor = Color.FromArgb(39, 174, 96);
            lblPagadas.Location = new Point(780, 12);
            lblPagadas.Name = "lblPagadas";
            lblPagadas.Size = new Size(84, 20);
            lblPagadas.TabIndex = 4;
            lblPagadas.Text = "Pagadas: 0";
            // 
            // FacturasForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 700);
            Controls.Add(dgvFacturas);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FacturasForm";
            Text = "Gestión de Facturas";
            Load += FacturasForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panel1;
        private Label lblTitulo;
        private Panel panel2;
        private Button btnLimpiarFiltros;
        private Button btnFiltrar;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private DateTimePicker dtpFechaFin;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaInicio;
        private Panel panel3;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnVer;
        private Button btnNueva;
        private DataGridView dgvFacturas;
        private Panel panel4;
        private Label lblPagadas;
        private Label lblPendientes;
        private Label lblFacturasHoy;
        private Label lblTotalVentas;
        private Label lblTotalFacturas;
    }
}