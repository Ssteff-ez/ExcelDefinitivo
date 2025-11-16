using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;
using Oracle.ManagedDataAccess.Client;

namespace DAL
{
    public class ReservaRepository : BaseRepository, IRepository<Reserva>
    {
        public Response<Reserva> Insertar(Reserva entidad)
        {
            try
            {
                if (entidad == null)
                {
                    return new Response<Reserva>(false, "Los datos de la reserva son requeridos", null, null);
                }

                if (entidad.FechaReserva == DateTime.MinValue)
                {
                    return new Response<Reserva>(false, "La fecha de reserva es requerida", null, null);
                }

                if (entidad.IdEstudiante <= 0)
                {
                    return new Response<Reserva>(false, "El ID del estudiante es requerido", null, null);
                }

                if (!ExisteEstudiante(entidad.IdEstudiante))
                {
                    return new Response<Reserva>(false, "El estudiante no existe", null, null);
                }

                if (ExisteReserva(entidad.IdEstudiante, entidad.FechaReserva, entidad.Turno))
                {
                    return new Response<Reserva>(false, "Ya existe una reserva para este estudiante en esta fecha y turno", null, null);
                }

                string sentencia = @"INSERT INTO RESERVAS 
                    (fecha_reserva, turno, estado, id_estudiante, codigoCompra)
                    VALUES 
                    (:fecha_reserva, :turno, :estado, :id_estudiante, :codigoCompra)
                    RETURNING id_Reserva INTO :id_Reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha_reserva", OracleDbType.Date).Value = entidad.FechaReserva;
                    comando.Parameters.Add("turno", OracleDbType.Int32).Value =
                        entidad.Turno.HasValue ? (object)entidad.Turno.Value : DBNull.Value;
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(entidad.Estado) ? "Pendiente" : entidad.Estado;
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = entidad.IdEstudiante;
                    comando.Parameters.Add("codigoCompra", OracleDbType.Int32).Value =
                        entidad.CodigoCompra.HasValue ? (object)entidad.CodigoCompra.Value : DBNull.Value;

                    OracleParameter paramId = new OracleParameter("id_Reserva", OracleDbType.Decimal);
                    paramId.Direction = System.Data.ParameterDirection.Output;
                    comando.Parameters.Add(paramId);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    int nuevoId = Convert.ToInt32(paramId.Value.ToString());
                    entidad.IdReserva = nuevoId;

                    return new Response<Reserva>(true, "Reserva insertada correctamente", entidad, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    return new Response<Reserva>(false, "Ya existe una reserva con estos datos", null, null);
                }
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al insertar la reserva: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> Actualizar(Reserva entidad)
        {
            try
            {
                if (entidad == null || entidad.IdReserva <= 0)
                {
                    return new Response<Reserva>(false, "Datos inválidos para actualizar", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Estado))
                {
                    return new Response<Reserva>(false, "El estado es requerido", null, null);
                }

                string sentencia = @"UPDATE RESERVAS SET 
                                    estado = :estado 
                                    WHERE id_Reserva = :id_Reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = entidad.Estado;
                    comando.Parameters.Add("id_Reserva", OracleDbType.Int32).Value = entidad.IdReserva;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<Reserva>(true, "Estado de reserva actualizado correctamente", entidad, null);
                    }
                    else
                    {
                        return new Response<Reserva>(false, "No se encontró la reserva para actualizar", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al actualizar la reserva: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> Eliminar(int id)
        {
            /*try
            {
                if (id <= 0)
                {
                    return new Response<Reserva>(false, "El ID debe ser mayor a cero", null, null);
                }

                string sentencia = "DELETE FROM RESERVAS WHERE id_Reserva = :id_Reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_Reserva", OracleDbType.Int32).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<Reserva>(true, "Reserva eliminada correctamente", null, null);
                    }
                    else
                    {
                        return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    return new Response<Reserva>(false, "No se puede eliminar: la reserva está siendo utilizada", null, null);
                }
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al eliminar la reserva: {ex.Message}", null, null);
            }*/
            throw new NotImplementedException();
        }

        // ============ OBTENER POR ID ============
        public Response<Reserva> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Reserva>(false, "El ID debe ser mayor a cero", null, null);
                }

                string sentencia = @"SELECT r.id_Reserva, r.fecha_reserva, r.turno, r.estado, 
                    r.id_estudiante, r.codigoCompra,
                    e.nombres, e.apellidos, e.documento
                    FROM RESERVAS r
                    INNER JOIN ESTUDIANTES e ON r.id_estudiante = e.id_estudiante
                    WHERE r.id_Reserva = :id_Reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_Reserva", OracleDbType.Int32).Value = id;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Reserva reserva = MapearReserva(reader);
                            return new Response<Reserva>(true, "Reserva encontrada", reserva, null);
                        }
                        else
                        {
                            return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener la reserva: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerTodos()
        {
            try
            {
                IList<Reserva> listaReservas = new List<Reserva>();
                string sentencia = @"SELECT r.id_Reserva, r.fecha_reserva, r.turno, r.estado, 
                    r.id_estudiante, r.codigoCompra,
                    e.nombres, e.apellidos, e.documento
                    FROM RESERVAS r
                    INNER JOIN ESTUDIANTES e ON r.id_estudiante = e.id_estudiante
                    ORDER BY r.fecha_reserva DESC, e.apellidos";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReserva(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                {
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas", null, listaReservas);
                }
                else
                {
                    return new Response<Reserva>(true, "No hay reservas registradas", null, listaReservas);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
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

                IList<Reserva> listaReservas = new List<Reserva>();
                string sentencia = @"SELECT r.id_Reserva, r.fecha_reserva, r.turno, r.estado, 
                    r.id_estudiante, r.codigoCompra,
                    e.nombres, e.apellidos, e.documento
                    FROM RESERVAS r
                    INNER JOIN ESTUDIANTES e ON r.id_estudiante = e.id_estudiante
                    WHERE r.id_estudiante = :id_estudiante
                    ORDER BY r.fecha_reserva DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = idEstudiante;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReserva(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                {
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas del estudiante", null, listaReservas);
                }
                else
                {
                    return new Response<Reserva>(true, "El estudiante no tiene reservas", null, listaReservas);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }

        // ============ OBTENER POR FECHA ============
        public Response<Reserva> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                IList<Reserva> listaReservas = new List<Reserva>();
                string sentencia = @"SELECT r.id_Reserva, r.fecha_reserva, r.turno, r.estado, 
                    r.id_estudiante, r.codigoCompra,
                    e.nombres, e.apellidos, e.documento
                    FROM RESERVAS r
                    INNER JOIN ESTUDIANTES e ON r.id_estudiante = e.id_estudiante
                    WHERE TRUNC(r.fecha_reserva) = TRUNC(:fecha_reserva)
                    ORDER BY e.apellidos, e.nombres";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha_reserva", OracleDbType.Date).Value = fecha;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReserva(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                {
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas para la fecha {fecha:dd/MM/yyyy}", null, listaReservas);
                }
                else
                {
                    return new Response<Reserva>(true, $"No hay reservas para la fecha {fecha:dd/MM/yyyy}", null, listaReservas);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }
        public Response<Reserva> ObtenerPorEstado(string estado)
        {
            try
            {
                IList<Reserva> listaReservas = new List<Reserva>();
                string sentencia = @"SELECT r.id_Reserva, r.fecha_reserva, r.turno, r.estado, 
                    r.id_estudiante, r.codigoCompra,
                    e.nombres, e.apellidos, e.documento
                    FROM RESERVAS r
                    INNER JOIN ESTUDIANTES e ON r.id_estudiante = e.id_estudiante
                    WHERE r.estado = :estado
                    ORDER BY r.fecha_reserva DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = estado ?? "Pendiente";
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReserva(reader));
                        }
                    }
                }

                string estadoDisplay = string.IsNullOrEmpty(estado) ? "Pendiente" : estado;
                if (listaReservas.Count > 0)
                {
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas con estado '{estadoDisplay}'", null, listaReservas);
                }
                else
                {
                    return new Response<Reserva>(true, $"No hay reservas con estado '{estadoDisplay}'", null, listaReservas);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }
        /*public Response<Reserva> CambiarEstado(int idReserva, string nuevoEstado)
        {
            try
            {
                if (idReserva <= 0)
                {
                    return new Response<Reserva>(false, "El ID de la reserva debe ser mayor a cero", null, null);
                }

                var estadosValidos = new[] { "Pendiente", "Usado", "Cancelado" };
                if (!estadosValidos.Contains(nuevoEstado))
                {
                    return new Response<Reserva>(false, "Estado inválido. Use: 'Pendiente', 'Usado' o 'Cancelado'", null, null);
                }

                string sentencia = "UPDATE RESERVAS SET estado = :estado WHERE id_Reserva = :id_Reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = nuevoEstado;
                    comando.Parameters.Add("id_Reserva", OracleDbType.Int32).Value = idReserva;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<Reserva>(true, "Estado actualizado correctamente", null, null);
                    }
                    else
                    {
                        return new Response<Reserva>(false, "No se encontró la reserva", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al cambiar el estado: {ex.Message}", null, null);
            }
        }*/
        private Reserva MapearReserva(OracleDataReader reader)
        {
            return new Reserva
            {
                IdReserva = Convert.ToInt32(reader["id_Reserva"]),
                FechaReserva = Convert.ToDateTime(reader["fecha_reserva"]),
                Turno = reader["turno"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["turno"]),
                Estado = reader["estado"] == DBNull.Value || string.IsNullOrEmpty(reader["estado"].ToString())
                         ? "Pendiente"
                         : reader["estado"].ToString(),
                IdEstudiante = Convert.ToInt32(reader["id_estudiante"]),
                CodigoCompra = reader["codigoCompra"] == DBNull.Value
                              ? (int?)null
                              : Convert.ToInt32(reader["codigoCompra"]),
                NombreEstudiante = $"{reader["nombres"]} {reader["apellidos"]}",
                DocumentoEstudiante = reader["documento"].ToString()
            };
        }
        private bool ExisteEstudiante(int idEstudiante)
        {
            string sentencia = "SELECT COUNT(*) FROM ESTUDIANTES WHERE id_estudiante = :id_estudiante";

            using (OracleConnection conexion = CrearConexion())
            using (OracleCommand comando = new OracleCommand(sentencia, conexion))
            {
                comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = idEstudiante;
                conexion.Open();
                int count = Convert.ToInt32(comando.ExecuteScalar());
                return count > 0;
            }
        }

        private bool ExisteReserva(int idEstudiante, DateTime fecha, int? turno)
        {
            string sentencia = @"SELECT COUNT(*) FROM RESERVAS 
                WHERE id_estudiante = :id_estudiante 
                AND TRUNC(fecha_reserva) = TRUNC(:fecha_reserva)
                AND (:turno IS NULL OR turno = :turno)";

            using (OracleConnection conexion = CrearConexion())
            using (OracleCommand comando = new OracleCommand(sentencia, conexion))
            {
                comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = idEstudiante;
                comando.Parameters.Add("fecha_reserva", OracleDbType.Date).Value = fecha;
                comando.Parameters.Add("turno", OracleDbType.Int32).Value =
                    turno.HasValue ? (object)turno.Value : DBNull.Value;
                conexion.Open();
                int count = Convert.ToInt32(comando.ExecuteScalar());
                return count > 0;
            }
        }
    }
}