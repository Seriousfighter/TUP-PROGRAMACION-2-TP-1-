namespace TP_1_PROGRAMACION_II.Forms
{
    partial class FacturaDetalleForm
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
            groupBox2 = new GroupBox();
            btnQuitarProducto = new Button();
            btnAgregarProducto = new Button();
            lblStockProducto = new Label();
            lblPrecioProducto = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cmbProducto = new ComboBox();
            lblProducto = new Label();
            groupBox1 = new GroupBox();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cmbCliente = new ComboBox();
            lblCliente = new Label();
            dgvDetalles = new DataGridView();
            panel3 = new Panel();
            lblTotal = new Label();
            panel4 = new Panel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            Emitir = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(231, 76, 60);
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1125, 75);
            panel1.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 19);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(233, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Nueva Factura";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 75);
            panel2.Margin = new Padding(4, 4, 4, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1125, 225);
            panel2.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnQuitarProducto);
            groupBox2.Controls.Add(btnAgregarProducto);
            groupBox2.Controls.Add(lblStockProducto);
            groupBox2.Controls.Add(lblPrecioProducto);
            groupBox2.Controls.Add(nudCantidad);
            groupBox2.Controls.Add(lblCantidad);
            groupBox2.Controls.Add(cmbProducto);
            groupBox2.Controls.Add(lblProducto);
            groupBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox2.Location = new Point(575, 25);
            groupBox2.Margin = new Padding(4, 4, 4, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 4, 4, 4);
            groupBox2.Size = new Size(525, 188);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Agregar Productos";
            // 
            // btnQuitarProducto
            // 
            btnQuitarProducto.BackColor = Color.FromArgb(231, 76, 60);
            btnQuitarProducto.FlatStyle = FlatStyle.Flat;
            btnQuitarProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuitarProducto.ForeColor = Color.White;
            btnQuitarProducto.Location = new Point(288, 131);
            btnQuitarProducto.Margin = new Padding(4, 4, 4, 4);
            btnQuitarProducto.Name = "btnQuitarProducto";
            btnQuitarProducto.Size = new Size(150, 38);
            btnQuitarProducto.TabIndex = 7;
            btnQuitarProducto.Text = "➖ Quitar";
            btnQuitarProducto.UseVisualStyleBackColor = false;
            btnQuitarProducto.Click += btnQuitarProducto_Click;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.BackColor = Color.FromArgb(46, 204, 113);
            btnAgregarProducto.FlatStyle = FlatStyle.Flat;
            btnAgregarProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregarProducto.ForeColor = Color.White;
            btnAgregarProducto.Location = new Point(125, 131);
            btnAgregarProducto.Margin = new Padding(4, 4, 4, 4);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(150, 38);
            btnAgregarProducto.TabIndex = 6;
            btnAgregarProducto.Text = "➕ Agregar";
            btnAgregarProducto.UseVisualStyleBackColor = false;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // lblStockProducto
            // 
            lblStockProducto.AutoSize = true;
            lblStockProducto.Font = new Font("Segoe UI", 9F);
            lblStockProducto.Location = new Point(400, 88);
            lblStockProducto.Margin = new Padding(4, 0, 4, 0);
            lblStockProducto.Name = "lblStockProducto";
            lblStockProducto.Size = new Size(74, 25);
            lblStockProducto.TabIndex = 5;
            lblStockProducto.Text = "Stock: 0";
            // 
            // lblPrecioProducto
            // 
            lblPrecioProducto.AutoSize = true;
            lblPrecioProducto.Font = new Font("Segoe UI", 9F);
            lblPrecioProducto.Location = new Point(250, 88);
            lblPrecioProducto.Margin = new Padding(4, 0, 4, 0);
            lblPrecioProducto.Name = "lblPrecioProducto";
            lblPrecioProducto.Size = new Size(113, 25);
            lblPrecioProducto.TabIndex = 4;
            lblPrecioProducto.Text = "Precio: $0.00";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F);
            nudCantidad.Location = new Point(125, 84);
            nudCantidad.Margin = new Padding(4, 4, 4, 4);
            nudCantidad.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 31);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.Location = new Point(19, 88);
            lblCantidad.Margin = new Padding(4, 0, 4, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(93, 25);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad:";
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.Font = new Font("Segoe UI", 9F);
            cmbProducto.Location = new Point(125, 34);
            cmbProducto.Margin = new Padding(4, 4, 4, 4);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(374, 33);
            cmbProducto.TabIndex = 1;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProducto.Location = new Point(19, 38);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(95, 25);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpFecha);
            groupBox1.Controls.Add(lblFecha);
            groupBox1.Controls.Add(cmbCliente);
            groupBox1.Controls.Add(lblCliente);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Location = new Point(25, 25);
            groupBox1.Margin = new Padding(4, 4, 4, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 4, 4, 4);
            groupBox1.Size = new Size(525, 150);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Información General";
            // 
            // dtpFecha
            // 
            dtpFecha.Font = new Font("Segoe UI", 9F);
            dtpFecha.Location = new Point(125, 90);
            dtpFecha.Margin = new Padding(4, 4, 4, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(249, 31);
            dtpFecha.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFecha.Location = new Point(25, 94);
            lblFecha.Margin = new Padding(4, 0, 4, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(66, 25);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Font = new Font("Segoe UI", 9F);
            cmbCliente.Location = new Point(125, 40);
            cmbCliente.Margin = new Padding(4, 4, 4, 4);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(374, 33);
            cmbCliente.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(25, 44);
            lblCliente.Margin = new Padding(4, 0, 4, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(84, 25);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:*";
            // 
            // dgvDetalles
            // 
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Dock = DockStyle.Fill;
            dgvDetalles.Location = new Point(0, 300);
            dgvDetalles.Margin = new Padding(4, 4, 4, 4);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.RowHeadersWidth = 51;
            dgvDetalles.Size = new Size(1125, 438);
            dgvDetalles.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(52, 73, 94);
            panel3.Controls.Add(lblTotal);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 738);
            panel3.Margin = new Padding(4, 4, 4, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1125, 62);
            panel3.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(25, 12);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(216, 45);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "TOTAL: $0.00";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(236, 240, 241);
            panel4.Controls.Add(Emitir);
            panel4.Controls.Add(btnCancelar);
            panel4.Controls.Add(btnGuardar);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 800);
            panel4.Margin = new Padding(4, 4, 4, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(1125, 75);
            panel4.TabIndex = 4;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(149, 165, 166);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(1012, 19);
            btnCancelar.Margin = new Padding(4, 4, 4, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(188, 44);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "❌ Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(231, 76, 60);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(812, 19);
            btnGuardar.Margin = new Padding(4, 4, 4, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(188, 44);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Emitir
            // 
            Emitir.BackColor = Color.FromArgb(46, 204, 113);
            Emitir.FlatStyle = FlatStyle.Flat;
            Emitir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Emitir.ForeColor = Color.White;
            Emitir.Location = new Point(612, 19);
            Emitir.Margin = new Padding(4);
            Emitir.Name = "Emitir";
            Emitir.Size = new Size(188, 44);
            Emitir.TabIndex = 2;
            Emitir.Text = "Emitir";
            Emitir.UseVisualStyleBackColor = false;
            Emitir.Click += Emitir_Click;
            // 
            // FacturaDetalleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 875);
            Controls.Add(dgvDetalles);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FacturaDetalleForm";
            Text = "Detalle de Factura";
            Load += FacturaDetalleForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panel1;
        private Label lblTitulo;
        private Panel panel2;
        private GroupBox groupBox1;
        private DateTimePicker dtpFecha;
        private Label lblFecha;
        private ComboBox cmbCliente;
        private Label lblCliente;
        private GroupBox groupBox2;
        private Button btnQuitarProducto;
        private Button btnAgregarProducto;
        private Label lblStockProducto;
        private Label lblPrecioProducto;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private ComboBox cmbProducto;
        private Label lblProducto;
        private DataGridView dgvDetalles;
        private Panel panel3;
        private Label lblTotal;
        private Panel panel4;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button Emitir;
    }
}