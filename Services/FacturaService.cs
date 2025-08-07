using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class FacturaService
    {
        private static List<Factura> _facturas = new List<Factura>();
        private static int _nextId = 1;
        private readonly ProductoService _productoService;
        private readonly ClienteService _clienteService;

        public FacturaService()
        {
            _productoService = new ProductoService();
            _clienteService = new ClienteService();
        }

        static FacturaService()
        {
            // Datos de prueba - se crearán después de que existan clientes y productos
        }

        public List<Factura> ObtenerTodas()
        {
            // Cargar datos relacionados
            foreach (var factura in _facturas)
            {
                factura.Cliente = new ClienteService().ObtenerPorId(factura.ClienteId);
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Producto = new ProductoService().ObtenerPorId(detalle.ProductoId);
                }
            }
            return _facturas.ToList();
        }

        public Factura? ObtenerPorId(int id)
        {
            var factura = _facturas.FirstOrDefault(f => f.Id == id);
            if (factura != null)
            {
                factura.Cliente = _clienteService.ObtenerPorId(factura.ClienteId);
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Producto = _productoService.ObtenerPorId(detalle.ProductoId);
                }
            }
            return factura;
        }

        public bool Crear(Factura factura)
        {
            try
            {
                // Validar stock disponible
                foreach (var detalle in factura.Detalles)
                {
                    var producto = _productoService.ObtenerPorId(detalle.ProductoId);
                    if (producto == null || producto.Stock < detalle.Cantidad)
                    {
                        return false; // Stock insuficiente
                    }
                }

                // Asignar ID y agregar
                factura.Id = _nextId++;

                // Asignar IDs a los detalles
                int detalleId = 1;
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Id = detalleId++;
                    detalle.FacturaId = factura.Id;
                }

                _facturas.Add(factura);

                // Actualizar stock de productos
                foreach (var detalle in factura.Detalles)
                {
                    _productoService.ActualizarStock(detalle.ProductoId, detalle.Cantidad);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Actualizar(Factura factura)
        {
            try
            {
                var existente = _facturas.FirstOrDefault(f => f.Id == factura.Id);
                if (existente == null) return false;

                // Restaurar stock de la factura original
                foreach (var detalle in existente.Detalles)
                {
                    var producto = _productoService.ObtenerPorId(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                // Validar stock para la nueva configuración
                foreach (var detalle in factura.Detalles)
                {
                    var producto = _productoService.ObtenerPorId(detalle.ProductoId);
                    if (producto == null || producto.Stock < detalle.Cantidad)
                    {
                        // Restaurar stock si falla la validación
                        foreach (var detalleRestore in existente.Detalles)
                        {
                            _productoService.ActualizarStock(detalleRestore.ProductoId, detalleRestore.Cantidad);
                        }
                        return false;
                    }
                }

                // Actualizar factura
                existente.Fecha = factura.Fecha;
                existente.ClienteId = factura.ClienteId;
                existente.Estado = factura.Estado;
                existente.Detalles = factura.Detalles;

                // Asignar IDs a los nuevos detalles
                int detalleId = 1;
                foreach (var detalle in existente.Detalles)
                {
                    detalle.Id = detalleId++;
                    detalle.FacturaId = existente.Id;
                }

                // Actualizar stock con la nueva configuración
                foreach (var detalle in existente.Detalles)
                {
                    _productoService.ActualizarStock(detalle.ProductoId, detalle.Cantidad);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                var factura = _facturas.FirstOrDefault(f => f.Id == id);
                if (factura == null) return false;

                // Restaurar stock antes de eliminar
                foreach (var detalle in factura.Detalles)
                {
                    var producto = _productoService.ObtenerPorId(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                _facturas.Remove(factura);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CambiarEstado(int id, string nuevoEstado)
        {
            try
            {
                var factura = _facturas.FirstOrDefault(f => f.Id == id);
                if (factura == null) return false;

                factura.Estado = nuevoEstado;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Factura> BuscarPorCliente(int clienteId)
        {
            return _facturas.Where(f => f.ClienteId == clienteId).ToList();
        }

        public List<Factura> BuscarPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            return _facturas.Where(f => f.Fecha.Date >= fechaInicio.Date && f.Fecha.Date <= fechaFin.Date).ToList();
        }

        public List<Factura> BuscarPorEstado(string estado)
        {
            return _facturas.Where(f => f.Estado == estado).ToList();
        }

        public decimal CalcularTotalVentas(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var facturas = _facturas.AsQueryable();

            if (fechaInicio.HasValue)
                facturas = facturas.Where(f => f.Fecha.Date >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                facturas = facturas.Where(f => f.Fecha.Date <= fechaFin.Value.Date);

            return facturas.Where(f => f.Estado != "Cancelada").Sum(f => f.Total);
        }

        public Dictionary<string, int> ObtenerEstadisticasEstados()
        {
            return _facturas.GroupBy(f => f.Estado)
                          .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}