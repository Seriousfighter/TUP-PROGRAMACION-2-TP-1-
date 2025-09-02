using TP_1_PROGRAMACION_II.Models;
/*
 totalmente incesceraio para esto tener interface. 
 */
namespace TP_1_PROGRAMACION_II.Services
{
    public interface IClienteService
    {
        List<Cliente> ObtenerTodos();
        Cliente? ObtenerPorId(int id);
        bool Crear(Cliente cliente);
        bool Actualizar(Cliente cliente);
        bool Eliminar(int id);
        List<Cliente> Buscar(string termino);
    }
}