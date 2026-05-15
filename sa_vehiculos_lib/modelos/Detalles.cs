using Microsoft.EntityFrameworkCore.Metadata.Internal;
using sa_vehiculos_lib.modelos;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace sa_vehiculos_lib.modelos
{
    public class Detalles
    {
        public int Id { get; set; }
        public int Venta { get; set; }
        public string? Producto { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Iva { get; set; }
        public decimal Descuento { get; set; }
        public decimal SubTotal { get; set; }

        [ForeignKey("Venta")] public Ventas? _venta { get; set; }
    }
}
