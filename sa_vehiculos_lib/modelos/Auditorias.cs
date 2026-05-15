using sa_vehiculos_lib.modelos;
using System.ComponentModel.DataAnnotations.Schema;

namespace sa_vehiculos_lib.modelos
{
    public class Auditorias
    {
        public int Id { get; set; }
        public int Venta { get; set; }
        public string? Descripcion { get; set; }
        public DateTime Fecha { get; set; }
            
        [ForeignKey("Venta")] public Ventas? _ventas { get; set; }
    }
}

