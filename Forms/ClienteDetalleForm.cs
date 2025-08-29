using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;
using TP_1_PROGRAMACION_II.Helpers;
namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class ClienteDetalleForm : Form
    {
        private readonly ClienteService _clienteService;
        private Cliente? _clienteActual;
        private bool _esEdicion;

        public ClienteDetalleForm()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            _esEdicion = false;
            ConfigurarFormulario();
        }

        public ClienteDetalleForm(Cliente cliente) : this()
        {
            _clienteActual = cliente;
            _esEdicion = true;
            CargarDatosCliente();
        }

        private void ConfigurarFormulario()
        {
            this.Text = _esEdicion ? "Editar Cliente" : "Nuevo Cliente";
            
            // ✅ USAR HELPER: Una línea configura todo
            FormSizeHelper.ConfigurarFormularioDetalle(this);
            
            // Resto de configuración...
            txtNombre.Leave += ValidarCampo;
            txtEmail.Leave += ValidarCampo;
            txtTelefono.Leave += ValidarCampo;
            txtDireccion.Leave += ValidarCampo;
            txtNombre.Focus();
        }

        private void CargarDatosCliente()
        {
            if (_clienteActual == null) return;

            txtNombre.Text = _clienteActual.Nombre;
            txtEmail.Text = _clienteActual.Email;
            txtTelefono.Text = _clienteActual.Telefono;
            txtDireccion.Text = _clienteActual.Direccion;

            lblTitulo.Text = $"Editar Cliente - {_clienteActual.Nombre}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                var cliente = CrearClienteDesdeFormulario();
                bool resultado;

                if (_esEdicion)
                {
                    cliente.Id = _clienteActual!.Id;
                    resultado = _clienteService.Actualizar(cliente);
                }
                else
                {
                    resultado = _clienteService.Crear(cliente);
                }

                if (resultado)
                {
                    MessageBox.Show(
                        _esEdicion ? "Cliente actualizado correctamente." : "Cliente creado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar el cliente. Intente nuevamente.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error inesperado: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (HayCambiosPendientes())
            {
                var resultado = MessageBox.Show(
                    "Hay cambios sin guardar. ¿Está seguro de que desea salir?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.No) return;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarFormulario()
        {
            var errores = new List<string>();

            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                errores.Add("El nombre es obligatorio.");
            else if (txtNombre.Text.Trim().Length < 2)
                errores.Add("El nombre debe tener al menos 2 caracteres.");

            // Validar email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
                errores.Add("El email es obligatorio.");
            else if (!EsEmailValido(txtEmail.Text))
                errores.Add("El formato del email no es válido.");

            // Validar teléfono
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                errores.Add("El teléfono es obligatorio.");
            else if (txtTelefono.Text.Trim().Length < 8)
                errores.Add("El teléfono debe tener al menos 8 caracteres.");

            // Validar dirección
            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
                errores.Add("La dirección es obligatoria.");

            // Verificar email duplicado
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                var emailExistente = _clienteService.ObtenerTodos()
                    .Any(c => c.Email.Equals(txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                             && (!_esEdicion || c.Id != _clienteActual!.Id));

                if (emailExistente)
                    errores.Add("Ya existe un cliente con este email.");
            }

            if (errores.Count > 0)
            {
                MessageBox.Show(
                    $"Por favor, corrija los siguientes errores:\n\n{string.Join("\n", errores)}",
                    "Errores de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private Cliente CrearClienteDesdeFormulario()
        {
            return new Cliente
            {
                Nombre = txtNombre.Text.Trim(),
                Email = txtEmail.Text.Trim().ToLower(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };
        }

        private bool HayCambiosPendientes()
        {
            if (!_esEdicion)
            {
                return !string.IsNullOrWhiteSpace(txtNombre.Text) ||
                       !string.IsNullOrWhiteSpace(txtEmail.Text) ||
                       !string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                       !string.IsNullOrWhiteSpace(txtDireccion.Text);
            }

            return _clienteActual != null &&
                   (txtNombre.Text.Trim() != _clienteActual.Nombre ||
                    txtEmail.Text.Trim() != _clienteActual.Email ||
                    txtTelefono.Text.Trim() != _clienteActual.Telefono ||
                    txtDireccion.Text.Trim() != _clienteActual.Direccion);
        }

        private void ValidarCampo(object? sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Limpiar estilo de error previo
                textBox.BackColor = Color.White;

                // Validaciones específicas por campo
                switch (textBox.Name)
                {
                    case "txtNombre":
                        if (string.IsNullOrWhiteSpace(textBox.Text) || textBox.Text.Trim().Length < 2)
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                    case "txtEmail":
                        if (string.IsNullOrWhiteSpace(textBox.Text) || !EsEmailValido(textBox.Text))
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                    case "txtTelefono":
                        if (string.IsNullOrWhiteSpace(textBox.Text) || textBox.Text.Trim().Length < 8)
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                    case "txtDireccion":
                        if (string.IsNullOrWhiteSpace(textBox.Text))
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                }
            }
        }

        private void ClienteDetalleForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Atajos de teclado
            if (e.KeyCode == Keys.Escape)
            {
                btnCancelar_Click(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                btnGuardar_Click(sender, e);
                e.Handled = true;
            }
        }

        private void ClienteDetalleForm_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            txtNombre.Focus();
        }
    }
}