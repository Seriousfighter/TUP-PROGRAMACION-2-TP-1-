using System.ComponentModel.DataAnnotations;

namespace TP_1_PROGRAMACION_II.Models
{
    public class Producto
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;
        
        public decimal Precio { get; set; }
        
        public int Stock { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;
        
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        public bool Activo { get; set; } = true;

        public override string ToString()
        {
            return Nombre;
        }
    }
}