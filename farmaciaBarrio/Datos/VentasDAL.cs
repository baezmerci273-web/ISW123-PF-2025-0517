using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Datos
{
    public class VentaDAL
    {
        public async Task<bool> RegistrarVentaAsync(Venta obj, CancellationToken token = default)
        {
            string queryVenta = "INSERT INTO Ventas (IdUsuario, IdMedicamento, Cantidad, Total) VALUES (@IdUsuario, @IdMedicamento, @Cantidad, @Total)";
            string queryStock = "UPDATE Medicamentos SET Stock = Stock - @Cantidad WHERE IdMedicamento = @IdMedicamento AND Stock >= @Cantidad";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    using (SqlCommand cmdStock = new SqlCommand(queryStock, conn, trans))
                    {
                        cmdStock.Parameters.Add("@Cantidad", SqlDbType.Int).Value = obj.Cantidad;
                        cmdStock.Parameters.Add("@IdMedicamento", SqlDbType.Int).Value = obj.IdMedicamento;

                        if (await cmdStock.ExecuteNonQueryAsync(token) == 0)
                        {
                            trans.Rollback();
                            return false;
                        }
                    }

                    using (SqlCommand cmdVenta = new SqlCommand(queryVenta, conn, trans))
                    {
                        cmdVenta.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = obj.IdUsuario;
                        cmdVenta.Parameters.Add("@IdMedicamento", SqlDbType.Int).Value = obj.IdMedicamento;
                        cmdVenta.Parameters.Add("@Cantidad", SqlDbType.Int).Value = obj.Cantidad;
                        cmdVenta.Parameters.Add("@Total", SqlDbType.Decimal).Value = obj.Total;
                        await cmdVenta.ExecuteNonQueryAsync(token);
                    }

                    trans.Commit();
                    return true;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public async Task<List<ResumenVenta>> ListarResumenAsync(CancellationToken token = default)
        {
            var lista = new List<ResumenVenta>();
            string query = @"SELECT v.IdVenta, v.Fecha, u.Usuario AS Vendedor, m.Nombre AS Medicamento, v.Cantidad, v.Total
                             FROM Ventas v
                             INNER JOIN Usuarios u ON v.IdUsuario = u.IdUsuario
                             INNER JOIN Medicamentos m ON v.IdMedicamento = m.IdMedicamento
                             ORDER BY v.Fecha DESC";

            using (SqlConnection conn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader dr = await cmd.ExecuteReaderAsync(token))
            {
                while (await dr.ReadAsync(token))
                {
                    lista.Add(new ResumenVenta(
                        Convert.ToInt32(dr["IdVenta"]),
                        Convert.ToDateTime(dr["Fecha"]),
                        dr["Vendedor"].ToString() ?? "",
                        dr["Medicamento"].ToString() ?? "",
                        Convert.ToInt32(dr["Cantidad"]),
                        Convert.ToDecimal(dr["Total"])
                    ));
                }
            }
            return lista;
        }
    }
}
