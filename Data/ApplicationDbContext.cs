using Microsoft.EntityFrameworkCore;
using TP_1_PROGRAMACION_II.Models;

namespace TP_1_PROGRAMACION_II.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<FacturaDetalle> FacturaDetalles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Crear base de datos en la carpeta de la aplicación
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SistemaGestion.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Telefono).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Direccion).IsRequired().HasMaxLength(200);
                entity.Property(c => c.FechaCreacion).HasDefaultValueSql("datetime('now')");
                entity.Property(c => c.Activo).HasDefaultValue(true);
                
                // Índice único para email
                entity.HasIndex(c => c.Email).IsUnique();
            });

            // Configurar Producto
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Descripcion).IsRequired().HasMaxLength(500);
                entity.Property(p => p.Precio).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Categoria).IsRequired().HasMaxLength(50);
                entity.Property(p => p.FechaCreacion).HasDefaultValueSql("datetime('now')");
                entity.Property(p => p.Activo).HasDefaultValue(true);
            });

            // Configurar Factura
            modelBuilder.Entity<Factura>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Fecha).HasDefaultValueSql("datetime('now')");
                entity.Property(f => f.Estado).IsRequired().HasMaxLength(20).HasDefaultValue("Pendiente");
                
                // Relación con Cliente
                entity.HasOne(f => f.Cliente)
                      .WithMany()
                      .HasForeignKey(f => f.ClienteId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Relación con FacturaDetalles
                entity.HasMany(f => f.Detalles)
                      .WithOne()
                      .HasForeignKey(fd => fd.FacturaId)  // 'fd' en lugar de 'd'
                      .OnDelete(DeleteBehavior.Cascade);
                
                // Propiedad calculada Total (no mapeada a DB)
                entity.Ignore(f => f.Total);
            });

            // Configurar FacturaDetalle
            modelBuilder.Entity<FacturaDetalle>(entity =>
            {
                entity.HasKey(fd => fd.Id);
                entity.Property(fd => fd.PrecioUnitario).HasColumnType("decimal(18,2)");
                
                // Relación con Producto
                entity.HasOne(fd => fd.Producto)
                      .WithMany()
                      .HasForeignKey(fd => fd.ProductoId)  // Ahora no hay conflicto
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Propiedad calculada Subtotal (no mapeada a DB)
                entity.Ignore(fd => fd.Subtotal);
            });

            // Datos iniciales (Seed Data)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Clientes iniciales
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente 
                { 
                    Id = 1, 
                    Nombre = "Juan Pérez", 
                    Email = "juan@email.com", 
                    Telefono = "123-456-7890", 
                    Direccion = "Calle 123",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                },
                new Cliente 
                { 
                    Id = 2, 
                    Nombre = "María García", 
                    Email = "maria@email.com", 
                    Telefono = "098-765-4321", 
                    Direccion = "Avenida 456",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                }
            );

            // Productos iniciales
            modelBuilder.Entity<Producto>().HasData(
                new Producto 
                { 
                    Id = 1, 
                    Nombre = "Laptop HP", 
                    Descripcion = "Laptop HP Core i5", 
                    Precio = 800000, 
                    Stock = 10, 
                    Categoria = "Electrónicos",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                },
                new Producto 
                { 
                    Id = 2, 
                    Nombre = "Mouse Logitech", 
                    Descripcion = "Mouse inalámbrico", 
                    Precio = 25000, 
                    Stock = 50, 
                    Categoria = "Accesorios",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                },
                new Producto 
                { 
                    Id = 3, 
                    Nombre = "Teclado Mecánico", 
                    Descripcion = "Teclado mecánico RGB", 
                    Precio = 120000, 
                    Stock = 25, 
                    Categoria = "Accesorios",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                }
            );
        }
    }
}