using System.ComponentModel.DataAnnotations.Schema;

namespace sa_vehiculos_lib.modelos
{
    public class Ventas
    {
        public int Id { get; set; }
        public string? Codigo { get; set; }
        public string? Cliente { get; set; }
        public string? Vehiculo { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Iva { get; set; }
        public decimal Descuento { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }

        [NotMapped] public List<Detalles>? Detalles { get; set; }
        [NotMapped] public List<Auditorias>? Auditorias { get; set; }
    }
}