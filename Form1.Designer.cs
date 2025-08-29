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
            panelHeader = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            pictureBoxLogo = new PictureBox();
            panelMain = new Panel();
            panelCards = new Panel();
            cardFacturas = new Panel();
            btnFacturas = new Button();
            lblFacturasDesc = new Label();
            lblFacturasIcon = new Label();
            cardProductos = new Panel();
            btnProductos = new Button();
            lblProductosDesc = new Label();
            lblProductosIcon = new Label();
            cardClientes = new Panel();
            btnClientes = new Button();
            lblClientesDesc = new Label();
            lblClientesIcon = new Label();
            panelFooter = new Panel();
            lblFooter = new Label();
            
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            panelMain.SuspendLayout();
            panelCards.SuspendLayout();
            cardFacturas.SuspendLayout();
            cardProductos.SuspendLayout();
            cardClientes.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(79, 172, 254);
            panelHeader.Controls.Add(pictureBoxLogo);
            panelHeader.Controls.Add(lblSubtitulo);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1200, 120);
            panelHeader.TabIndex = 0;
            
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.Transparent;
            pictureBoxLogo.Location = new Point(50, 25);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(70, 70);
            pictureBoxLogo.TabIndex = 2;
            pictureBoxLogo.TabStop = false;
            
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(140, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(420, 51);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestión";
            
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(230, 244, 255);
            lblSubtitulo.Location = new Point(140, 75);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(380, 25);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administra clientes, productos y facturación";
            
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(248, 250, 252);
            panelMain.Controls.Add(panelCards);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 120);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(50);
            panelMain.Size = new Size(1200, 580);
            panelMain.TabIndex = 1;
            
            // 
            // panelCards
            // 
            panelCards.Anchor = AnchorStyles.None;
            panelCards.BackColor = Color.Transparent;
            panelCards.Controls.Add(cardFacturas);
            panelCards.Controls.Add(cardProductos);
            panelCards.Controls.Add(cardClientes);
            panelCards.Location = new Point(150, 100);
            panelCards.Name = "panelCards";
            panelCards.Size = new Size(900, 380);
            panelCards.TabIndex = 0;
            
            // 
            // cardClientes
            // 
            cardClientes.BackColor = Color.White;
            cardClientes.Controls.Add(lblClientesIcon);
            cardClientes.Controls.Add(lblClientesDesc);
            cardClientes.Controls.Add(btnClientes);
            cardClientes.Cursor = Cursors.Hand;
            cardClientes.Location = new Point(50, 50);
            cardClientes.Name = "cardClientes";
            cardClientes.Size = new Size(250, 280);
            cardClientes.TabIndex = 0;
            cardClientes.Click += btnClientes_Click;
            
            // 
            // lblClientesIcon
            // 
            lblClientesIcon.Font = new Font("Segoe UI", 48F);
            lblClientesIcon.ForeColor = Color.FromArgb(79, 172, 254);
            lblClientesIcon.Location = new Point(0, 40);
            lblClientesIcon.Name = "lblClientesIcon";
            lblClientesIcon.Size = new Size(250, 80);
            lblClientesIcon.TabIndex = 0;
            lblClientesIcon.Text = "👥";
            lblClientesIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblClientesIcon.Click += btnClientes_Click;
            
            // 
            // lblClientesDesc
            // 
            lblClientesDesc.Font = new Font("Segoe UI", 11F);
            lblClientesDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblClientesDesc.Location = new Point(20, 130);
            lblClientesDesc.Name = "lblClientesDesc";
            lblClientesDesc.Size = new Size(210, 60);
            lblClientesDesc.TabIndex = 1;
            lblClientesDesc.Text = "Administra la información de tus clientes";
            lblClientesDesc.TextAlign = ContentAlignment.TopCenter;
            lblClientesDesc.Click += btnClientes_Click;
            
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(79, 172, 254);
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(40, 210);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(170, 45);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Gestionar Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            
            // 
            // cardProductos
            // 
            cardProductos.BackColor = Color.White;
            cardProductos.Controls.Add(lblProductosIcon);
            cardProductos.Controls.Add(lblProductosDesc);
            cardProductos.Controls.Add(btnProductos);
            cardProductos.Cursor = Cursors.Hand;
            cardProductos.Location = new Point(325, 50);
            cardProductos.Name = "cardProductos";
            cardProductos.Size = new Size(250, 280);
            cardProductos.TabIndex = 1;
            cardProductos.Click += btnProductos_Click;
            
            // 
            // lblProductosIcon
            // 
            lblProductosIcon.Font = new Font("Segoe UI", 48F);
            lblProductosIcon.ForeColor = Color.FromArgb(16, 185, 129);
            lblProductosIcon.Location = new Point(0, 40);
            lblProductosIcon.Name = "lblProductosIcon";
            lblProductosIcon.Size = new Size(250, 80);
            lblProductosIcon.TabIndex = 0;
            lblProductosIcon.Text = "📦";
            lblProductosIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblProductosIcon.Click += btnProductos_Click;
            
            // 
            // lblProductosDesc
            // 
            lblProductosDesc.Font = new Font("Segoe UI", 11F);
            lblProductosDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblProductosDesc.Location = new Point(20, 130);
            lblProductosDesc.Name = "lblProductosDesc";
            lblProductosDesc.Size = new Size(210, 60);
            lblProductosDesc.TabIndex = 1;
            lblProductosDesc.Text = "Controla tu inventario y productos";
            lblProductosDesc.TextAlign = ContentAlignment.TopCenter;
            lblProductosDesc.Click += btnProductos_Click;
            
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(16, 185, 129);
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(40, 210);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(170, 45);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Gestionar Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            
            // 
            // cardFacturas
            // 
            cardFacturas.BackColor = Color.White;
            cardFacturas.Controls.Add(lblFacturasIcon);
            cardFacturas.Controls.Add(lblFacturasDesc);
            cardFacturas.Controls.Add(btnFacturas);
            cardFacturas.Cursor = Cursors.Hand;
            cardFacturas.Location = new Point(600, 50);
            cardFacturas.Name = "cardFacturas";
            cardFacturas.Size = new Size(250, 280);
            cardFacturas.TabIndex = 2;
            cardFacturas.Click += btnFacturas_Click;
            
            // 
            // lblFacturasIcon
            // 
            lblFacturasIcon.Font = new Font("Segoe UI", 48F);
            lblFacturasIcon.ForeColor = Color.FromArgb(239, 68, 68);
            lblFacturasIcon.Location = new Point(0, 40);
            lblFacturasIcon.Name = "lblFacturasIcon";
            lblFacturasIcon.Size = new Size(250, 80);
            lblFacturasIcon.TabIndex = 0;
            lblFacturasIcon.Text = "🧾";
            lblFacturasIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblFacturasIcon.Click += btnFacturas_Click;
            
            // 
            // lblFacturasDesc
            // 
            lblFacturasDesc.Font = new Font("Segoe UI", 11F);
            lblFacturasDesc.ForeColor = Color.FromArgb(100, 116, 139);
            lblFacturasDesc.Location = new Point(20, 130);
            lblFacturasDesc.Name = "lblFacturasDesc";
            lblFacturasDesc.Size = new Size(210, 60);
            lblFacturasDesc.TabIndex = 1;
            lblFacturasDesc.Text = "Crea y administra tus facturas";
            lblFacturasDesc.TextAlign = ContentAlignment.TopCenter;
            lblFacturasDesc.Click += btnFacturas_Click;
            
            // 
            // btnFacturas
            // 
            btnFacturas.BackColor = Color.FromArgb(239, 68, 68);
            btnFacturas.FlatAppearance.BorderSize = 0;
            btnFacturas.FlatStyle = FlatStyle.Flat;
            btnFacturas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFacturas.ForeColor = Color.White;
            btnFacturas.Location = new Point(40, 210);
            btnFacturas.Name = "btnFacturas";
            btnFacturas.Size = new Size(170, 45);
            btnFacturas.TabIndex = 2;
            btnFacturas.Text = "Gestionar Facturas";
            btnFacturas.UseVisualStyleBackColor = false;
            btnFacturas.Click += btnFacturas_Click;
            
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(248, 250, 252);
            panelFooter.Controls.Add(lblFooter);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 670);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1200, 30);
            panelFooter.TabIndex = 2;
            
            // 
            // lblFooter
            // 
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.Font = new Font("Segoe UI", 8F);
            lblFooter.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooter.Location = new Point(0, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(1200, 30);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "Sistema de Gestión v1.0 - TP Programación II";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            panelMain.ResumeLayout(false);
            panelCards.ResumeLayout(false);
            cardFacturas.ResumeLayout(false);
            cardProductos.ResumeLayout(false);
            cardClientes.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private PictureBox pictureBoxLogo;
        private Panel panelMain;
        private Panel panelCards;
        private Panel cardClientes;
        private Panel cardProductos;
        private Panel cardFacturas;
        private Label lblClientesIcon;
        private Label lblClientesDesc;
        private Button btnClientes;
        private Label lblProductosIcon;
        private Label lblProductosDesc;
        private Button btnProductos;
        private Label lblFacturasIcon;
        private Label lblFacturasDesc;
        private Button btnFacturas;
        private Panel panelFooter;
        private Label lblFooter;
    }
}