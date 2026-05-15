using sa_vehiculos_lib.modelos;
using sa_vehiculos_lib.interfaces;
using apliacion_libreria.nucleo;

namespace sa_vehiculos_lib.implementaciones
{
    public class AuditoriasAplicacion : IAuditoriasAplicacion
    {
        private IConexion? iConexion;

        public List<Auditorias> Consultar()
        {
            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            return this.iConexion.Auditorias!.ToList();
        }

        public Auditorias Guardar(Auditorias entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardó");

            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            this.iConexion.Auditorias!.Add(entidad);
            this.iConexion.SaveChanges();
            return entidad;
        }
    }
}
