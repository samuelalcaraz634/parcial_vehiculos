using sa_vehiculos_lib.modelos;

namespace sa_vehiculos_lib.interfaces
{
    public interface IVentasNegocio
    {
        
        List<Ventas> Consultar();
        Ventas ConsultarId(int id);
        Ventas Guardar(Ventas entidad);
        Ventas Editar(Ventas entidad);
        void Eliminar(int id);

        bool ValidarCodigoDuplicado(string codigo);
        decimal CalcularDescuento(decimal cantidad, string vehiculo);
    }
}