using apliacion_libreria.nucleo;
using Microsoft.AspNetCore.Mvc;
using sa_vehiculos_lib.implementaciones;
using sa_vehiculos_lib.interfaces;
using sa_vehiculos_lib.modelos;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class DetallesController : ControllerBase
    {
        private IConexion? iConexion;

        public DetallesController()
        {
            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");
        }

        [HttpGet]
        public List<Detalles> Consultar()
        {
            return this.iConexion!.Detalles!.ToList();
        }
    }
}
