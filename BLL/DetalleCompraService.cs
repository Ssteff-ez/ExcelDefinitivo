using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using ENTITY;

namespace BLL
{
    public class DetalleCompraService
    {
        private readonly DetalleCompraRepository detalleCompraRepository;
        private readonly ReservaRepository reservaRepository;

        public DetalleCompraService()
        {
            detalleCompraRepository = new DetalleCompraRepository();
            reservaRepository = new ReservaRepository();
        }

        public Response<DetalleCompra> Insertar(DetalleCompra compra)
        {
            try
            {
                // Validación de objeto nulo
                if (compra == null)
                {
                    return new Response<DetalleCompra>(false, "Los datos de la compra son requeridos", null, null);
                }

                // Validación de ID estudiante
                if (compra.IdEstudiante <= 0)
                {
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                // Validación de cantidad de almuerzos
                if (compra.CantidadAlmuerzo <= 0)
                {
                    return new Response<DetalleCompra>(false, "La cantidad de almuerzos debe ser mayor a cero", null, null);
                }

                // Validación de cantidad máxima razonable
                if (compra.CantidadAlmuerzo > 100)
                {
                    return new Response<DetalleCompra>(false, "La cantidad de almuerzos no puede exceder 100 unidades", null, null);
                }

                // Validación de precio unitario
                if (compra.PrecioUnitario <= 0)
                {
                    return new Response<DetalleCompra>(false, "El precio unitario debe ser mayor a cero", null, null);
                }

                // Validación de precio unitario máximo razonable (por ejemplo, no más de $100,000)
                if (compra.PrecioUnitario > 100000)
                {
                    return new Response<DetalleCompra>(false, "El precio unitario excede el límite permitido", null, null);
                }

                // Validación de fecha de compra
                if (compra.FechaCompra == DateTime.MinValue)
                {
                    compra.FechaCompra = DateTime.Now;
                }

                // No permitir fechas futuras
                if (compra.FechaCompra > DateTime.Now)
                {
                    return new Response<DetalleCompra>(false, "La fecha de compra no puede ser futura", null, null);
                }

                // Validación de estado de factura
                if (string.IsNullOrWhiteSpace(compra.EstadoFactura))
                {
                    compra.EstadoFactura = "Pendiente";
                }

                var validacionEstado = ValidarEstadoFactura(compra.EstadoFactura);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                // Calcular el monto total
                compra.CalcularMontoTotal();

                // Validación de monto total calculado
                if (compra.MontoTotal <= 0)
                {
                    return new Response<DetalleCompra>(false, "El monto total calculado es inválido", null, null);
                }

                // Validar que el monto total sea correcto (cantidad × precio)
                decimal montoEsperado = compra.CantidadAlmuerzo * compra.PrecioUnitario;
                if (Math.Abs(compra.MontoTotal - montoEsperado) > 0.01m)
                {
                    return new Response<DetalleCompra>(false, "El monto total no coincide con el cálculo esperado", null, null);
                }

                // Verificar que no exista una compra duplicada para el mismo estudiante en la misma fecha
                var validacionDuplicado = ValidarCompraDuplicada(compra.IdEstudiante, compra.FechaCompra);
                if (!validacionDuplicado.Exito)
                {
                    return validacionDuplicado;
                }

                return detalleCompraRepository.Insertar(compra);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al insertar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Actualizar(DetalleCompra compra)
        {
            try
            {
                // Validación de objeto nulo
                if (compra == null)
                {
                    return new Response<DetalleCompra>(false, "Los datos de la compra son requeridos", null, null);
                }

                // Validación de código de compra
                if (compra.CodigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                // Verificar que la compra existe
                var compraExistente = detalleCompraRepository.ObtenerPorId(compra.CodigoCompra);
                if (!compraExistente.Exito || compraExistente.Data == null)
                {
                    return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                }

                // Validación de campos obligatorios
                if (string.IsNullOrWhiteSpace(compra.EstadoFactura))
                {
                    return new Response<DetalleCompra>(false, "El estado de la factura es requerido", null, null);
                }

                // Validación de estado
                var validacionEstado = ValidarEstadoFactura(compra.EstadoFactura);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                // Validación de cantidad de almuerzos
                if (compra.CantidadAlmuerzo <= 0)
                {
                    return new Response<DetalleCompra>(false, "La cantidad de almuerzos debe ser mayor a cero", null, null);
                }

                if (compra.CantidadAlmuerzo > 100)
                {
                    return new Response<DetalleCompra>(false, "La cantidad de almuerzos no puede exceder 100 unidades", null, null);
                }

                // Validación de precio unitario
                if (compra.PrecioUnitario <= 0)
                {
                    return new Response<DetalleCompra>(false, "El precio unitario debe ser mayor a cero", null, null);
                }

                if (compra.PrecioUnitario > 100000)
                {
                    return new Response<DetalleCompra>(false, "El precio unitario excede el límite permitido", null, null);
                }

                // No permitir cambiar el estado a "Pagada" si ya está pagada (evitar pagos duplicados)
                if (compraExistente.Data.EsPagada && compra.EstadoFactura == "Pagada")
                {
                    return new Response<DetalleCompra>(false, "La compra ya está marcada como pagada. No se puede registrar un pago duplicado", null, null);
                }

                // No permitir modificar una compra cancelada
                if (compraExistente.Data.EsCancelada)
                {
                    return new Response<DetalleCompra>(false, "No se puede modificar una compra cancelada", null, null);
                }

                // Recalcular el monto total
                compra.CalcularMontoTotal();

                // Validación de monto total
                if (compra.MontoTotal <= 0)
                {
                    return new Response<DetalleCompra>(false, "El monto total calculado es inválido", null, null);
                }

                return detalleCompraRepository.Actualizar(compra);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al actualizar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Eliminar(int codigoCompra)
        {
            try
            {
                // Validación de código
                if (codigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                // Verificar que la compra existe
                var compraExistente = detalleCompraRepository.ObtenerPorId(codigoCompra);
                if (!compraExistente.Exito || compraExistente.Data == null)
                {
                    return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                }

                // No permitir eliminar compras pagadas
                if (compraExistente.Data.EsPagada)
                {
                    return new Response<DetalleCompra>(false, "No se puede eliminar una compra que ya ha sido pagada", null, null);
                }

                // Verificar si hay reservas asociadas a esta compra
                var validacionReservas = ValidarReservasAsociadas(codigoCompra);
                if (!validacionReservas.Exito)
                {
                    return validacionReservas;
                }

                return detalleCompraRepository.Eliminar(codigoCompra);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al eliminar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorId(int codigoCompra)
        {
            try
            {
                if (codigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                return detalleCompraRepository.ObtenerPorId(codigoCompra);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al obtener la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerTodos()
        {
            try
            {
                return detalleCompraRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al obtener las compras: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstudiante(int idEstudiante)
        {
            try
            {
                if (idEstudiante <= 0)
                {
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                return detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener compras del estudiante: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstado(string estado)
        {
            try
            {
                var validacionEstado = ValidarEstadoFactura(estado);
                if (!validacionEstado.Exito)
                {
                    return validacionEstado;
                }

                return detalleCompraRepository.ObtenerPorEstado(estado);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener compras por estado: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                return detalleCompraRepository.ObtenerPorFecha(fecha);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener compras por fecha: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> MarcarComoPagada(int codigoCompra)
        {
            try
            {
                if (codigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                var compraExistente = detalleCompraRepository.ObtenerPorId(codigoCompra);
                if (!compraExistente.Exito || compraExistente.Data == null)
                {
                    return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                }

                // Validar que no esté ya pagada (evitar pagos duplicados)
                if (compraExistente.Data.EsPagada)
                {
                    return new Response<DetalleCompra>(false, "La compra ya está marcada como pagada. No se puede registrar un pago duplicado", null, null);
                }

                // No permitir marcar como pagada una compra cancelada
                if (compraExistente.Data.EsCancelada)
                {
                    return new Response<DetalleCompra>(false, "No se puede marcar como pagada una compra cancelada", null, null);
                }

                // ⬇️ AQUÍ VA EL CAMBIO
                var compraActualizada = new DetalleCompra
                {
                    CodigoCompra = codigoCompra,
                    IdEstudiante = compraExistente.Data.IdEstudiante,
                    CantidadAlmuerzo = compraExistente.Data.CantidadAlmuerzo,
                    PrecioUnitario = compraExistente.Data.PrecioUnitario,
                    MontoTotal = compraExistente.Data.MontoTotal,
                    EstadoFactura = "Pagado" // CAMBIADO de "Pagada" a "Pagado"
                };

                return detalleCompraRepository.Actualizar(compraActualizada);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al marcar compra como pagada: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> CancelarCompra(int codigoCompra)
        {
            try
            {
                if (codigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                var compraExistente = detalleCompraRepository.ObtenerPorId(codigoCompra);
                if (!compraExistente.Exito || compraExistente.Data == null)
                {
                    return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                }

                // No permitir cancelar una compra ya pagada
                if (compraExistente.Data.EsPagada)
                {
                    return new Response<DetalleCompra>(false, "No se puede cancelar una compra que ya ha sido pagada", null, null);
                }

                // Verificar si ya está cancelada
                if (compraExistente.Data.EsCancelada)
                {
                    return new Response<DetalleCompra>(false, "La compra ya está cancelada", null, null);
                }

                // ⬇️ AQUÍ VA EL CAMBIO
                var compraActualizada = new DetalleCompra
                {
                    CodigoCompra = codigoCompra,
                    IdEstudiante = compraExistente.Data.IdEstudiante,
                    CantidadAlmuerzo = compraExistente.Data.CantidadAlmuerzo,
                    PrecioUnitario = compraExistente.Data.PrecioUnitario,
                    MontoTotal = compraExistente.Data.MontoTotal,
                    EstadoFactura = "Cancelado" // CAMBIADO de "Cancelada" a "Cancelado"
                };

                return detalleCompraRepository.Actualizar(compraActualizada);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al cancelar compra: {ex.Message}", null, null);
            }
        }


        public Response<DetalleCompra> ObtenerComprasPendientesPorEstudiante(int idEstudiante)
        {
            try
            {
                if (idEstudiante <= 0)
                {
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);
                }

                var todasLasCompras = detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);

                if (!todasLasCompras.Exito || todasLasCompras.DataList == null)
                {
                    return todasLasCompras;
                }

                var comprasPendientes = todasLasCompras.DataList
                    .Where(c => c.EsPendiente)
                    .ToList();

                return new Response<DetalleCompra>(true,
                    $"Se encontraron {comprasPendientes.Count} compras pendientes",
                    null,
                    comprasPendientes);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener compras pendientes: {ex.Message}", null, null);
            }
        }

        // ============ MÉTODOS DE VALIDACIÓN PRIVADOS ============

        private Response<DetalleCompra> ValidarEstadoFactura(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return new Response<DetalleCompra>(false, "El estado de la factura es requerido", null, null);
            }

            var estadosValidos = new[] { "Pendiente", "Pagado", "Cancelado" };

            if (!estadosValidos.Contains(estado, StringComparer.OrdinalIgnoreCase))
            {
                return new Response<DetalleCompra>(false, "Estado no válido. Use: 'Pendiente', 'Pagado' o 'Cancelado'", null, null);
            }

            return new Response<DetalleCompra>(true, "", null, null);
        }

        private Response<DetalleCompra> ValidarCompraDuplicada(int idEstudiante, DateTime fechaCompra)
        {
            try
            {
                var comprasEstudiante = detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);

                if (!comprasEstudiante.Exito || comprasEstudiante.DataList == null || comprasEstudiante.DataList.Count == 0)
                {
                    return new Response<DetalleCompra>(true, "", null, null);
                }

                // Verificar si existe una compra pendiente o pagada en la misma fecha
                var compraDuplicada = comprasEstudiante.DataList.Any(c =>
                    c.FechaCompra.Date == fechaCompra.Date &&
                    (c.EsPendiente || c.EsPagada));

                if (compraDuplicada)
                {
                    return new Response<DetalleCompra>(false,
                        "Ya existe una compra activa para este estudiante en la fecha especificada",
                        null, null);
                }

                return new Response<DetalleCompra>(true, "", null, null);
            }
            catch (Exception)
            {
                // Si hay error al validar, permitir continuar
                return new Response<DetalleCompra>(true, "", null, null);
            }
        }

        private Response<DetalleCompra> ValidarReservasAsociadas(int codigoCompra)
        {
            try
            {
                var todasReservas = reservaRepository.ObtenerTodos();

                if (!todasReservas.Exito || todasReservas.DataList == null || todasReservas.DataList.Count == 0)
                {
                    return new Response<DetalleCompra>(true, "", null, null);
                }

                // Verificar si hay reservas asociadas a esta compra
                var reservasAsociadas = todasReservas.DataList.Any(r =>
                    r.CodigoCompra.HasValue &&
                    r.CodigoCompra.Value == codigoCompra);

                if (reservasAsociadas)
                {
                    return new Response<DetalleCompra>(false,
                        "No se puede eliminar la compra porque tiene reservas asociadas",
                        null, null);
                }

                return new Response<DetalleCompra>(true, "", null, null);
            }
            catch (Exception)
            {
                // Si hay error al validar, no permitir eliminar por seguridad
                return new Response<DetalleCompra>(false,
                    "No se puede verificar las reservas asociadas. Operación cancelada por seguridad",
                    null, null);
            }
        }
    }
}