using System;
using System.Collections.Generic;
using TP_1_PROGRAMACION_II.Models;
using TP_1_PROGRAMACION_II.Services;
using TP_1_PROGRAMACION_II.Helpers;
namespace TP_1_PROGRAMACION_II.Forms
{
    public partial class ClientesForm : Form
    {
        private readonly ClienteService _clienteService;
        private BindingSource _bindingSource;

        public ClientesForm()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            _bindingSource = new BindingSource();
            ConfigurarFormulario();
            CargarClientes();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Clientes";
            // ✅ USAR HELPER PARA TAMAÑO RESPONSIVO
            FormSizeHelper.ConfigurarFormularioListado(this);
            // ✅ USAR HELPER PARA TAMAÑO RESPONSIVO
            FormSizeHelper.ConfigurarFormularioListado(this);

            // Configurar DataGridView
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;

            // Configurar columnas del DataGridView
            ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60,
                ReadOnly = true
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                Width = 200
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                DataPropertyName = "Email",
                Width = 200
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono",
                DataPropertyName = "Telefono",
                Width = 120
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Direccion",
                HeaderText = "Dirección",
                DataPropertyName = "Direccion",
                Width = 250
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaCreacion",
                HeaderText = "Fecha Creación",
                DataPropertyName = "FechaCreacion",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
        }

        private void CargarClientes()
        {
            try
            {
                var clientes = _clienteService.ObtenerTodos();
                _bindingSource.DataSource = clientes;
                dgvClientes.DataSource = _bindingSource;
                lblTotal.Text = $"Total de clientes: {clientes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var formDetalle = new ClienteDetalleForm();
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var clienteSeleccionado = ObtenerClienteSeleccionado();
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un cliente para editar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var formDetalle = new ClienteDetalleForm(clienteSeleccionado);
            if (formDetalle.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var clienteSeleccionado = ObtenerClienteSeleccionado();
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un cliente para eliminar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el cliente '{clienteSeleccionado.Nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (_clienteService.Eliminar(clienteSeleccionado.Id))
                {
                    MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el cliente.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var termino = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(termino))
            {
                CargarClientes();
                return;
            }

            try
            {
                var clientesEncontrados = _clienteService.Buscar(termino);
                _bindingSource.DataSource = clientesEncontrados;
                lblTotal.Text = $"Clientes encontrados: {clientesEncontrados.Count}";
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
            CargarClientes();
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnBuscar_Click(sender, e);
            }
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, e);
            }
        }

        private Cliente? ObtenerClienteSeleccionado()
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                return dgvClientes.SelectedRows[0].DataBoundItem as Cliente;
            }
            return null;
        }

        private void ClientesForm_Load(object sender, EventArgs e)
        {
            txtBuscar.Focus();
        }
    }
}