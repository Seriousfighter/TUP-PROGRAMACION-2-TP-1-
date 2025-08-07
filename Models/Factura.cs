namespace TP_1_PROGRAMACION_II.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public List<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
        public decimal Total => Detalles.Sum(d => d.Subtotal);
        public string Estado { get; set; } = "Pendiente";

        public override string ToString()
        {
            return $"Factura #{Id} - {Cliente?.Nombre} - ${Total:F2}";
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
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}