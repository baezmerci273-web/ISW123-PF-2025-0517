using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Collections.Generic;
using FarmaciaBarrio.Datos;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Negocio
{
    public class VentaBLL
    {
        private readonly VentaDAL _dal = new VentaDAL();
        public event EventHandler<string>? AlertaStockVenta;

        public string RegistrarVenta(int idUsuario, Medicamento med, int cantidad, bool tieneReceta)
        {
            try
            {
                if (med == null || cantidad <= 0)
                    return "Error: Seleccione un medicamento y una cantidad válida.";

                if (med.FechaVencimiento.Date <= DateTime.Today)
                    return "Error: No se puede vender un medicamento vencido.";

                if (med.RequiereReceta && !tieneReceta)
                    return "Error: Este medicamento requiere receta médica.";

                if (cantidad > med.Stock)
                    return $"Error: Stock insuficiente (Disponible: {med.Stock}).";

                var venta = new Venta
                {
                    IdUsuario = idUsuario,
                    IdMedicamento = med.IdMedicamento,
                    Cantidad = cantidad,
                    Total = med.Precio * cantidad
                };

                bool ok = _dal.RegistrarVentaAsync(venta).GetAwaiter().GetResult();
                if (!ok) return "Error: No se pudo registrar la venta.";

                if (med.Stock - cantidad <= 5)
                    AlertaStockVenta?.Invoke(this, $"Aviso: {med.Nombre} quedó con {med.Stock - cantidad} unidades.");

                return "Venta registrada exitosamente.";
            }
            catch (Exception ex)
            {
                return $"Error al procesar venta: {ex.Message}";
            }
        }

        public List<ResumenVenta> ObtenerHistorial() => _dal.ListarResumenAsync().GetAwaiter().GetResult();
    }
}
