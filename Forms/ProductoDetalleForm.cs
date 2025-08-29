using TP_1_PROGRAMACION_II.Helpers;
using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;

namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class ProductoDetalleForm : Form
    {
        private readonly ProductoService _productoService;
        private Producto? _productoActual;
        private bool _esEdicion;

        public ProductoDetalleForm()
        {
            InitializeComponent();
            _productoService = new ProductoService();
            _esEdicion = false;
            ConfigurarFormulario();
        }

        public ProductoDetalleForm(Producto producto) : this()
        {
            _productoActual = producto;
            _esEdicion = true;
            CargarDatosProducto();
        }

        private void ConfigurarFormulario()
        {
            this.Text = _esEdicion ? "Editar Producto" : "Nuevo Producto";
            FormSizeHelper.ConfigurarFormularioDetalle(this);

            // Configurar validación en tiempo real
            txtNombre.Leave += ValidarCampo;
            txtDescripcion.Leave += ValidarCampo;
            txtPrecio.Leave += ValidarCampo;
            nudStock.Leave += ValidarCampo;
            cmbCategoria.Leave += ValidarCampo;

            // Configurar eventos para campos numéricos
            txtPrecio.KeyPress += TxtPrecio_KeyPress;

            // Cargar categorías predefinidas
            CargarCategorias();

            // Focus inicial
            txtNombre.Focus();
        }

        private void CargarCategorias()
        {
            var categorias = new[]
            {
                "Electrónicos",
                "Accesorios",
                "Computadoras",
                "Telefonía",
                "Audio y Video",
                "Gaming",
                "Oficina",
                "Hogar",
                "Deportes",
                "Otros"
            };

            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("-- Seleccionar categoría --");
            foreach (var categoria in categorias)
            {
                cmbCategoria.Items.Add(categoria);
            }
            cmbCategoria.SelectedIndex = 0;
        }

        private void CargarDatosProducto()
        {
            if (_productoActual == null) return;

            txtNombre.Text = _productoActual.Nombre;
            txtDescripcion.Text = _productoActual.Descripcion;
            txtPrecio.Text = _productoActual.Precio.ToString("F2");
            nudStock.Value = _productoActual.Stock;

            // Seleccionar categoría existente o agregar si no existe
            var categoriaIndex = cmbCategoria.Items.IndexOf(_productoActual.Categoria);
            if (categoriaIndex >= 0)
            {
                cmbCategoria.SelectedIndex = categoriaIndex;
            }
            else
            {
                cmbCategoria.Items.Add(_productoActual.Categoria);
                cmbCategoria.SelectedItem = _productoActual.Categoria;
            }

            lblTitulo.Text = $"Editar Producto - {_productoActual.Nombre}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                var producto = CrearProductoDesdeFormulario();
                bool resultado;

                if (_esEdicion)
                {
                    producto.Id = _productoActual!.Id;
                    resultado = _productoService.Actualizar(producto);
                }
                else
                {
                    resultado = _productoService.Crear(producto);
                }

                if (resultado)
                {
                    MessageBox.Show(
                        _esEdicion ? "Producto actualizado correctamente." : "Producto creado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar el producto. Intente nuevamente.",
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

            // Validar descripción
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                errores.Add("La descripción es obligatoria.");
            else if (txtDescripcion.Text.Trim().Length < 5)
                errores.Add("La descripción debe tener al menos 5 caracteres.");

            // Validar precio
            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                errores.Add("El precio es obligatorio.");
            else if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
                errores.Add("El precio debe ser un número mayor a 0.");

            // Validar stock
            if (nudStock.Value < 0)
                errores.Add("El stock no puede ser negativo.");

            // Validar categoría
            if (cmbCategoria.SelectedIndex <= 0)
                errores.Add("Debe seleccionar una categoría.");

            // Verificar nombre duplicado
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                var nombreExistente = _productoService.ObtenerTodos()
                    .Any(p => p.Nombre.Equals(txtNombre.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                             && (!_esEdicion || p.Id != _productoActual!.Id));

                if (nombreExistente)
                    errores.Add("Ya existe un producto con este nombre.");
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

        private Producto CrearProductoDesdeFormulario()
        {
            return new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = decimal.Parse(txtPrecio.Text),
                Stock = (int)nudStock.Value,
                Categoria = cmbCategoria.SelectedItem.ToString()!
            };
        }

        private bool HayCambiosPendientes()
        {
            if (!_esEdicion)
            {
                return !string.IsNullOrWhiteSpace(txtNombre.Text) ||
                       !string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                       !string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                       nudStock.Value > 0 ||
                       cmbCategoria.SelectedIndex > 0;
            }

            return _productoActual != null &&
                   (txtNombre.Text.Trim() != _productoActual.Nombre ||
                    txtDescripcion.Text.Trim() != _productoActual.Descripcion ||
                    txtPrecio.Text != _productoActual.Precio.ToString("F2") ||
                    nudStock.Value != _productoActual.Stock ||
                    cmbCategoria.SelectedItem?.ToString() != _productoActual.Categoria);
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
                    case "txtDescripcion":
                        if (string.IsNullOrWhiteSpace(textBox.Text) || textBox.Text.Trim().Length < 5)
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                    case "txtPrecio":
                        if (string.IsNullOrWhiteSpace(textBox.Text) ||
                            !decimal.TryParse(textBox.Text, out decimal precio) || precio <= 0)
                        {
                            textBox.BackColor = Color.LightPink;
                        }
                        break;
                }
            }
            else if (sender is NumericUpDown nud)
            {
                nud.BackColor = nud.Value < 0 ? Color.LightPink : Color.White;
            }
            else if (sender is ComboBox cmb)
            {
                cmb.BackColor = cmb.SelectedIndex <= 0 ? Color.LightPink : Color.White;
            }
        }

        private void TxtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Solo permitir un punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox)?.Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void ProductoDetalleForm_KeyDown(object sender, KeyEventArgs e)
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

        private void ProductoDetalleForm_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            txtNombre.Focus();
        }
    }
}