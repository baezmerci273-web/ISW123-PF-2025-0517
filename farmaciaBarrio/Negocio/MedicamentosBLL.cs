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

        public string Registrar(Medicamento m)
        {
            try
            {
                m.Validar();
                if (m.FechaVencimiento.Date <= DateTime.Today)
                    return "Error: El medicamento está vencido.";

                bool ok = _dal.InsertarAsync(m).GetAwaiter().GetResult();
                return ok ? "Medicamento registrado exitosamente." : "Error: No se pudo guardar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public string Actualizar(Medicamento m)
        {
            try
            {
                m.Validar();
                bool ok = _dal.ActualizarAsync(m).GetAwaiter().GetResult();
                return ok ? "Medicamento actualizado exitosamente." : "Error: No se pudo actualizar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public string Eliminar(int idMedicamento)
        {
            try
            {
                if (idMedicamento <= 0)
                    return "Error: Seleccione un medicamento válido.";

                bool ok = _dal.EliminarAsync(idMedicamento).GetAwaiter().GetResult();
                return ok ? "Medicamento eliminado exitosamente." : "Error: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return $"Error al eliminar: {ex.Message}";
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
            var culturaDO = new CultureInfo("es-DO");
            var sb = new StringBuilder();

            var attr = typeof(MedicamentoBLL).GetCustomAttribute<ReporteInfoAttribute>();
            sb.AppendLine(attr?.Titulo ?? "REPORTE DE INVENTARIO");
            sb.AppendLine($"Fecha: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", culturaDO)}");
            sb.AppendLine("--------------------------------------------------");

            decimal totalGeneral = 0;
            foreach (var m in lista)
            {
                totalGeneral += m.Precio * m.Stock;
                sb.AppendLine($"{m.Nombre} | Stock: {m.Stock} | Precio: {m.Precio.ToString("C2", culturaDO)} | {EstadoStock(m)}");
            }

            sb.AppendLine("--------------------------------------------------");
            foreach (var item in ContarPorCategoria(lista))
                sb.AppendLine($"Categoría {item.Key}: {item.Value} producto(s)");

            sb.AppendLine($"Valor Total Inventario: {totalGeneral.ToString("C2", culturaDO)}");
            return sb.ToString();
        }
    }
}
