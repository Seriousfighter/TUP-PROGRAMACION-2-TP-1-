using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TP_1_PROGRAMACION_II.Data;
using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Services
{
    public class ClienteService //: IClienteService
    {
        public List<Cliente> ObtenerTodos()
        {
            using var context = new ApplicationDbContext();
            return context.Clientes
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToList();
        }

        public Cliente? ObtenerPorId(int id)
        {
            using var context = new ApplicationDbContext();
            return context.Clientes
                .FirstOrDefault(c => c.Id == id && c.Activo);
        }

        public bool Crear(Cliente cliente)
        {
            try
            {
                using var context = new ApplicationDbContext();
                
                // Verificar email único
                if (context.Clientes.Any(c => c.Email == cliente.Email && c.Activo))
                {
                    return false; // Email ya existe
                }

                cliente.FechaCreacion = DateTime.Now;
                cliente.Activo = true;
                
                context.Clientes.Add(cliente);
                context.SaveChanges();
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
                using var context = new ApplicationDbContext();
                
                var existente = context.Clientes.Find(cliente.Id);
                if (existente == null || !existente.Activo) return false;

                // Verificar email único (excluyendo el cliente actual)
                if (context.Clientes.Any(c => c.Email == cliente.Email && c.Id != cliente.Id && c.Activo))
                {
                    return false; // Email ya existe
                }

                // Actualizar propiedades
                existente.Nombre = cliente.Nombre;
                existente.Email = cliente.Email;
                existente.Telefono = cliente.Telefono;
                existente.Direccion = cliente.Direccion;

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
                
                var cliente = context.Clientes.Find(id);
                if (cliente == null) return false;

                // Verificar si tiene facturas asociadas
                var tieneFacturas = context.Facturas.Any(f => f.ClienteId == id);
                if (tieneFacturas)
                {
                    // Eliminación lógica si tiene facturas
                    cliente.Activo = false;
                }
                else
                {
                    // Eliminación física si no tiene facturas
                    context.Clientes.Remove(cliente);
                }

                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Cliente> Buscar(string termino)
        {
            using var context = new ApplicationDbContext();
            return context.Clientes
                .Where(c => c.Activo && 
                    (c.Nombre.Contains(termino) || c.Email.Contains(termino)))
                .OrderBy(c => c.Nombre)
                .ToList();
        }
    }
}
