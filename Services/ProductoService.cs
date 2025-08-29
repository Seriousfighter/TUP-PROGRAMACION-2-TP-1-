using Microsoft.EntityFrameworkCore;
using TP_1_PROGRAMACION_II.Data;
using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class ProductoService
    {
        public List<Producto> ObtenerTodos()
        {
            using var context = new ApplicationDbContext();
            return context.Productos
                .Where(p => p.Activo)
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public Producto? ObtenerPorId(int id)
        {
            using var context = new ApplicationDbContext();
            return context.Productos
                .FirstOrDefault(p => p.Id == id && p.Activo);
        }

        public bool Crear(Producto producto)
        {
            try
            {
                using var context = new ApplicationDbContext();
                
                // Verificar nombre único
                if (context.Productos.Any(p => p.Nombre == producto.Nombre && p.Activo))
                {
                    return false; // Nombre ya existe
                }

                producto.FechaCreacion = DateTime.Now;
                producto.Activo = true;
                
                context.Productos.Add(producto);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Actualizar(Producto producto)
        {
            try
            {
                using var context = new ApplicationDbContext();
                
                var existente = context.Productos.Find(producto.Id);
                if (existente == null || !existente.Activo) return false;

                // Verificar nombre único (excluyendo el producto actual)
                if (context.Productos.Any(p => p.Nombre == producto.Nombre && p.Id != producto.Id && p.Activo))
                {
                    return false; // Nombre ya existe
                }

                // Actualizar propiedades
                existente.Nombre = producto.Nombre;
                existente.Descripcion = producto.Descripcion;
                existente.Precio = producto.Precio;
                existente.Stock = producto.Stock;
                existente.Categoria = producto.Categoria;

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
                
                var producto = context.Productos.Find(id);
                if (producto == null) return false;

                // Verificar si tiene facturas asociadas
                var tieneFacturas = context.FacturaDetalles.Any(fd => fd.ProductoId == id);
                if (tieneFacturas)
                {
                    // Eliminación lógica si tiene facturas
                    producto.Activo = false;
                }
                else
                {
                    // Eliminación física si no tiene facturas
                    context.Productos.Remove(producto);
                }

                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ActualizarStock(int productoId, int cantidad)
        {
            try
            {
                using var context = new ApplicationDbContext();
                
                var producto = context.Productos.Find(productoId);
                if (producto == null || !producto.Activo || producto.Stock < cantidad) 
                    return false;

                producto.Stock -= cantidad;
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}