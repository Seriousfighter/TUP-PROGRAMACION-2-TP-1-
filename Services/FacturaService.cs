using Microsoft.EntityFrameworkCore;
using TP_1_PROGRAMACION_II.Data;
using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class FacturaService
    {
        public List<Factura> ObtenerTodas()
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(f => f.Fecha)
                .ToList();
        }

        public Factura? ObtenerPorId(int id)
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefault(f => f.Id == id);
        }

        public bool Crear(Factura factura)
        {
            try
            {
                using var context = new ApplicationDbContext();

                System.Diagnostics.Debug.WriteLine($"=== INICIO CREAR FACTURA ===");
                System.Diagnostics.Debug.WriteLine($"ClienteId: {factura.ClienteId}");
                System.Diagnostics.Debug.WriteLine($"Cantidad de detalles: {factura.Detalles.Count}");

                // IMPORTANTE: Verificar que el cliente existe y limpiar la referencia
                var clienteExiste = context.Clientes.Any(c => c.Id == factura.ClienteId);
                if (!clienteExiste)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: Cliente con Id {factura.ClienteId} no existe");
                    return false;
                }

                // CRUCIAL: Limpiar la referencia al cliente para evitar que EF intente agregarlo
                factura.Cliente = null;

                // Cargar productos UNA SOLA VEZ y mantener referencia
                var productosDict = new Dictionary<int, Producto>();
                foreach (var detalle in factura.Detalles)
                {
                    System.Diagnostics.Debug.WriteLine($"Procesando detalle - ProductoId: {detalle.ProductoId}, Cantidad: {detalle.Cantidad}");

                    if (!productosDict.ContainsKey(detalle.ProductoId))
                    {
                        var producto = context.Productos.Find(detalle.ProductoId);
                        if (producto != null)
                        {
                            productosDict[detalle.ProductoId] = producto;
                            System.Diagnostics.Debug.WriteLine($"Producto encontrado - Id: {producto.Id}, Nombre: {producto.Nombre}, Stock: {producto.Stock}, Activo: {producto.Activo}");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"ERROR: Producto con Id {detalle.ProductoId} NO ENCONTRADO");
                        }
                    }
                }

                // Validar stock disponible
                foreach (var detalle in factura.Detalles)
                {
                    if (!productosDict.TryGetValue(detalle.ProductoId, out var producto) ||
                        !producto.Activo ||
                        producto.Stock < detalle.Cantidad)
                    {
                        System.Diagnostics.Debug.WriteLine($"ERROR: Stock insuficiente para producto {detalle.ProductoId}");
                        return false;
                    }
                }

                System.Diagnostics.Debug.WriteLine("✓ Todas las validaciones de stock pasaron");

                // Actualizar stock usando las mismas instancias rastreadas
                foreach (var detalle in factura.Detalles)
                {
                    if (productosDict.TryGetValue(detalle.ProductoId, out var producto))
                    {
                        var stockAnterior = producto.Stock;
                        producto.Stock -= detalle.Cantidad;
                        System.Diagnostics.Debug.WriteLine($"Stock actualizado para producto {producto.Id}: {stockAnterior} -> {producto.Stock}");
                    }
                }

                // IMPORTANTE: Limpiar referencias a productos en los detalles
                // para evitar conflictos de rastreo
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Producto = null;
                }

                System.Diagnostics.Debug.WriteLine("Intentando guardar factura...");

                // Agregar la factura (solo con ClienteId, sin objeto Cliente)
                context.Facturas.Add(factura);
                context.SaveChanges();

                System.Diagnostics.Debug.WriteLine("✓ Factura guardada exitosamente");
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR DbUpdateException: {dbEx.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerException: {dbEx.InnerException?.Message}");

                // Revisar todos los errores de entidad
                if (dbEx.Entries != null)
                {
                    foreach (var entry in dbEx.Entries)
                    {
                        System.Diagnostics.Debug.WriteLine($"Entidad problemática: {entry.Entity.GetType().Name}");
                        System.Diagnostics.Debug.WriteLine($"Estado: {entry.State}");
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en Crear factura: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public bool Actualizar(Factura factura)
        {
            try
            {
                using var context = new ApplicationDbContext();

                var existente = context.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefault(f => f.Id == factura.Id);

                if (existente == null) return false;

                // Verificar que el cliente existe
                var clienteExiste = context.Clientes.Any(c => c.Id == factura.ClienteId);
                if (!clienteExiste)
                {
                    return false;
                }

                // Limpiar referencia al cliente
                factura.Cliente = null;

                // Cargar productos UNA SOLA VEZ
                var productosDict = new Dictionary<int, Producto>();
                var todosLosProductoIds = existente.Detalles.Select(d => d.ProductoId)
                    .Union(factura.Detalles.Select(d => d.ProductoId))
                    .Distinct();

                foreach (var productoId in todosLosProductoIds)
                {
                    var producto = context.Productos.Find(productoId);
                    if (producto != null)
                    {
                        productosDict[productoId] = producto;
                    }
                }

                // Restaurar stock de la factura original
                foreach (var detalle in existente.Detalles)
                {
                    if (productosDict.TryGetValue(detalle.ProductoId, out var producto))
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                // Validar stock para la nueva configuración
                foreach (var detalle in factura.Detalles)
                {
                    if (!productosDict.TryGetValue(detalle.ProductoId, out var producto) ||
                        !producto.Activo ||
                        producto.Stock < detalle.Cantidad)
                    {
                        // Restaurar stock si falla la validación
                        foreach (var detalleRestore in existente.Detalles)
                        {
                            if (productosDict.TryGetValue(detalleRestore.ProductoId, out var productoRestore))
                            {
                                productoRestore.Stock -= detalleRestore.Cantidad;
                            }
                        }
                        context.SaveChanges();
                        return false;
                    }
                }

                // Remover detalles existentes
                context.FacturaDetalles.RemoveRange(existente.Detalles);

                // Limpiar referencias a productos en los nuevos detalles
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Producto = null;
                }

                // Actualizar factura
                existente.Fecha = factura.Fecha;
                existente.ClienteId = factura.ClienteId;
                existente.Estado = factura.Estado;
                existente.Detalles = factura.Detalles;

                // Actualizar stock con la nueva configuración
                foreach (var detalle in factura.Detalles)
                {
                    if (productosDict.TryGetValue(detalle.ProductoId, out var producto))
                    {
                        producto.Stock -= detalle.Cantidad;
                    }
                }

                context.SaveChanges();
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
                using var context = new ApplicationDbContext();

                var factura = context.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefault(f => f.Id == id);

                if (factura == null) return false;

                // Cargar productos UNA SOLA VEZ
                var productosDict = new Dictionary<int, Producto>();
                foreach (var detalle in factura.Detalles)
                {
                    if (!productosDict.ContainsKey(detalle.ProductoId))
                    {
                        var producto = context.Productos.Find(detalle.ProductoId);
                        if (producto != null)
                        {
                            productosDict[detalle.ProductoId] = producto;
                        }
                    }
                }

                // Restaurar stock antes de eliminar
                foreach (var detalle in factura.Detalles)
                {
                    if (productosDict.TryGetValue(detalle.ProductoId, out var producto))
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                context.Facturas.Remove(factura);
                context.SaveChanges();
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
                using var context = new ApplicationDbContext();

                var factura = context.Facturas.Find(id);
                if (factura == null) return false;

                factura.Estado = nuevoEstado;
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Factura> BuscarPorCliente(int clienteId)
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(f => f.ClienteId == clienteId)
                .ToList();
        }

        public List<Factura> BuscarPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(f => f.Fecha.Date >= fechaInicio.Date && f.Fecha.Date <= fechaFin.Date)
                .ToList();
        }

        public List<Factura> BuscarPorEstado(string estado)
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(f => f.Estado == estado)
                .ToList();
        }

        public decimal CalcularTotalVentas(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            using var context = new ApplicationDbContext();
            var facturas = context.Facturas.AsQueryable();

            if (fechaInicio.HasValue)
                facturas = facturas.Where(f => f.Fecha.Date >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                facturas = facturas.Where(f => f.Fecha.Date <= fechaFin.Value.Date);

            return facturas
                .Include(f => f.Detalles)
                .Where(f => f.Estado != "Cancelada")
                .ToList()
                .Sum(f => f.Total);
        }

        public Dictionary<string, int> ObtenerEstadisticasEstados()
        {
            using var context = new ApplicationDbContext();
            return context.Facturas
                .GroupBy(f => f.Estado)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}