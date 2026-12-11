using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FarmaciaBarrio.Datos;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Negocio
{
    // Atributo propio para Reflection (Unidad 3)
    [AttributeUsage(AttributeTargets.Class)]
    public class ReporteInfoAttribute : Attribute
    {
        public string Titulo { get; }
        public ReporteInfoAttribute(string titulo) => Titulo = titulo;
    }

    [ReporteInfo("INVENTARIO GENERAL - FARMACIA BARRIO")]
    public class MedicamentoBLL
    {
        private readonly MedicamentoDAL _dal = new MedicamentoDAL();

        // Evento propio con EventHandler<T> (Unidad 2)
        public event EventHandler<string>? StockBajoDetectado;

        public async Task<string> RegistrarAsync(Medicamento m)
        {
            try
            {
                m.Validar();
                if (m.FechaVencimiento.Date <= DateTime.Today)
                    return "Error: El medicamento está vencido.";

                bool ok = await _dal.InsertarAsync(m);
                return ok ? "Medicamento registrado exitosamente." : "Error: No se pudo guardar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public async Task<string> ActualizarAsync(Medicamento m)
        {
            try
            {
                m.Validar();
                if (m.FechaVencimiento.Date <= DateTime.Today)
                    return "Error: El medicamento está vencido.";

                bool ok = await _dal.ActualizarAsync(m);
                return ok ? "Medicamento actualizado exitosamente." : "Error: No se pudo actualizar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public async Task<string> EliminarAsync(int idMedicamento)
        {
            try
            {
                if (idMedicamento <= 0)
                    return "Error: Seleccione un medicamento válido.";

                bool ok = await _dal.EliminarAsync(idMedicamento);
                return ok ? "Medicamento eliminado exitosamente." : "Error: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        // Búsqueda insensible a mayúsculas con FindAll
        public List<Medicamento> Buscar(List<Medicamento> lista, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return lista;

            return lista.FindAll(m =>
                m.Nombre.Contains(valor, StringComparison.OrdinalIgnoreCase) ||
                m.Categoria.ToString().Contains(valor, StringComparison.OrdinalIgnoreCase)
            );
        }

        public Predicate<Medicamento> ObtenerSoloStockBajo() => m => m.Stock <= 5;

        public List<Medicamento> ObtenerStockBajo(List<Medicamento> lista) => lista.FindAll(ObtenerSoloStockBajo());

        // Carga asíncrona (Unidad 2)
        public async Task<List<Medicamento>> ObtenerTodosAsync(CancellationToken token = default)
        {
            var lista = await _dal.ListarAsync(token);
            lista.Sort(); // IComparable

            foreach (var m in lista)
            {
                if (m.TieneStockBajo())
                    StockBajoDetectado?.Invoke(this, $"Stock bajo en {m.Nombre}: quedan {m.Stock} unidades.");
            }
            return lista;
        }

        // Expresión switch con patrones (Unidad 2)
        public string EstadoStock(Medicamento m) => m switch
        {
            { FechaVencimiento: var f } when f <= DateTime.Today => "Vencido",
            { Stock: 0 } => "Agotado",
            { Stock: <= 5 } => "Stock Bajo",
            _ => "Disponible"
        };

        // Dictionary (Unidad 2)
        public Dictionary<CategoriaMedicamento, int> ContarPorCategoria(List<Medicamento> lista)
        {
            var conteo = new Dictionary<CategoriaMedicamento, int>();
            foreach (var m in lista)
            {
                if (conteo.ContainsKey(m.Categoria)) conteo[m.Categoria]++;
                else conteo[m.Categoria] = 1;
            }
            return conteo;
        }

        // Reflection + StringBuilder + formato es-DO (Unidad 3)
        public string GenerarReporte(List<Medicamento> lista)
        {
            var cultura = new System.Globalization.CultureInfo("es-DO");
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("=== REPORTE DE INVENTARIO - FARMACIABARRIO ===");
            sb.AppendLine($"Fecha: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", cultura)}");
            sb.AppendLine(new string('-', 45));

            // Reflection: inspecciona las propiedades de la clase Medicamento
            var propiedades = typeof(Medicamento).GetProperties()
                .Where(p => p.CanRead)
                .Select(p => p.Name);

            sb.AppendLine($"Campos auditados: {string.Join(", ", propiedades)}");
            sb.AppendLine(new string('-', 45));

            decimal valorTotalInventario = 0;

            foreach (var m in lista)
            {
                sb.AppendLine($"• {m.Nombre} [{m.Categoria}]");
                sb.AppendLine($"  Precio: {m.Precio.ToString("C2", cultura)} | Stock: {m.Stock} | Vence: {m.FechaVencimiento:dd/MM/yyyy}");
                sb.AppendLine($"  Estado: {EstadoStock(m)}");
                valorTotalInventario += m.Precio * m.Stock;
            }

            sb.AppendLine(new string('-', 45));
            sb.AppendLine($"Total de productos: {lista.Count}");
            sb.AppendLine($"Valor total en inventario: {valorTotalInventario.ToString("C2", cultura)}");

            return sb.ToString();
        }
    }
}
