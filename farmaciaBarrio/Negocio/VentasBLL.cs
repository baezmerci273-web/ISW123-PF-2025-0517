using FarmaciaBarrio.Datos;
using FarmaciaBarrio.Modelos;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FarmaciaBarrio.Negocio
{
    public class VentaBLL
    {
        private readonly VentaDAL _dal = new VentaDAL();
 

        // Evento propio para alertar cuando una venta deja un medicamento en stock bajo
        public event EventHandler<string>? AlertaStockVenta;

        public async Task<string> RegistrarVentaAsync(Medicamento med, int cantidad, bool recetaVerificada, int idUsuario)
        {
            if (med == null)
                throw new ReglaFarmaciaException("Debe seleccionar un medicamento.");

            if (cantidad <= 0)
                throw new ReglaFarmaciaException("La cantidad debe ser mayor a 0.");

            if (med.FechaVencimiento.Date <= DateTime.Today)
                throw new ReglaFarmaciaException($"No se puede vender '{med.Nombre}' porque está vencido.");

            if (med.Stock < cantidad)
                throw new ReglaFarmaciaException($"Stock insuficiente. Solo quedan {med.Stock} unidades de '{med.Nombre}'.");

            if (med.RequiereReceta && !recetaVerificada)
                throw new ReglaFarmaciaException($"El medicamento '{med.Nombre}' requiere receta médica verificada.");

            decimal total = med.Precio * cantidad;

            var venta = new Venta
            {
                IdMedicamento = med.IdMedicamento,
                IdUsuario = idUsuario,
                Cantidad = cantidad,
                Total = total,
                Fecha = DateTime.Now
            };

            bool ok = await _dal.RegistrarVentaAsync(venta);
            if (!ok)
                throw new ReglaFarmaciaException("No se pudo registrar la venta en la base de datos.");

            int stockRestante = med.Stock - cantidad;
            if (stockRestante <= 5)
            {
                AlertaStockVenta?.Invoke(this, $"¡Stock crítico tras venta! Quedan {stockRestante} de {med.Nombre}");
            }

            var cultura = new CultureInfo("es-DO");
            return $"Venta registrada por {total.ToString("C2", cultura)}.";
        }

        public async Task<List<ResumenVenta>> ObtenerResumenAsync()
        {
            return await _dal.ListarResumenAsync();
        }

        public string GenerarReporteVentas(List<ResumenVenta> ventas)
        {
            var cultura = new CultureInfo("es-DO");
            var sb = new StringBuilder();

            sb.AppendLine("=== REPORTE DE VENTAS - FARMACIABARRIO ===");
            sb.AppendLine($"Generado: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", cultura)}");
            sb.AppendLine(new string('-', 45));

            decimal totalGeneral = 0;
            foreach (var v in ventas)
            {
                sb.AppendLine($"• Venta #{v.IdVenta} | {v.Fecha:dd/MM/yyyy HH:mm}");
                sb.AppendLine($"  {v.Medicamento} (x{v.Cantidad}) | Vendedor: {v.Vendedor} | Total: {v.Total.ToString("C2", cultura)}");
                totalGeneral += v.Total;
            }

            sb.AppendLine(new string('-', 45));
            sb.AppendLine($"Cantidad de ventas: {ventas.Count}");
            sb.AppendLine($"Total recaudado: {totalGeneral.ToString("C2", cultura)}");

            return sb.ToString();
        }
    }
}

