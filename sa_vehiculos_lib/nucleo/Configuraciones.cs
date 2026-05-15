namespace apliacion_libreria.nucleo
{
    public class Configuraciones
    {
        public static string obtener(string clave)
        {
            return "server=localhost;database=db_vehiculos;Integrated Security=True;TrustServerCertificate=true;";
        }
    }
}