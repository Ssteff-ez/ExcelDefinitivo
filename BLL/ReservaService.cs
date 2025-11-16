using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using ENTITY;

namespace BLL
{
    public class ReservaService
    {
        private readonly ReservaRepository reservaRepository;

        public ReservaService()
        {
            reservaRepository = new ReservaRepository();
        }
        /*public Response<Reserva> Insertar(Reserva reserva)
        {
            try
            {
                if (reserva == null)
                {
                    return new Response<Reserva>(false, "Los datos de la reserva son requeridos", null, null);
                }

                if (reserva.FechaReserva == DateTime.MinValue)
                {
                    return new Response<Reserva>(false, "La fecha de reserva es requerida", null, null);
                }

                if (reserva.IdEstudiante <= 0)
                {
                    return new Response<Reserva>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                // Estado por defecto (Pendiente)
                if (string.IsNullOrWhiteSpace(reserva.Estado))
                {
                    reserva.Estado = "Pendiente";
                }

                return reservaRepository.Insertar(reserva);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error en el servicio al insertar la reserva: {ex.Message}", null, null);
            }
        }*/
        public Response<Reserva> Actualizar(Reserva reserva)
        {
            try
            {
                if (reserva == null)
                {
                    return new Response<Reserva>(false, "Los datos de la reserva son requeridos", null, null);
                }

                if (reserva.IdReserva <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                if (string.IsNullOrWhiteSpace(reserva.Estado))
                {
                    return new Response<Reserva>(false, "El estado es requerido", null, null);
                }

                var validacionEstado = ValidarEstadoReserva(reserva.Estado);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                return reservaRepository.Actualizar(reserva);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error en el servicio al actualizar la reserva: {ex.Message}", null, null);
            }
        }
        /*public Response<Reserva> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                var reservaExistente = reservaRepository.ObtenerPorId(id);
                if (!reservaExistente.Exito || reservaExistente.Data == null)
                {
                    return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                }

                if (reservaExistente.Data.Estado == "Usado")
                {
                    return new Response<Reserva>(false, "No se puede eliminar una reserva que ya fue usada", null, null);
                }

                return reservaRepository.Eliminar(id);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error en el servicio al eliminar la reserva: {ex.Message}", null, null);
            }
        }*/
        public Response<Reserva> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                return reservaRepository.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error en el servicio al obtener la reserva: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerTodos()
        {
            try
            {
                return reservaRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error en el servicio al obtener las reservas: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerPorEstudiante(int idEstudiante)
        {
            try
            {
                if (idEstudiante <= 0)
                {
                    return new Response<Reserva>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                return reservaRepository.ObtenerPorEstudiante(idEstudiante);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener reservas del estudiante: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                return reservaRepository.ObtenerPorFecha(fecha);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener reservas por fecha: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerPorEstado(string estado)
        {
            try
            {
                var validacionEstado = ValidarEstadoReserva(estado);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                return reservaRepository.ObtenerPorEstado(estado);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener reservas por estado: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> MarcarComoUsado(int idReserva)
        {
            try
            {
                if (idReserva <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                var reservaExistente = reservaRepository.ObtenerPorId(idReserva);
                if (!reservaExistente.Exito || reservaExistente.Data == null)
                {
                    return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                }

                if (reservaExistente.Data.Estado == "Usado")
                {
                    return new Response<Reserva>(false, "La reserva ya está marcada como usada", null, null);
                }

                if (reservaExistente.Data.Estado == "Cancelado")
                {
                    return new Response<Reserva>(false, "No se puede marcar como usada una reserva cancelada", null, null);
                }
                var reservaActualizada = new Reserva
                {
                    IdReserva = idReserva,
                    Estado = "Usado"
                };

                return reservaRepository.Actualizar(reservaActualizada);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al marcar reserva como usada: {ex.Message}", null, null);
            }
        }
        /*public Response<Reserva> CancelarReserva(int idReserva)
        {
            try
            {
                if (idReserva <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                var reservaExistente = reservaRepository.ObtenerPorId(idReserva);
                if (!reservaExistente.Exito || reservaExistente.Data == null)
                {
                    return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                }

                if (reservaExistente.Data.Estado == "Usado")
                {
                    return new Response<Reserva>(false, "No se puede cancelar una reserva que ya fue usada", null, null);
                }

                if (reservaExistente.Data.Estado == "Cancelado")
                {
                    return new Response<Reserva>(false, "La reserva ya está cancelada", null, null);
                }

                // Crear objeto Reserva con el ID y el nuevo estado
                var reservaActualizada = new Reserva
                {
                    IdReserva = idReserva,
                    Estado = "Cancelado"
                };

                return reservaRepository.Actualizar(reservaActualizada);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al cancelar reserva: {ex.Message}", null, null);
            }
        }*/
        private Response<Reserva> ValidarEstadoReserva(string estado)
        {
            var estadosValidos = new[] { "Pendiente", "Usado", "Cancelado" };

            if (!estadosValidos.Contains(estado))
            {
                return new Response<Reserva>(false, "Estado no válido. Use: 'Pendiente', 'Usado' o 'Cancelado'", null, null);
            }

            return new Response<Reserva>(true, "", null, null);
        }
    }
}