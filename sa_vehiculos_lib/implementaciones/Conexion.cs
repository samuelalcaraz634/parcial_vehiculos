using   sa_vehiculos_lib.interfaces;
using   sa_vehiculos_lib.modelos;
using Microsoft.EntityFrameworkCore;

namespace sa_vehiculos_lib.implementaciones
{
    public class Conexion : DbContext, IConexion
    {
        public string? string_conexion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.string_conexion!, p => { });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        public DbSet<Ventas>? Ventas { get; set; }
        public DbSet<Detalles>? Detalles { get; set; }
        public DbSet<Auditorias>? Auditorias { get; set; }

    }
}
