using sa_vehiculos_lib.implementaciones;
using sa_vehiculos_lib.interfaces;
using sa_vehiculos_lib.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class VentasController : ControllerBase
    {
        private IVentasNegocio? IVentasNegocio;

        public VentasController()
        {
            this.IVentasNegocio = new VentasNegocio();
        }

        [HttpGet]
        public List<Ventas> Consultar()
        {
            if (this.IVentasNegocio == null)
                throw new Exception("No implementado");
            return this.IVentasNegocio.Consultar();
        }

        [HttpGet("{id}")]
        public Ventas ConsultarId(int id)
        {
            if (this.IVentasNegocio == null)
                throw new Exception("No implementado");
            return this.IVentasNegocio.ConsultarId(id);
        }

        // ✅ FIX Bug 3: faltaban Editar y Eliminar
        [HttpPost]
        public Ventas Guardar(Ventas entidad)
        {
            if (this.IVentasNegocio == null)
                throw new Exception("No implementado");
            return this.IVentasNegocio.Guardar(entidad);
        }

        [HttpPut]
        public Ventas Editar(Ventas entidad)
        {
            if (this.IVentasNegocio == null)
                throw new Exception("No implementado");
            return this.IVentasNegocio.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.IVentasNegocio == null)
                throw new Exception("No implementado");
            this.IVentasNegocio.Eliminar(id);
        }
    }
}
