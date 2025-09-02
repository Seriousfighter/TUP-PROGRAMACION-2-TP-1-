using TP_1_PROGRAMACION_II.Helpers;
using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;

namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class FacturasForm : Form
    {
        private readonly FacturaService _facturaService;
        private readonly ClienteService _clienteService;
        private BindingSource _bindingSource;

        public FacturasForm()
        {
            InitializeComponent();
            _facturaService = new FacturaService();
            _clienteService = new ClienteService();
            _bindingSource = new BindingSource();
            ConfigurarFormulario();
            CargarFacturas();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Facturas";
            FormSizeHelper.ConfigurarFormularioListado(this);


            // Resto de configuración...
            dgvFacturas.AutoGenerateColumns = false;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.MultiSelect = false;
            dgvFacturas.ReadOnly = true;
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;

            // Configurar fechas
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;

            // Configurar columnas del DataGridView
            ConfigurarColumnas();
            CargarEstados();
        }

        private void ConfigurarColumnas()
        {
            dgvFacturas.Columns.Clear();

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "# Factura",
                DataPropertyName = "Id",
                Width = 80,
                ReadOnly = true
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cliente",
                HeaderText = "Cliente",
                DataPropertyName = "NombreCliente",
                Width = 200
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "Total",
                DataPropertyName = "Total",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "$#,##0.00",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Width = 120
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CantidadItems",
                HeaderText = "Items",
                DataPropertyName = "CantidadItems",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("-- Todos los estados --");
            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("Pagada");
            cmbEstado.Items.Add("Enviada");
            cmbEstado.Items.Add("Entregada");
            cmbEstado.Items.Add("Cancelada");
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarFacturas()
        {
            try
            {
                var facturas = _facturaService.ObtenerTodas();

                var facturasConDatos = facturas.Select(f => new
                {
                    f.Id,
                    f.Fecha,
                    NombreCliente = f.Cliente?.Nombre ?? "Cliente no encontrado",
                    f.Total,
                    f.Estado,
                    CantidadItems = f.Detalles.Sum(d => d.Cantidad)
                }).ToList();

                _bindingSource.DataSource = facturasConDatos;
                dgvFacturas.DataSource = _bindingSource;

                ActualizarResumen(facturas);
                ColorearFilasPorEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar facturas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarResumen(List<Factura> facturas)
        {
            var totalVentas = facturas.Where(f => f.Estado != "Cancelada").Sum(f => f.Total);
            var cantidadFacturas = facturas.Count;
            var facturasHoy = facturas.Count(f => f.Fecha.Date == DateTime.Today);

            lblTotalFacturas.Text = $"Total facturas: {cantidadFacturas}";
            lblTotalVentas.Text = $"Total ventas:$ {totalVentas}";
            lblFacturasHoy.Text = $"Facturas hoy: {facturasHoy}";

            // Estadísticas por estado
            var stats = facturas.GroupBy(f => f.Estado).ToDictionary(g => g.Key, g => g.Count());
            lblPendientes.Text = $"Pendientes: {stats.GetValueOrDefault("Pendiente", 0)}";
            lblPagadas.Text = $"Pagadas: {stats.GetValueOrDefault("Pagada", 0)}";
        }

        private void ColorearFilasPorEstado()
        {
            foreach (DataGridViewRow row in dgvFacturas.Rows)
            {
                if (row.DataBoundItem != null)
                {
                    dynamic item = row.DataBoundItem;
                    string estado = item.Estado;

                    switch (estado)
                    {
                        case "Pendiente":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220); // Amarillo claro
                            break;
                        case "Pagada":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235); // Verde claro
                            break;
                        case "Cancelada":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235); // Rojo claro
                            break;
                        default:
                            row.DefaultCellStyle.BackColor = Color.White;
                            break;
                    }
                }
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            var formDetalle = new FacturaDetalleForm();
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarFacturas();
            }
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            var facturaSeleccionada = ObtenerFacturaSeleccionada();
            if (facturaSeleccionada == null)
            {
                MessageBox.Show("Por favor, seleccione una factura para ver.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var formDetalle = new FacturaDetalleForm(facturaSeleccionada, true); // Modo solo lectura
            formDetalle.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var facturaSeleccionada = ObtenerFacturaSeleccionada();
            if (facturaSeleccionada == null)
            {
                MessageBox.Show("Por favor, seleccione una factura para editar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (facturaSeleccionada.Estado == "Entregada" || facturaSeleccionada.Estado == "Cancelada")
            {
                MessageBox.Show("No se puede editar una factura entregada o cancelada.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var formDetalle = new FacturaDetalleForm(facturaSeleccionada);
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarFacturas();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var facturaSeleccionada = ObtenerFacturaSeleccionada();
            if (facturaSeleccionada == null)
            {
                MessageBox.Show("Por favor, seleccione una factura para eliminar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (facturaSeleccionada.Estado != "Pendiente")
            {
                MessageBox.Show("Solo se pueden eliminar facturas pendientes.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la Factura #{facturaSeleccionada.Id}?\n\nEsta acción restaurará el stock de los productos.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (_facturaService.Eliminar(facturaSeleccionada.Id))
                {
                    MessageBox.Show("Factura eliminada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarFacturas();
                }
                else
                {
                    MessageBox.Show("Error al eliminar la factura.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarFacturas();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
            CargarFacturas();
        }

        private void FiltrarFacturas()
        {
            try
            {
                var facturas = _facturaService.ObtenerTodas();

                // Filtrar por fechas
                facturas = facturas.Where(f => f.Fecha.Date >= dtpFechaInicio.Value.Date &&
                                              f.Fecha.Date <= dtpFechaFin.Value.Date).ToList();

                // Filtrar por estado
                if (cmbEstado.SelectedIndex > 0)
                {
                    var estadoSeleccionado = cmbEstado.SelectedItem.ToString();
                    facturas = facturas.Where(f => f.Estado == estadoSeleccionado).ToList();
                }

                var facturasConDatos = facturas.Select(f => new
                {
                    f.Id,
                    f.Fecha,
                    NombreCliente = f.Cliente?.Nombre ?? "Cliente no encontrado",
                    f.Total,
                    f.Estado,
                    CantidadItems = f.Detalles.Sum(d => d.Cantidad)
                }).ToList();

                _bindingSource.DataSource = facturasConDatos;
                ActualizarResumen(facturas);
                ColorearFilasPorEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar facturas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFacturas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnVer_Click(sender, e);
            }
        }

        private Factura? ObtenerFacturaSeleccionada()
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                dynamic item = dgvFacturas.SelectedRows[0].DataBoundItem;
                int id = item.Id;
                return _facturaService.ObtenerPorId(id);
            }
            return null;
        }

        private void FacturasForm_Load(object sender, EventArgs e)
        {
            // Configuración inicial
        }

      
    }
}