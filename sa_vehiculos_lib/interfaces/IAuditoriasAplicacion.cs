using sa_vehiculos_lib.modelos;

namespace sa_vehiculos_lib.interfaces
{
    public interface IAuditoriasAplicacion
    {
        List<Auditorias> Consultar();
        Auditorias Guardar(Auditorias entidad);
    }
}