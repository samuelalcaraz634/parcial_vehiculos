using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using   sa_vehiculos_lib.modelos;

namespace sa_vehiculos_lib.interfaces
{
    public interface IConexion
    {
        string? string_conexion { get; set; }

        DbSet<Ventas>? Ventas { get; set; }
        DbSet<Detalles>? Detalles { get; set; }

        DbSet<Auditorias>? Auditorias { get; set; }
        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}