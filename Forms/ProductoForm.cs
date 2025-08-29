using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;

namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class ProductosForm : Form
    {
        private readonly ProductoService _productoService;
        private BindingSource _bindingSource;

        public ProductosForm()
        {
            InitializeComponent();
            _productoService = new ProductoService();
            _bindingSource = new BindingSource();
            ConfigurarFormulario();
            CargarProductos();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Productos";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);

            // Configurar DataGridView
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;

            // Configurar columnas del DataGridView
            ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            dgvProductos.Columns.Clear();

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60,
                ReadOnly = true
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                Width = 200
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Descripción",
                DataPropertyName = "Descripcion",
                Width = 250
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Precio",
                HeaderText = "Precio",
                DataPropertyName = "Precio",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                HeaderText = "Stock",
                DataPropertyName = "Stock",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categoria",
                HeaderText = "Categoría",
                DataPropertyName = "Categoria",
                Width = 150
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaCreacion",
                HeaderText = "Fecha Creación",
                DataPropertyName = "FechaCreacion",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            // Columna para mostrar estado del stock visualmente
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EstadoStock",
                HeaderText = "Estado",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoService.ObtenerTodos();

                // Agregar estado del stock
                var productosConEstado = productos.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.Categoria,
                    p.FechaCreacion,
                    EstadoStock = p.Stock <= 5 ? "⚠️ BAJO" : p.Stock <= 10 ? "⚡ MEDIO" : "✅ OK"
                }).ToList();

                _bindingSource.DataSource = productosConEstado;
                dgvProductos.DataSource = _bindingSource;

                lblTotal.Text = $"Total de productos: {productos.Count}";
                ActualizarContadores(productos);

                // Colorear filas según stock
                ColorearFilasPorStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContadores(List<Producto> productos)
        {
            var stockBajo = productos.Count(p => p.Stock <= 5);
            var stockMedio = productos.Count(p => p.Stock > 5 && p.Stock <= 10);
            var stockOk = productos.Count(p => p.Stock > 10);

            lblStockBajo.Text = $"Stock Bajo (≤5): {stockBajo}";
            lblStockMedio.Text = $"Stock Medio (6-10): {stockMedio}";
            lblStockOk.Text = $"Stock OK (>10): {stockOk}";
        }

        private void ColorearFilasPorStock()
        {
            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                if (row.DataBoundItem != null)
                {
                    dynamic item = row.DataBoundItem;
                    int stock = item.Stock;

                    if (stock <= 5)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235); // Rojo claro
                    else if (stock <= 10)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220); // Amarillo claro
                    else
                        row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235); // Verde claro
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var formDetalle = new ProductoDetalleForm();
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var productoSeleccionado = ObtenerProductoSeleccionado();
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un producto para editar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var formDetalle = new ProductoDetalleForm(productoSeleccionado);
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var productoSeleccionado = ObtenerProductoSeleccionado();
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un producto para eliminar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el producto '{productoSeleccionado.Nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (_productoService.Eliminar(productoSeleccionado.Id))
                {
                    MessageBox.Show("Producto eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el producto.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var termino = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(termino))
            {
                CargarProductos();
                return;
            }

            try
            {
                var productos = _productoService.ObtenerTodos();
                var productosEncontrados = productos.Where(p =>
                    p.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    p.Descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    p.Categoria.Contains(termino, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var productosConEstado = productosEncontrados.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Precio,
                    p.Stock,
                    p.Categoria,
                    p.FechaCreacion,
                    EstadoStock = p.Stock <= 5 ? "⚠️ BAJO" : p.Stock <= 10 ? "⚡ MEDIO" : "✅ OK"
                }).ToList();

                _bindingSource.DataSource = productosConEstado;
                lblTotal.Text = $"Productos encontrados: {productosEncontrados.Count}";
                ActualizarContadores(productosEncontrados);
                ColorearFilasPorStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbCategoria.SelectedIndex = 0;
            CargarProductos();
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedIndex <= 0) return;

            var categoriaSeleccionada = cmbCategoria.SelectedItem.ToString();
            var productos = _productoService.ObtenerTodos();
            var productosFiltrados = productos.Where(p => p.Categoria == categoriaSeleccionada).ToList();

            var productosConEstado = productosFiltrados.Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Descripcion,
                p.Precio,
                p.Stock,
                p.Categoria,
                p.FechaCreacion,
                EstadoStock = p.Stock <= 5 ? "⚠️ BAJO" : p.Stock <= 10 ? "⚡ MEDIO" : "✅ OK"
            }).ToList();

            _bindingSource.DataSource = productosConEstado;
            lblTotal.Text = $"Productos en '{categoriaSeleccionada}': {productosFiltrados.Count}";
            ActualizarContadores(productosFiltrados);
            ColorearFilasPorStock();
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnBuscar_Click(sender, e);
            }
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }

        private Producto? ObtenerProductoSeleccionado()
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                dynamic item = dgvProductos.SelectedRows[0].DataBoundItem;
                int id = item.Id;
                return _productoService.ObtenerPorId(id);
            }
            return null;
        }

        private void ProductosForm_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            txtBuscar.Focus();
            CargarProductos();
        }

        private void CargarCategorias()
        {
            var productos = _productoService.ObtenerTodos();
            var categorias = productos.Select(p => p.Categoria).Distinct().OrderBy(c => c).ToList();

            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("-- Todas las categorías --");
            foreach (var categoria in categorias)
            {
                cmbCategoria.Items.Add(categoria);
            }
            cmbCategoria.SelectedIndex = 0;
        }

        private void etiqueta1_Click(object sender, EventArgs e)
        {

        }

        private void etiqueta2_Click(object sender, EventArgs e)
        {

        }
    }
}