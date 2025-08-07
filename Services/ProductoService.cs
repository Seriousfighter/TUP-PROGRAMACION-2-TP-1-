using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class ProductoService
    {
        private static List<Producto> _productos = new List<Producto>();
        private static int _nextId = 1;

        static ProductoService()
        {
            // Datos de prueba
            _productos.AddRange(new[]
            {
                new Producto { Id = _nextId++, Nombre = "Laptop HP", Descripcion = "Laptop HP Core i5", Precio = 800000, Stock = 10, Categoria = "Electrónicos" },
                new Producto { Id = _nextId++, Nombre = "Mouse Logitech", Descripcion = "Mouse inalámbrico", Precio = 25000, Stock = 50, Categoria = "Accesorios" }
            });
        }

        public List<Producto> ObtenerTodos() => _productos.Where(p => p.Activo).ToList();
        public Producto? ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id && p.Activo);

        public bool Crear(Producto producto)
        {
            try
            {
                producto.Id = _nextId++;
                _productos.Add(producto);
                return true;
            }
            catch { return false; }
        }

        public bool Actualizar(Producto producto)
        {
            try
            {
                var existente = _productos.FirstOrDefault(p => p.Id == producto.Id);
                if (existente == null) return false;

                existente.Nombre = producto.Nombre;
                existente.Descripcion = producto.Descripcion;
                existente.Precio = producto.Precio;
                existente.Stock = producto.Stock;
                existente.Categoria = producto.Categoria;
                return true;
            }
            catch { return false; }
        }

        public bool Eliminar(int id)
        {
            try
            {
                var producto = _productos.FirstOrDefault(p => p.Id == id);
                if (producto == null) return false;
                producto.Activo = false;
                return true;
            }
            catch { return false; }
        }

        public bool ActualizarStock(int productoId, int cantidad)
        {
            var producto = ObtenerPorId(productoId);
            if (producto == null || producto.Stock < cantidad) return false;

            producto.Stock -= cantidad;
            return true;
        }
    }
}