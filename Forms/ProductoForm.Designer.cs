namespace TP_1_PROGRAMACION_II.Forms
{
    partial class ProductosForm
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
            cmbCategoria = new ComboBox();
            lblCategoria = new Label();
            btnLimpiar = new Button();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            panel3 = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnNuevo = new Button();
            dgvProductos = new DataGridView();
            panel4 = new Panel();
            lblStockOk = new Label();
            lblStockMedio = new Label();
            lblStockBajo = new Label();
            lblTotal = new Label();
            button1 = new Button();
            etiqueta1 = new Label();
            etiqueta2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(46, 204, 113);
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1500, 75);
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
            lblTitulo.Size = new Size(342, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Productos";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(cmbCategoria);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(txtBuscar);
            panel2.Controls.Add(lblBuscar);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 75);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1500, 62);
            panel2.TabIndex = 1;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 10F);
            cmbCategoria.Location = new Point(938, 15);
            cmbCategoria.Margin = new Padding(4);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(249, 36);
            cmbCategoria.TabIndex = 5;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 10F);
            lblCategoria.Location = new Point(812, 19);
            lblCategoria.Margin = new Padding(4, 0, 4, 0);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(101, 28);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(675, 15);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 38);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(46, 204, 113);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(562, 15);
            btnBuscar.Margin = new Padding(4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 38);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(112, 15);
            txtBuscar.Margin = new Padding(4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por nombre, descripción o categoría...";
            txtBuscar.Size = new Size(436, 34);
            txtBuscar.TabIndex = 1;
            txtBuscar.KeyPress += txtBuscar_KeyPress;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.Location = new Point(25, 19);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(72, 28);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.WhiteSmoke;
            panel3.Controls.Add(etiqueta2);
            panel3.Controls.Add(etiqueta1);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(btnEliminar);
            panel3.Controls.Add(btnEditar);
            panel3.Controls.Add(btnNuevo);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 137);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1500, 75);
            panel3.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(231, 76, 60);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(350, 19);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 44);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(243, 156, 18);
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(188, 19);
            btnEditar.Margin = new Padding(4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(150, 44);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "✏️ Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(46, 204, 113);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(25, 19);
            btnNuevo.Margin = new Padding(4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(150, 44);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "➕ Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.Location = new Point(0, 212);
            dgvProductos.Margin = new Padding(4);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(1500, 600);
            dgvProductos.TabIndex = 3;
            dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(236, 240, 241);
            panel4.Controls.Add(lblStockOk);
            panel4.Controls.Add(lblStockMedio);
            panel4.Controls.Add(lblStockBajo);
            panel4.Controls.Add(lblTotal);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 812);
            panel4.Margin = new Padding(4);
            panel4.Name = "panel4";
            panel4.Size = new Size(1500, 38);
            panel4.TabIndex = 4;
            // 
            // lblStockOk
            // 
            lblStockOk.AutoSize = true;
            lblStockOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockOk.ForeColor = Color.FromArgb(46, 204, 113);
            lblStockOk.Location = new Point(900, 10);
            lblStockOk.Margin = new Padding(4, 0, 4, 0);
            lblStockOk.Name = "lblStockOk";
            lblStockOk.Size = new Size(162, 25);
            lblStockOk.TabIndex = 3;
            lblStockOk.Text = "Stock OK (>10): 0";
            // 
            // lblStockMedio
            // 
            lblStockMedio.AutoSize = true;
            lblStockMedio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockMedio.ForeColor = Color.FromArgb(243, 156, 18);
            lblStockMedio.Location = new Point(625, 10);
            lblStockMedio.Margin = new Padding(4, 0, 4, 0);
            lblStockMedio.Name = "lblStockMedio";
            lblStockMedio.Size = new Size(194, 25);
            lblStockMedio.TabIndex = 2;
            lblStockMedio.Text = "Stock Medio (6-10): 0";
            // 
            // lblStockBajo
            // 
            lblStockBajo.AutoSize = true;
            lblStockBajo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockBajo.ForeColor = Color.FromArgb(231, 76, 60);
            lblStockBajo.Location = new Point(375, 10);
            lblStockBajo.Margin = new Padding(4, 0, 4, 0);
            lblStockBajo.Name = "lblStockBajo";
            lblStockBajo.Size = new Size(164, 25);
            lblStockBajo.TabIndex = 1;
            lblStockBajo.Text = "Stock Bajo (≤5): 0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(25, 10);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(191, 25);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total de productos: 0";
            // 
            // button1
            // 
            button1.Location = new Point(807, 22);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 3;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // etiqueta1
            // 
            etiqueta1.AutoSize = true;
            etiqueta1.Location = new Point(992, 28);
            etiqueta1.Name = "etiqueta1";
            etiqueta1.Size = new Size(92, 25);
            etiqueta1.TabIndex = 4;
            etiqueta1.Text = "contenido";
            etiqueta1.Click += etiqueta1_Click;
            // 
            // etiqueta2
            // 
            etiqueta2.AutoSize = true;
            etiqueta2.Location = new Point(1170, 30);
            etiqueta2.Name = "etiqueta2";
            etiqueta2.Size = new Size(59, 25);
            etiqueta2.TabIndex = 5;
            etiqueta2.Text = "label1";
            etiqueta2.Click += etiqueta2_Click;
            // 
            // ProductosForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 850);
            Controls.Add(dgvProductos);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "ProductosForm";
            Text = "Gestión de Productos";
            Load += ProductosForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panel1;
        private Label lblTitulo;
        private Panel panel2;
        private ComboBox cmbCategoria;
        private Label lblCategoria;
        private Button btnLimpiar;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private Panel panel3;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnNuevo;
        private DataGridView dgvProductos;
        private Panel panel4;
        private Label lblStockOk;
        private Label lblStockMedio;
        private Label lblStockBajo;
        private Label lblTotal;
        private Button button1;
        private Label etiqueta1;
        private Label etiqueta2;
    }
}