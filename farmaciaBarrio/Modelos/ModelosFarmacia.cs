using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace FarmaciaBarrio.Modelos
{
    // 1. Enums (Unidad 3 - Tipos)
    public enum RolUsuario { Administrador, Vendedor }
    public enum CategoriaMedicamento { Analgesico, Antibiotico, Antialergico, Gastrico, Otro }

    // 2. Interfaz propia (Unidad 3 - Jerarquía)
    public interface IValidable
    {
        void Validar();
    }

    // 3. Excepción propia (Unidad 2 - Excepciones)
    public class ReglaFarmaciaException : Exception
    {
        public ReglaFarmaciaException(string mensaje) : base(mensaje) { }
    }

    // 4. Clase base abstracta (Unidad 3 - Jerarquía)
    public abstract class EntidadBase : IValidable
    {
        public abstract int Id { get; set; }
        public abstract void Validar();
        public abstract string ObtenerResumen();
    }

    // 5. Hija 1: Usuario
    public class Usuario : EntidadBase
    {
        private string _nombreUsuario = "";
        private string _clave = "";

        public int IdUsuario { get; set; }
        public override int Id { get => IdUsuario; set => IdUsuario = value; }

        public string NombreUsuario
        {
            get => _nombreUsuario;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
                    throw new ReglaFarmaciaException("El usuario debe tener entre 1 y 30 caracteres.");
                _nombreUsuario = value.Trim();
            }
        }

        public string Clave
        {
            get => _clave;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
                    throw new ReglaFarmaciaException("La clave debe tener entre 1 y 30 caracteres.");
                _clave = value;
            }
        }

        public RolUsuario Rol { get; set; }

        public override void Validar()
        {
            if (string.IsNullOrWhiteSpace(NombreUsuario) || string.IsNullOrWhiteSpace(Clave))
                throw new ReglaFarmaciaException("Usuario y clave obligatorios.");
        }

        public override string ObtenerResumen() => $"{NombreUsuario} ({Rol})";
    }

    // 6. Hija 2: Medicamento (con validación en propiedades e IComparable)
    public class Medicamento : EntidadBase, IComparable<Medicamento>
    {
        private decimal _precio;
        private int _stock;

        public int IdMedicamento { get; set; }
        public override int Id { get => IdMedicamento; set => IdMedicamento = value; }

        public string Nombre { get; set; } = "";
        public CategoriaMedicamento Categoria { get; set; }
        public bool RequiereReceta { get; set; }

        public decimal Precio
        {
            get => _precio;
            set
            {
                if (value <= 0)
                    throw new ReglaFarmaciaException("El precio debe ser mayor a 0.");
                _precio = value;
            }
        }

        public int Stock
        {
            get => _stock;
            set
            {
                if (value < 0)
                    throw new ReglaFarmaciaException("El stock no puede ser negativo.");
                _stock = value;
            }
        }

        public DateTime FechaVencimiento { get; set; }

        public override void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new ReglaFarmaciaException("El nombre del medicamento es obligatorio.");
        }

        public override string ObtenerResumen() => $"{Nombre} - {Categoria} ({Precio.FormatearPesosDO()})";

        public int CompareTo(Medicamento? otro)
        {
            if (otro == null) return 1;
            return string.Compare(Nombre, otro.Nombre, StringComparison.OrdinalIgnoreCase);
        }
    }

    public class Venta
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }
        public int IdMedicamento { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }

    // 7. Record (Unidad 3 - Tipos)
    public record ResumenVenta(int IdVenta, DateTime Fecha, string Vendedor, string Medicamento, int Cantidad, decimal Total);

    // 8. Clase genérica + IEnumerable (Unidad 3 - Tipos y Jerarquía)
    public class ColeccionFarmacia<T> : IEnumerable<T> where T : EntidadBase
    {
        private readonly List<T> _items = new List<T>();

        public void Agregar(T item)
        {
            item.Validar();
            _items.Add(item);
        }

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // 9. Dos métodos de extensión (Unidad 3 - Tipos)
    public static class ExtensionesFarmacia
    {
        public static bool TieneStockBajo(this Medicamento med, int minimo = 5) => med.Stock <= minimo;

        public static string FormatearPesosDO(this decimal monto) => monto.ToString("C2", new CultureInfo("es-DO"));
    }
}
