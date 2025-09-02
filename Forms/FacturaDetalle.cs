using TP_1_PROGRAMACION_II.Helpers;
using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;

namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class FacturaDetalleForm : Form
    {
        private readonly FacturaService _facturaService;
        private readonly ClienteService _clienteService;
        private readonly ProductoService _productoService;
        private Factura? _facturaActual;
        private bool _esEdicion;
        private bool _soloLectura;
        private BindingSource _bindingSourceDetalles;
        private List<FacturaDetalle> _detallesTemporales;

        public FacturaDetalleForm()
        {
            InitializeComponent();
            _facturaService = new FacturaService();
            _clienteService = new ClienteService();
            _productoService = new ProductoService();
            _esEdicion = false;
            _soloLectura = false;
            _bindingSourceDetalles = new BindingSource();
            _detallesTemporales = new List<FacturaDetalle>();
            ConfigurarFormulario();
        }

        public FacturaDetalleForm(Factura factura, bool soloLectura = false) : this()
        {
            _facturaActual = factura;
            _esEdicion = true;
            _soloLectura = soloLectura;
            CargarDatosFactura();
        }

        private void ConfigurarFormulario()
        {
            string titulo = _soloLectura ? "Ver Factura" : (_esEdicion ? "Editar Factura" : "Nueva Factura");
            this.Text = titulo;
            lblTitulo.Text = titulo;

            FormSizeHelper.ConfigurarFormularioFactura(this);

            // Configurar DataGridView de detalles
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;

            ConfigurarColumnasDetalles();
            CargarClientes();
            CargarProductos();

            if (_soloLectura)
            {
                HabilitarModoSoloLectura();
            }

            dtpFecha.Value = DateTime.Now;
            _bindingSourceDetalles.DataSource = _detallesTemporales;
            dgvDetalles.DataSource = _bindingSourceDetalles;

            ActualizarTotal();
        }

        private void ConfigurarColumnasDetalles()
        {
            dgvDetalles.Columns.Clear();

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductoNombre",
                HeaderText = "Producto",
                DataPropertyName = "ProductoNombre", // Ahora sí existe en FacturaDetalleView
                Width = 200,
                ReadOnly = true
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrecioUnitario",
                HeaderText = "Precio Unit.",
                DataPropertyName = "PrecioUnitario",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "$#,##0.00",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                },
                ReadOnly = true
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                ReadOnly = true
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Subtotal",
                HeaderText = "Subtotal",
                DataPropertyName = "Subtotal",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "$#,##0.00",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                },
                ReadOnly = true
            });
        }

        private void CargarClientes()
        {
            try
            {
                var clientes = _clienteService.ObtenerTodos();
                cmbCliente.Items.Clear();
                cmbCliente.Items.Add("-- Seleccionar cliente --");

                foreach (var cliente in clientes)
                {
                    cmbCliente.Items.Add(cliente);
                }
                cmbCliente.SelectedIndex = 0;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoService.ObtenerTodos().Where(p => p.Stock > 0).ToList();
                cmbProducto.Items.Clear();
                cmbProducto.Items.Add("-- Seleccionar producto --");

                foreach (var producto in productos)
                {
                    cmbProducto.Items.Add(producto);
                }
                cmbProducto.SelectedIndex = 0;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosFactura()
        {
            if (_facturaActual == null) return;

            dtpFecha.Value = _facturaActual.Fecha;

            // Seleccionar cliente
            for (int i = 1; i < cmbCliente.Items.Count; i++)
            {
                if (cmbCliente.Items[i] is Cliente cliente && cliente.Id == _facturaActual.ClienteId)
                {
                    cmbCliente.SelectedIndex = i;
                    break;
                }
            }

            // Cargar detalles
            _detallesTemporales.Clear();
            foreach (var detalle in _facturaActual.Detalles)
            {
                var detalleConNombre = new FacturaDetalle
                {
                    Id = detalle.Id,
                    ProductoId = detalle.ProductoId,
                    Producto = detalle.Producto,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = detalle.PrecioUnitario
                };
                _detallesTemporales.Add(detalleConNombre);
            }

            _bindingSourceDetalles.ResetBindings(false);
            ActualizarTotal();
        }

        private void HabilitarModoSoloLectura()
        {
            cmbCliente.Enabled = false;
            dtpFecha.Enabled = false;
            cmbProducto.Enabled = false;
            nudCantidad.Enabled = false;
            btnAgregarProducto.Enabled = false;
            btnQuitarProducto.Enabled = false;
            btnGuardar.Visible = false;
            btnCancelar.Text = "Cerrar";
        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedIndex > 0 && cmbProducto.SelectedItem is Producto producto)
            {
                lblPrecioProducto.Text = $"Precio: {producto.Precio}";
                lblStockProducto.Text = $"Stock: {producto.Stock}";
                nudCantidad.Maximum = producto.Stock;
                nudCantidad.Minimum = 1; // ✅ Asegurar que el mínimo es 1
                nudCantidad.Value = 1;
            }
            else
            {
                lblPrecioProducto.Text = "Precio: $0.00";
                lblStockProducto.Text = "Stock: 0";
                nudCantidad.Minimum = 0; // ✅ Establecer mínimo a 0 ANTES de cambiar máximo
                nudCantidad.Maximum = 0;
                nudCantidad.Value = 0;
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione un producto.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var producto = (Producto)cmbProducto.SelectedItem;

            // Verificar si ya existe el producto en los detalles
            var detalleExistente = _detallesTemporales.FirstOrDefault(d => d.ProductoId == producto.Id);
            if (detalleExistente != null)
            {
                var nuevaCantidad = detalleExistente.Cantidad + (int)nudCantidad.Value;
                if (nuevaCantidad > producto.Stock)
                {
                    MessageBox.Show($"No hay suficiente stock. Stock disponible: {producto.Stock}",
                        "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                detalleExistente.Cantidad = nuevaCantidad;
            }
            else
            {
                var nuevoDetalle = new FacturaDetalle
                {
                    ProductoId = producto.Id,
                    Producto = producto,
                    Cantidad = (int)nudCantidad.Value,
                    PrecioUnitario = producto.Precio
                };
                _detallesTemporales.Add(nuevoDetalle);
            }

            _bindingSourceDetalles.ResetBindings(false);
            ActualizarTotal();

            // Limpiar selección
            cmbProducto.SelectedIndex = 0;
            nudCantidad.Value = 0;
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para quitar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dgvDetalles.SelectedRows[0].DataBoundItem as FacturaDetalleView;
            if (item?.Detalle != null)
            {
                _detallesTemporales.Remove(item.Detalle);
                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            var total = _detallesTemporales.Sum(d => d.Subtotal);
            lblTotal.Text = $"TOTAL: $ {total}";

            // Crear lista con nombres de productos para el DataGridView
            var detallesConNombres = _detallesTemporales.Select(d => new FacturaDetalleView
            {
                ProductoNombre = d.Producto?.Nombre ?? "Producto no encontrado",
                PrecioUnitario = d.PrecioUnitario,
                Cantidad = d.Cantidad,
                Subtotal = d.Subtotal,
                Detalle = d
            }).ToList();

            _bindingSourceDetalles.DataSource = detallesConNombres;
            _bindingSourceDetalles.ResetBindings(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                var factura = CrearFacturaDesdeFormulario();
                bool resultado;

                if (_esEdicion)
                {
                    factura.Id = _facturaActual!.Id;
                    resultado = _facturaService.Actualizar(factura);
                }
                else
                {
                    resultado = _facturaService.Crear(factura);
                }

                if (resultado)
                {
                    MessageBox.Show(
                        _esEdicion ? "Factura actualizada correctamente." : "Factura creada correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar la factura. Verifique el stock disponible.",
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

        private bool ValidarFormulario()
        {
            if (cmbCliente.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione un cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_detallesTemporales.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Factura CrearFacturaDesdeFormulario()
        {
            var cliente = (Cliente)cmbCliente.SelectedItem;

            return new Factura
            {
                Fecha = dtpFecha.Value,
                ClienteId = cliente.Id,
                Cliente = cliente,
                Detalles = new List<FacturaDetalle>(_detallesTemporales),
                Estado = "Pendiente"
            };
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FacturaDetalleForm_Load(object sender, EventArgs e)
        {
            cmbCliente.Focus();
        }

        private void Emitir_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que haya datos para emitir
                if (_esEdicion && _facturaActual != null)
                {
                    // Emitir factura existente
                    EmitirFactura(_facturaActual);
                }
                else if (!_esEdicion && _detallesTemporales.Count > 0 && cmbCliente.SelectedIndex > 0)
                {
                    // Emitir factura temporal (sin guardar)
                    var facturaTemp = CrearFacturaDesdeFormulario();
                    EmitirFactura(facturaTemp);
                }
                else
                {
                    MessageBox.Show("No hay datos suficientes para emitir la factura.\nAsegúrese de seleccionar un cliente y agregar productos.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al emitir factura: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EmitirFactura(Factura factura)
        {
            //reemplazar por api en su momento
            var mensaje = new System.Text.StringBuilder();

            // Encabezado de la factura
            mensaje.AppendLine("==========================================");
            mensaje.AppendLine("               FACTURA");
            mensaje.AppendLine("==========================================");
            mensaje.AppendLine();

            // Información de la factura
            mensaje.AppendLine($"Factura N°: {(factura.Id > 0 ? factura.Id.ToString() : "BORRADOR")}");
            mensaje.AppendLine($"Fecha: {factura.Fecha:dd/MM/yyyy HH:mm}");
            mensaje.AppendLine($"Estado: {factura.Estado}");
            mensaje.AppendLine();

            // Información del cliente
            mensaje.AppendLine("CLIENTE:");
            mensaje.AppendLine($"  Nombre: {factura.Cliente?.Nombre ?? "Cliente no encontrado"}");
            if (factura.Cliente != null)
            {
                mensaje.AppendLine($"  Email: {factura.Cliente.Email}");
                mensaje.AppendLine($"  Teléfono: {factura.Cliente.Telefono}");
                mensaje.AppendLine($"  Dirección: {factura.Cliente.Direccion}");
            }
            mensaje.AppendLine();

            // Detalle de productos
            mensaje.AppendLine("DETALLE DE PRODUCTOS:");
            mensaje.AppendLine("------------------------------------------");
            mensaje.AppendLine("Producto                    Cant.  Precio Unit.    Subtotal");
            mensaje.AppendLine("------------------------------------------");

            foreach (var detalle in factura.Detalles)
            {
                var nombreProducto = detalle.Producto?.Nombre ?? "Producto no encontrado";
                // Limitar el nombre del producto a 25 caracteres para el formato
                if (nombreProducto.Length > 25)
                {
                    nombreProducto = nombreProducto.Substring(0, 22) + "...";
                }

                mensaje.AppendLine($"{nombreProducto,-25} {detalle.Cantidad,4}  {detalle.PrecioUnitario,12:C2}  {detalle.Subtotal,12:C2}");
            }

            mensaje.AppendLine("------------------------------------------");
            mensaje.AppendLine($"{"TOTAL:",37} {factura.Total,12:C2}");
            mensaje.AppendLine("==========================================");

            // Mostrar la factura en un MessageBox
            MessageBox.Show(mensaje.ToString(), "Factura Emitida",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       
    }

    // Clase auxiliar para mostrar nombres en el DataGridView
    public class FacturaDetalleView
    {
        public string ProductoNombre { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        public FacturaDetalle Detalle { get; set; } = null!;
    }
}