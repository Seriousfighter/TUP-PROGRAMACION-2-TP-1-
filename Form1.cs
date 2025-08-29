using TP_1_PROGRAMACION_II.Forms;
using TP_1_PROGRAMACION_II.Helpers;
            
namespace TP_1_PROGRAMACION_II
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
            AplicarTema();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión - TP Programación II";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeHelper.Colors.Background;
        }

        private void AplicarTema()
        {
            // Aplicar tema a los controles existentes
            AplicarTemaFormulario();
        }

        private void AplicarTemaFormulario()
        {
            // ? USAR CONTROLES REALES DEL DESIGNER
            
            // Aplicar estilo al título principal
            ThemeHelper.ApplyLabelStyle(lblTitulo, LabelType.Title);
            lblTitulo.ForeColor = Color.White; // Ya está en blanco por el header azul
            
            // Aplicar estilo al subtítulo
            ThemeHelper.ApplyLabelStyle(lblSubtitulo, LabelType.Subtitle);
            lblSubtitulo.ForeColor = Color.FromArgb(230, 244, 255);
            
            // Aplicar tema a las tarjetas existentes
            AplicarTemaCards();
            
            // Aplicar estilo a los botones
            ThemeHelper.ApplyButtonStyle(btnClientes, ButtonType.Primary);
            ThemeHelper.ApplyButtonStyle(btnProductos, ButtonType.Success);
            ThemeHelper.ApplyButtonStyle(btnFacturas, ButtonType.Danger);
            
            // Configurar paneles principales
            ConfigurarPanelesPrincipales();
        }

        private void AplicarTemaCards()
        {
            // Aplicar efectos a las tarjetas
            ConfigurarTarjeta(cardClientes, ThemeHelper.Colors.Primary);
            ConfigurarTarjeta(cardProductos, ThemeHelper.Colors.Success);
            ConfigurarTarjeta(cardFacturas, ThemeHelper.Colors.Danger);
        }

        private void ConfigurarTarjeta(Panel card, Color colorTema)
        {
            // Configuración básica de la tarjeta
            card.BackColor = Color.White;
            card.Padding = new Padding(5);
            
            // Efecto hover sutil
            Color originalColor = card.BackColor;
            Color hoverColor = Color.FromArgb(10, colorTema.R, colorTema.G, colorTema.B);
            
            // Eventos mouse para efectos hover
            card.MouseEnter += (s, e) => {
                card.BackColor = hoverColor;
                card.Cursor = Cursors.Hand;
            };
            
            card.MouseLeave += (s, e) => {
                card.BackColor = originalColor;
            };
            
            // Aplicar el mismo efecto a todos los controles de la tarjeta
            AplicarHoverRecursivo(card, hoverColor, originalColor);
        }

        private void AplicarHoverRecursivo(Control parent, Color hoverColor, Color originalColor)
        {
            foreach (Control control in parent.Controls)
            {
                control.MouseEnter += (s, e) => {
                    parent.BackColor = hoverColor;
                    parent.Cursor = Cursors.Hand;
                };
                
                control.MouseLeave += (s, e) => {
                    parent.BackColor = originalColor;
                };
                
                // Aplicar recursivamente a controles hijos
                if (control.HasChildren)
                {
                    AplicarHoverRecursivo(control, hoverColor, originalColor);
                }
            }
        }

        private void ConfigurarPanelesPrincipales()
        {
            // Panel header ya está configurado en el Designer
            ThemeHelper.ApplyPanelStyle(panelHeader, PanelType.Header);
            
            // Panel principal
            ThemeHelper.ApplyPanelStyle(panelMain, PanelType.Background);
            
            // Panel de tarjetas
            ThemeHelper.ApplyPanelStyle(panelCards, PanelType.Background);
            panelCards.BackColor = Color.Transparent;
            
            // Footer
            ThemeHelper.ApplyPanelStyle(panelFooter, PanelType.Background);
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