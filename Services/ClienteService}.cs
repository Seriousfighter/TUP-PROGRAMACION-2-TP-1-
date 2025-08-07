using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class ClienteService : IClienteService
    {
        private static List<Cliente> _clientes = new List<Cliente>();
        private static int _nextId = 1;

        static ClienteService()
        {
            // Datos de prueba
            _clientes.AddRange(new[]
            {
                new Cliente { Id = _nextId++, Nombre = "Juan Pérez", Email = "juan@email.com", Telefono = "123-456-7890", Direccion = "Calle 123" },
                new Cliente { Id = _nextId++, Nombre = "María García", Email = "maria@email.com", Telefono = "098-765-4321", Direccion = "Avenida 456" }
            });
        }

        public List<Cliente> ObtenerTodos()
        {
            return _clientes.Where(c => c.Activo).ToList();
        }

        public Cliente? ObtenerPorId(int id)
        {
            return _clientes.FirstOrDefault(c => c.Id == id && c.Activo);
        }

        public bool Crear(Cliente cliente)
        {
            try
            {
                cliente.Id = _nextId++;
                cliente.FechaCreacion = DateTime.Now;
                _clientes.Add(cliente);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Actualizar(Cliente cliente)
        {
            try
            {
                var existente = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
                if (existente == null) return false;

                existente.Nombre = cliente.Nombre;
                existente.Email = cliente.Email;
                existente.Telefono = cliente.Telefono;
                existente.Direccion = cliente.Direccion;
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
                var cliente = _clientes.FirstOrDefault(c => c.Id == id);
                if (cliente == null) return false;

                cliente.Activo = false; // Eliminación lógica
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Cliente> Buscar(string termino)
        {
            return _clientes.Where(c => c.Activo &&
                (c.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                 c.Email.Contains(termino, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
    }
}