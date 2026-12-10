using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Datos
{
    public class MedicamentoDAL
    {
        public async Task<List<Medicamento>> ListarAsync(CancellationToken token = default)
        {
            var lista = new List<Medicamento>();
            string query = "SELECT IdMedicamento, Nombre, Categoria, RequiereReceta, Precio, Stock, FechaVencimiento FROM Medicamentos";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader dr = await cmd.ExecuteReaderAsync(token))
            {
                while (await dr.ReadAsync(token))
                {
                    lista.Add(new Medicamento
                    {
                        IdMedicamento = Convert.ToInt32(dr["IdMedicamento"]),
                        Nombre = dr["Nombre"].ToString() ?? "",
                        Categoria = Enum.Parse<CategoriaMedicamento>(dr["Categoria"].ToString() ?? "Otro"),
                        RequiereReceta = Convert.ToBoolean(dr["RequiereReceta"]),
                        Precio = Convert.ToDecimal(dr["Precio"]),
                        Stock = Convert.ToInt32(dr["Stock"]),
                        FechaVencimiento = Convert.ToDateTime(dr["FechaVencimiento"])
                    });
                }
            }
            return lista;
        }

        public async Task<bool> InsertarAsync(Medicamento obj, CancellationToken token = default)
        {
            string query = @"INSERT INTO Medicamentos (Nombre, Categoria, RequiereReceta, Precio, Stock, FechaVencimiento) 
                             VALUES (@Nombre, @Categoria, @RequiereReceta, @Precio, @Stock, @FechaVencimiento)";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 80).Value = obj.Nombre;
                cmd.Parameters.Add("@Categoria", SqlDbType.VarChar, 20).Value = obj.Categoria.ToString();
                cmd.Parameters.Add("@RequiereReceta", SqlDbType.Bit).Value = obj.RequiereReceta;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = obj.Precio;
                cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = obj.Stock;
                cmd.Parameters.Add("@FechaVencimiento", SqlDbType.Date).Value = obj.FechaVencimiento.Date;
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }

        public async Task<bool> ActualizarAsync(Medicamento obj, CancellationToken token = default)
        {
            string query = @"UPDATE Medicamentos 
                             SET Nombre = @Nombre, Categoria = @Categoria, RequiereReceta = @RequiereReceta, 
                                 Precio = @Precio, Stock = @Stock, FechaVencimiento = @FechaVencimiento 
                             WHERE IdMedicamento = @IdMedicamento";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@IdMedicamento", SqlDbType.Int).Value = obj.IdMedicamento;
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 80).Value = obj.Nombre;
                cmd.Parameters.Add("@Categoria", SqlDbType.VarChar, 20).Value = obj.Categoria.ToString();
                cmd.Parameters.Add("@RequiereReceta", SqlDbType.Bit).Value = obj.RequiereReceta;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = obj.Precio;
                cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = obj.Stock;
                cmd.Parameters.Add("@FechaVencimiento", SqlDbType.Date).Value = obj.FechaVencimiento.Date;
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }

        public async Task<bool> EliminarAsync(int idMedicamento, CancellationToken token = default)
        {
            string query = "DELETE FROM Medicamentos WHERE IdMedicamento = @IdMedicamento";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@IdMedicamento", SqlDbType.Int).Value = idMedicamento;
                return await cmd.ExecuteNonQueryAsync(token) > 0;
            }
        }
    }
}
