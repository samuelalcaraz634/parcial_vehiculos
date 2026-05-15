using sa_vehiculos_lib.implementaciones;
using sa_vehiculos_lib.interfaces;
using sa_vehiculos_lib.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuditoriasController : ControllerBase
    {
        private IAuditoriasAplicacion? iAuditoriasAplicacion;

        public AuditoriasController()
        {
            this.iAuditoriasAplicacion = new AuditoriasAplicacion();
        }

        [HttpGet]
        public List<Auditorias> Consultar()
        {
            if (this.iAuditoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iAuditoriasAplicacion!.Consultar();
        }

        [HttpPost]
        public Auditorias Guardar(Auditorias entidad)
        {
            if (this.iAuditoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iAuditoriasAplicacion!.Guardar(entidad);
        }
    }
}
