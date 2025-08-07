namespace TP_1_PROGRAMACION_II
{
    partial class Form1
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
            btnClientes = new Button();
            btnProductos = new Button();
            btnFacturas = new Button();
            lblTitulo = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(52, 152, 219);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(62, 38);
            btnClientes.Margin = new Padding(4);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(188, 62);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(46, 204, 113);
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(312, 38);
            btnProductos.Margin = new Padding(4);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(188, 62);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnFacturas
            // 
            btnFacturas.BackColor = Color.FromArgb(231, 76, 60);
            btnFacturas.FlatStyle = FlatStyle.Flat;
            btnFacturas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFacturas.ForeColor = Color.White;
            btnFacturas.Location = new Point(188, 125);
            btnFacturas.Margin = new Padding(4);
            btnFacturas.Name = "btnFacturas";
            btnFacturas.Size = new Size(188, 62);
            btnFacturas.TabIndex = 2;
            btnFacturas.Text = "Facturas";
            btnFacturas.UseVisualStyleBackColor = false;
            btnFacturas.Click += btnFacturas_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(185, 45);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(341, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestión";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnFacturas);
            panel1.Controls.Add(btnProductos);
            panel1.Controls.Add(btnClientes);
            panel1.Location = new Point(79, 149);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(562, 250);
            panel1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(730, 450);
            Controls.Add(panel1);
            Controls.Add(lblTitulo);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Sistema de Gestión";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnClientes;
        private Button btnProductos;
        private Button btnFacturas;
        private Label lblTitulo;
        private Panel panel1;
    }
}