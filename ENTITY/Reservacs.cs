using System;

namespace ENTITY
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public DateTime FechaReserva { get; set; }
        public int? Turno { get; set; }
        public string Estado { get; set; }
        public int IdEstudiante { get; set; }
        public int? CodigoCompra { get; set; }
        public string FechaReservaFormateada
        {
            get
            {
                if (FechaReserva == DateTime.MinValue)
                    return "Sin fecha";
                return FechaReserva.ToString("dd/MM/yyyy");
            }
        }
        public string EstadoDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Estado))
                    return "Pendiente";
                return Estado;
            }
        }

        public string TurnoDisplay
        {
            get
            {
                if (!Turno.HasValue || Turno.Value <= 0)
                    return "Sin turno";
                return $"Turno {Turno.Value}";
            }
        }
        public string CodigoCompraDisplay
        {
            get
            {
                if (!CodigoCompra.HasValue || CodigoCompra.Value <= 0)
                    return "Sin código";
                return CodigoCompra.Value.ToString();
            }
        }
        public string NombreEstudiante { get; set; }
        public string DocumentoEstudiante { get; set; }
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
        public Reserva()
        {
            Estado = "Pendiente";
            FechaReserva = DateTime.Now;
        }
        public Reserva(int idEstudiante, DateTime fechaReserva)
        {
            IdEstudiante = idEstudiante;
            FechaReserva = fechaReserva;
            Estado = "Pendiente";
        }
    }
}