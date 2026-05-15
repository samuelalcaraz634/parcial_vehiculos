using sa_vehiculos_lib.modelos;
using sa_vehiculos_lib.interfaces;
using apliacion_libreria.nucleo;

namespace sa_vehiculos_lib.implementaciones
{
    public class VentasNegocio : IVentasNegocio
    {
        private IConexion? iConexion;
        private static readonly int AñoActual = DateTime.Now.Year;


        public List<Ventas> Consultar()
        {
            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var lista = this.iConexion.Ventas!.ToList();

            foreach (var venta in lista)
            {
                venta.Detalles = this.iConexion.Detalles!
                    .Where(x => x.Venta == venta.Id)
                    .ToList();

                venta.Auditorias = this.iConexion.Auditorias!
                    .Where(x => x.Venta == venta.Id)
                    .ToList();
            }

            return lista;
        }


        public Ventas ConsultarId(int id)
        {
            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var venta = this.iConexion.Ventas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No se encontró la venta con Id {id}.");

            venta.Detalles = this.iConexion.Detalles!
                .Where(x => x.Venta == venta.Id)
                .ToList();

            venta.Auditorias = this.iConexion.Auditorias!
                .Where(x => x.Venta == venta.Id)
                .ToList();

            return venta;
        }


        public Ventas Guardar(Ventas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardó anteriormente.");

            if (entidad.Detalles == null || entidad.Detalles.Count <= 0)
                throw new Exception("La factura no tiene productos.");

            if (ValidarCodigoDuplicado(entidad.Codigo!))
                throw new Exception($"Ya existe una venta con el código '{entidad.Codigo}'.");

            decimal porcentajeDescuento = CalcularDescuento(entidad.Cantidad, entidad.Vehiculo!);

            entidad.Iva = 0;
            entidad.Descuento = 0;
            entidad.Total = 0;

            foreach (var detalle in entidad.Detalles!)
            {
                decimal subtotalBruto = detalle.Precio * detalle.Cantidad;

                detalle.Descuento = porcentajeDescuento;
                detalle.SubTotal = subtotalBruto * (1 - porcentajeDescuento);

                entidad.Iva += subtotalBruto * detalle.Iva;
                entidad.Descuento += subtotalBruto * porcentajeDescuento;
                entidad.Total += detalle.SubTotal;
            }

            entidad.FechaVenta = DateTime.Now;

            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            // ✅ FIX Bug 2: con NoTracking eliminado en Conexion.cs, el contexto
            // mantiene el rastro de la entidad entre los dos SaveChanges
            this.iConexion.Ventas!.Add(entidad);
            this.iConexion.SaveChanges(); // EF asigna el Id aquí

            foreach (var detalle in entidad.Detalles!)
            {
                detalle.Venta = entidad.Id;
                this.iConexion.Detalles!.Add(detalle);
            }

            this.iConexion.Auditorias!.Add(new Auditorias
            {
                Venta = entidad.Id,
                Descripcion = "GUARDAR",
                Fecha = DateTime.Now
            });

            this.iConexion.SaveChanges();
            return entidad;
        }


        public Ventas Editar(Ventas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se puede editar una venta sin Id.");

            if (entidad.Detalles == null || entidad.Detalles.Count <= 0)
                throw new Exception("La factura no tiene productos.");

            decimal porcentajeDescuento = CalcularDescuento(entidad.Cantidad, entidad.Vehiculo!);

            entidad.Iva = 0;
            entidad.Descuento = 0;
            entidad.Total = 0;

            foreach (var detalle in entidad.Detalles!)
            {
                decimal subtotalBruto = detalle.Precio * detalle.Cantidad;

                detalle.Descuento = porcentajeDescuento;
                detalle.SubTotal = subtotalBruto * (1 - porcentajeDescuento);

                entidad.Iva += subtotalBruto * detalle.Iva;
                entidad.Descuento += subtotalBruto * porcentajeDescuento;
                entidad.Total += detalle.SubTotal;
            }

            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            if (!this.iConexion.Ventas!.Any(x => x.Id == entidad.Id))
                throw new Exception($"No existe una venta con Id {entidad.Id}.");

            this.iConexion.Ventas!.Update(entidad);

            var detallesViejos = this.iConexion.Detalles!
                .Where(x => x.Venta == entidad.Id)
                .ToList();
            this.iConexion.Detalles!.RemoveRange(detallesViejos);

            foreach (var detalle in entidad.Detalles!)
            {
                detalle.Id = 0;
                detalle.Venta = entidad.Id;
                this.iConexion.Detalles!.Add(detalle);
            }

            this.iConexion.Auditorias!.Add(new Auditorias
            {
                Venta = entidad.Id,
                Descripcion = "MODIFICAR",
                Fecha = DateTime.Now
            });

            this.iConexion.SaveChanges();
            return entidad;
        }

        public void Eliminar(int id)
        {
            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            var venta = this.iConexion.Ventas!.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception($"No existe una venta con Id {id}.");

            this.iConexion.Auditorias!.Add(new Auditorias
            {
                Venta = id,
                Descripcion = "ELIMINAR",
                Fecha = DateTime.Now
            });
            this.iConexion.SaveChanges();

            var detalles = this.iConexion.Detalles!.Where(x => x.Venta == id).ToList();
            var auditorias = this.iConexion.Auditorias!.Where(x => x.Venta == id).ToList();

            this.iConexion.Detalles!.RemoveRange(detalles);
            this.iConexion.Auditorias!.RemoveRange(auditorias);
            this.iConexion.Ventas!.Remove(venta);
            this.iConexion.SaveChanges();
        }


        public bool ValidarCodigoDuplicado(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                return false;

            this.iConexion = new Conexion();
            this.iConexion.string_conexion = Configuraciones.obtener("string_conexion");

            return this.iConexion.Ventas!.Any(x => x.Codigo == codigo);
        }


        public decimal CalcularDescuento(decimal cantidad, string vehiculo)
        {
            if (cantidad >= 2)
                return 0.10m;

            int año = ExtraerAñoDelVehiculo(vehiculo);
            return año >= AñoActual ? 0.10m : 0.17m;
        }


        private int ExtraerAñoDelVehiculo(string? vehiculo)
        {
            if (string.IsNullOrEmpty(vehiculo))
                return 0;

            foreach (var parte in vehiculo.Split(' '))
                if (int.TryParse(parte, out int anio) && anio >= 2000 && anio <= 2099)
                    return anio;

            return 0;
        }
    }
}

