using System.ComponentModel.DataAnnotations;

    namespace TP_1_PROGRAMACION_II.Models
{
    public class Factura
    {
        public int Id { get; set; }
        
        public DateTime Fecha { get; set; } = DateTime.Now;
        
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        
        public List<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
        
        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "Pendiente";

        // Propiedad calculada
        public decimal Total => Detalles.Sum(d => d.Subtotal);

        public override string ToString()
        {
            return $"Factura #{Id} - {Cliente?.Nombre} - {Total:C2}";
        }
    }

    public class FacturaDetalle
    {
        public int Id { get; set; }

        public int FacturaId { get; set; }

        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        // Propiedad calculada
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}