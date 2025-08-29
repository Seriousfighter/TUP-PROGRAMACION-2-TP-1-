using Microsoft.EntityFrameworkCore;
using TP_1_PROGRAMACION_II.Data;

namespace TP_1_PROGRAMACION_II
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            // Inicializar base de datos
            InicializarBaseDatos();
            
            Application.Run(new Form1());
        }

        private static void InicializarBaseDatos()
        {
            try
            {
                using var context = new ApplicationDbContext();
                
                // Crear la base de datos si no existe
                context.Database.EnsureCreated();
                
                // Opcional: Aplicar migraciones si existen
                // context.Database.Migrate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la base de datos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}