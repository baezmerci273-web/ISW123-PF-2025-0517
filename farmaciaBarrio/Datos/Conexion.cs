using Microsoft.Data.SqlClient;

namespace FarmaciaBarrio.Datos
{
    public class Conexion
    {
        private static readonly string _cadena =
            @"Server=.;Database=FarmaciaBarrio;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            var conexion = new SqlConnection(_cadena);
            conexion.Open();
            return conexion;
        }
    }
}
