using System;
using System.Linq;

namespace ENTITY
{
    public class DetalleCompra
    {
        // Propiedades principales
        public int CodigoCompra { get; set; }
        public int IdEstudiante { get; set; }
        public DateTime FechaCompra { get; set; }
        public int CantidadAlmuerzo { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal MontoTotal { get; set; }
        public string EstadoFactura { get; set; } // 'Pendiente', 'Cancelada', 'Pagada'

        // Propiedades adicionales para información del estudiante (pueden venir de JOINS)
        public string NombreEstudiante { get; set; }
        public string DocumentoEstudiante { get; set; }

        // Propiedades de solo lectura para presentación
        public string FechaCompraFormateada
        {
            get
            {
                if (FechaCompra == DateTime.MinValue)
                    return "Sin fecha";
                return FechaCompra.ToString("dd/MM/yyyy");
            }
        }

        public string EstadoFacturaDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(EstadoFactura))
                    return "Pendiente";
                return EstadoFactura;
            }
        }

        public string MontoTotalFormateado
        {
            get
            {
                return MontoTotal.ToString("C"); 
            }
        }

        public string PrecioUnitarioFormateado
        {
            get
            {
                return PrecioUnitario.ToString("C"); 
            }
        }

        public string EstudianteInfo
        {
            get
            {
                if (string.IsNullOrWhiteSpace(NombreEstudiante))
                    return "Estudiante desconocido";
                if (string.IsNullOrWhiteSpace(DocumentoEstudiante))
                    return NombreEstudiante;
                return $"{NombreEstudiante} - {DocumentoEstudiante}";
            }
        }

        public string ResumenCompra
        {
            get
            {
                return $"Compra #{CodigoCompra} - {CantidadAlmuerzo} almuerzo(s) - Total: {MontoTotalFormateado}";
            }
        }

        public bool EsPagada
        {
            get
            {
                return EstadoFactura?.Equals("Pagado", StringComparison.OrdinalIgnoreCase) ?? false;
            }
        }

        public bool EsCancelada
        {
            get
            {
                return EstadoFactura?.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) ?? false;
            }
        }

        public bool EsPendiente
        {
            get
            {
                return string.IsNullOrWhiteSpace(EstadoFactura) ||
                       EstadoFactura.Equals("Pendiente", StringComparison.OrdinalIgnoreCase);
            }
        }

        public DetalleCompra()
        {
            EstadoFactura = "Pendiente";
            FechaCompra = DateTime.Now;
            CantidadAlmuerzo = 0;
            PrecioUnitario = 0;
            MontoTotal = 0;
        }

        public DetalleCompra(int idEstudiante, int cantidadAlmuerzo, decimal precioUnitario)
        {
            IdEstudiante = idEstudiante;
            CantidadAlmuerzo = cantidadAlmuerzo;
            PrecioUnitario = precioUnitario;
            MontoTotal = cantidadAlmuerzo * precioUnitario;
            EstadoFactura = "Pendiente";
            FechaCompra = DateTime.Now;
        }

        public void CalcularMontoTotal()
        {
            MontoTotal = CantidadAlmuerzo * PrecioUnitario;
        }

        // CORREGIDO: Estados con terminación femenina
        public bool EsEstadoValido()
        {
            var estadosValidos = new[] { "Pendiente", "Cancelado", "Pagado" };
            return estadosValidos.Contains(EstadoFactura, StringComparer.OrdinalIgnoreCase);
        }
    }
}