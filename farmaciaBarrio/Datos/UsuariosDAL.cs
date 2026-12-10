using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Datos
{
    public class UsuarioDAL
    {
        public async Task<Usuario?> ValidarLoginAsync(string usuario, string clave, CancellationToken token = default)
        {
            Usuario? obj = null;
            string query = "SELECT IdUsuario, Usuario, Clave, Rol FROM Usuarios WHERE Usuario = @Usuario AND Clave = @Clave";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;
                cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = clave;

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync(token))
                {
                    if (await dr.ReadAsync(token))
                    {
                        obj = new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreUsuario = dr["Usuario"].ToString() ?? "",
                            Clave = dr["Clave"].ToString() ?? "",
                            Rol = Enum.Parse<RolUsuario>(dr["Rol"].ToString() ?? "Vendedor")
                        };
                    }
                }
            }
            return obj;
        }

        public async Task<List<Usuario>> ListarAsync(CancellationToken token = default)
        {
            var lista = new List<Usuario>();
            string query = "SELECT IdUsuario, Usuario, Clave, Rol FROM Usuarios";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader dr = await cmd.ExecuteReaderAsync(token))
            {
                while (await dr.ReadAsync(token))
                {
                    lista.Add(new Usuario
                    {
                        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                        NombreUsuario = dr["Usuario"].ToString() ?? "",
                        Clave = dr["Clave"].ToString() ?? "",
                        Rol = Enum.Parse<RolUsuario>(dr["Rol"].ToString() ?? "Vendedor")
                    });
                }
            }
            return lista;
        }

        public async Task<bool> InsertarAsync(Usuario obj, CancellationToken token = default)
        {
            string query = "INSERT INTO Usuarios (Usuario, Clave, Rol) VALUES (@Usuario, @Clave, @Rol)";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = obj.NombreUsuario;
                cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = obj.Clave;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 15).Value = obj.Rol.ToString();
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }

        public async Task<bool> ActualizarAsync(Usuario obj, CancellationToken token = default)
        {
            string query = "UPDATE Usuarios SET Usuario = @Usuario, Clave = @Clave, Rol = @Rol WHERE IdUsuario = @IdUsuario";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = obj.IdUsuario;
                cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = obj.NombreUsuario;
                cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = obj.Clave;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 15).Value = obj.Rol.ToString();
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }

        public async Task<bool> EliminarAsync(int idUsuario, CancellationToken token = default)
        {
            string query = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }
    }
}
