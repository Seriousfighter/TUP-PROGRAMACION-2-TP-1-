using TP_1_PROGRAMACION_II.Forms;

namespace TP_1_PROGRAMACION_II
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión - TP Programación II";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            var formClientes = new ClientesForm();
            formClientes.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            var formProductos = new ProductosForm();
            formProductos.ShowDialog();
        }

        private void btnFacturas_Click(object sender, EventArgs e)
        {
            var formFacturas = new FacturasForm();
            formFacturas.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configuración inicial si es necesaria
        }
    }
}