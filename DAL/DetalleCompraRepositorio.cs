using System;
using System.Collections.Generic;
using ENTITY;
using Oracle.ManagedDataAccess.Client;

namespace DAL
{
    public class DetalleCompraRepository : BaseRepository, IRepository<DetalleCompra>
    {
        public Response<DetalleCompra> Insertar(DetalleCompra entidad)
        {
            try
            {
                if (entidad == null)
                {
                    return new Response<DetalleCompra>(false, "Los datos de la compra son requeridos", null, null);
                }

                if (entidad.IdEstudiante <= 0)
                {
                    return new Response<DetalleCompra>(false, "El ID del estudiante es requerido", null, null);
                }

                if (entidad.CantidadAlmuerzo <= 0)
                {
                    return new Response<DetalleCompra>(false, "La cantidad de almuerzos debe ser mayor a cero", null, null);
                }

                if (entidad.PrecioUnitario <= 0)
                {
                    return new Response<DetalleCompra>(false, "El precio unitario debe ser mayor a cero", null, null);
                }

                // Calcular el monto total
                entidad.CalcularMontoTotal();

                string sentencia = @"INSERT INTO DETALLE_COMPRA 
                    (id_estudiante, fecha_compra, cantidad_almuerzos, precio_unitario, monto_total, estado_factura)
                    VALUES 
                    (:id_estudiante, :fecha_compra, :cantidad_almuerzos, :precio_unitario, :monto_total, :estado_factura)
                    RETURNING codigocompra INTO :codigocompra";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = entidad.IdEstudiante;
                    comando.Parameters.Add("fecha_compra", OracleDbType.Date).Value = entidad.FechaCompra;
                    comando.Parameters.Add("cantidad_almuerzos", OracleDbType.Int32).Value = entidad.CantidadAlmuerzo;
                    comando.Parameters.Add("precio_unitario", OracleDbType.Decimal).Value = entidad.PrecioUnitario;
                    comando.Parameters.Add("monto_total", OracleDbType.Decimal).Value = entidad.MontoTotal;
                    comando.Parameters.Add("estado_factura", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(entidad.EstadoFactura) ? "Pendiente" : entidad.EstadoFactura;

                    OracleParameter paramId = new OracleParameter("codigocompra", OracleDbType.Decimal);
                    paramId.Direction = System.Data.ParameterDirection.Output;
                    comando.Parameters.Add(paramId);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    int nuevoId = Convert.ToInt32(paramId.Value.ToString());
                    entidad.CodigoCompra = nuevoId;

                    return new Response<DetalleCompra>(true, "Compra registrada correctamente", entidad, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    return new Response<DetalleCompra>(false, "Ya existe una compra con estos datos", null, null);
                }
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al registrar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Actualizar(DetalleCompra entidad)
        {
            try
            {
                if (entidad == null || entidad.CodigoCompra <= 0)
                {
                    return new Response<DetalleCompra>(false, "Datos inválidos para actualizar", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.EstadoFactura))
                {
                    return new Response<DetalleCompra>(false, "El estado de la factura es requerido", null, null);
                }

                if (!entidad.EsEstadoValido())
                {
                    // ⬇️ CAMBIA ESTE MENSAJE
                    return new Response<DetalleCompra>(false, "Estado inválido. Use: 'Pendiente', 'Pagado' o 'Cancelado'", null, null);
                }

                string sentencia = @"UPDATE DETALLE_COMPRA SET 
                            estado_factura = :estado_factura,
                            cantidad_almuerzos = :cantidad_almuerzos,
                            precio_unitario = :precio_unitario,
                            monto_total = :monto_total
                            WHERE codigocompra = :codigocompra";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado_factura", OracleDbType.Varchar2).Value = entidad.EstadoFactura;
                    comando.Parameters.Add("cantidad_almuerzos", OracleDbType.Int32).Value = entidad.CantidadAlmuerzo;
                    comando.Parameters.Add("precio_unitario", OracleDbType.Decimal).Value = entidad.PrecioUnitario;
                    comando.Parameters.Add("monto_total", OracleDbType.Decimal).Value = entidad.MontoTotal;
                    comando.Parameters.Add("codigocompra", OracleDbType.Int32).Value = entidad.CodigoCompra;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<DetalleCompra>(true, "Compra actualizada correctamente", entidad, null);
                    }
                    else
                    {
                        return new Response<DetalleCompra>(false, "No se encontró la compra para actualizar", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al actualizar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                string sentencia = "DELETE FROM DETALLE_COMPRA WHERE codigocompra = :codigocompra";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("codigocompra", OracleDbType.Int32).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<DetalleCompra>(true, "Compra eliminada correctamente", null, null);
                    }
                    else
                    {
                        return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    return new Response<DetalleCompra>(false, "No se puede eliminar: la compra está siendo utilizada en reservas", null, null);
                }
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al eliminar la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<DetalleCompra>(false, "El código de compra debe ser mayor a cero", null, null);
                }

                string sentencia = @"SELECT dc.codigocompra, dc.id_estudiante, dc.fecha_compra, 
                    dc.cantidad_almuerzos, dc.precio_unitario, dc.monto_total, dc.estado_factura,
                    e.nombres, e.apellidos, e.documento
                    FROM DETALLE_COMPRA dc
                    INNER JOIN ESTUDIANTES e ON dc.id_estudiante = e.id_estudiante
                    WHERE dc.codigocompra = :codigocompra";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("codigocompra", OracleDbType.Int32).Value = id;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DetalleCompra compra = MapearDetalleCompra(reader);
                            return new Response<DetalleCompra>(true, "Compra encontrada", compra, null);
                        }
                        else
                        {
                            return new Response<DetalleCompra>(false, "No se encontró la compra con el código especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener la compra: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerTodos()
        {
            try
            {
                IList<DetalleCompra> listaCompras = new List<DetalleCompra>();
                string sentencia = @"SELECT dc.codigocompra, dc.id_estudiante, dc.fecha_compra, 
                    dc.cantidad_almuerzos, dc.precio_unitario, dc.monto_total, dc.estado_factura,
                    e.nombres, e.apellidos, e.documento
                    FROM DETALLE_COMPRA dc
                    INNER JOIN ESTUDIANTES e ON dc.id_estudiante = e.id_estudiante
                    ORDER BY dc.fecha_compra DESC, dc.codigocompra DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCompras.Add(MapearDetalleCompra(reader));
                        }
                    }
                }

                if (listaCompras.Count > 0)
                {
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCompras.Count} compras", null, listaCompras);
                }
                else
                {
                    return new Response<DetalleCompra>(true, "No hay compras registradas", null, listaCompras);
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener las compras: {ex.Message}", null, null);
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

                IList<DetalleCompra> listaCompras = new List<DetalleCompra>();
                string sentencia = @"SELECT dc.codigocompra, dc.id_estudiante, dc.fecha_compra, 
                    dc.cantidad_almuerzos, dc.precio_unitario, dc.monto_total, dc.estado_factura,
                    e.nombres, e.apellidos, e.documento
                    FROM DETALLE_COMPRA dc
                    INNER JOIN ESTUDIANTES e ON dc.id_estudiante = e.id_estudiante
                    WHERE dc.id_estudiante = :id_estudiante
                    ORDER BY dc.fecha_compra DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = idEstudiante;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCompras.Add(MapearDetalleCompra(reader));
                        }
                    }
                }

                if (listaCompras.Count > 0)
                {
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCompras.Count} compras del estudiante", null, listaCompras);
                }
                else
                {
                    return new Response<DetalleCompra>(true, "El estudiante no tiene compras registradas", null, listaCompras);
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener las compras: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstado(string estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(estado))
                {
                    return new Response<DetalleCompra>(false, "El estado es requerido", null, null);
                }

                IList<DetalleCompra> listaCompras = new List<DetalleCompra>();
                string sentencia = @"SELECT dc.codigocompra, dc.id_estudiante, dc.fecha_compra, 
                    dc.cantidad_almuerzos, dc.precio_unitario, dc.monto_total, dc.estado_factura,
                    e.nombres, e.apellidos, e.documento
                    FROM DETALLE_COMPRA dc
                    INNER JOIN ESTUDIANTES e ON dc.id_estudiante = e.id_estudiante
                    WHERE dc.estado_factura = :estado_factura
                    ORDER BY dc.fecha_compra DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado_factura", OracleDbType.Varchar2).Value = estado;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCompras.Add(MapearDetalleCompra(reader));
                        }
                    }
                }

                if (listaCompras.Count > 0)
                {
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCompras.Count} compras con estado '{estado}'", null, listaCompras);
                }
                else
                {
                    return new Response<DetalleCompra>(true, $"No hay compras con estado '{estado}'", null, listaCompras);
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener las compras: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                IList<DetalleCompra> listaCompras = new List<DetalleCompra>();
                string sentencia = @"SELECT dc.codigocompra, dc.id_estudiante, dc.fecha_compra, 
                    dc.cantidad_almuerzos, dc.precio_unitario, dc.monto_total, dc.estado_factura,
                    e.nombres, e.apellidos, e.documento
                    FROM DETALLE_COMPRA dc
                    INNER JOIN ESTUDIANTES e ON dc.id_estudiante = e.id_estudiante
                    WHERE TRUNC(dc.fecha_compra) = TRUNC(:fecha_compra)
                    ORDER BY dc.codigocompra DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha_compra", OracleDbType.Date).Value = fecha;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCompras.Add(MapearDetalleCompra(reader));
                        }
                    }
                }

                if (listaCompras.Count > 0)
                {
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCompras.Count} compras para la fecha {fecha:dd/MM/yyyy}", null, listaCompras);
                }
                else
                {
                    return new Response<DetalleCompra>(true, $"No hay compras para la fecha {fecha:dd/MM/yyyy}", null, listaCompras);
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener las compras: {ex.Message}", null, null);
            }
        }

        private DetalleCompra MapearDetalleCompra(OracleDataReader reader)
        {
            return new DetalleCompra
            {
                CodigoCompra = Convert.ToInt32(reader["codigocompra"]),
                IdEstudiante = Convert.ToInt32(reader["id_estudiante"]),
                FechaCompra = Convert.ToDateTime(reader["fecha_compra"]),
                CantidadAlmuerzo = Convert.ToInt32(reader["cantidad_almuerzos"]),
                PrecioUnitario = Convert.ToDecimal(reader["precio_unitario"]),
                MontoTotal = Convert.ToDecimal(reader["monto_total"]),
                EstadoFactura = reader["estado_factura"] == DBNull.Value || string.IsNullOrEmpty(reader["estado_factura"].ToString())
                               ? "Pendiente"
                               : reader["estado_factura"].ToString(),
                NombreEstudiante = $"{reader["nombres"]} {reader["apellidos"]}",
                DocumentoEstudiante = reader["documento"].ToString()
            };
        }
    }
}