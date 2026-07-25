using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Biblioteca_clase
{
    public class Conexion
    {
        private readonly string? cadena_conexion;

        public Conexion()
        {
            cadena_conexion = ConfigurationManager.ConnectionStrings["MyConexionSQL"].ConnectionString;
        }
        public SqlConnection Obtener_Conexion()
        {
            return new SqlConnection(cadena_conexion);
        }
    }
}
