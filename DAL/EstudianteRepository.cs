using ENTITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /// <summary>
    /// Repositorio para gestión de estudiantes en Oracle
    /// </summary>
    public class EstudianteRepository : BaseRepository, IRepository<Estudiante>
    {
        // ============ INSERTAR ============
        public Response<Estudiante> Insertar(Estudiante entidad)
        {
            try
            {
                // Validaciones
                if (entidad == null)
                {
                    return new Response<Estudiante>(false, "Los datos del estudiante son requeridos", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Documento))
                {
                    return new Response<Estudiante>(false, "El documento es requerido", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Nombres))
                {
                    return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                {
                    return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Correo))
                {
                    return new Response<Estudiante>(false, "El correo es requerido", null, null);
                }

                // Verificar documento único
                if (ExisteDocumento(entidad.Documento))
                {
                    return new Response<Estudiante>(false, "El documento ya está registrado", null, null);
                }

                // Verificar correo único
                if (ExisteCorreo(entidad.Correo))
                {
                    return new Response<Estudiante>(false, "El correo ya está registrado", null, null);
                }

                string sentencia = @"INSERT INTO ESTUDIANTES 
                    (documento, tipo_documento, nombres, apellidos, carrera, correo, telefono)
                    VALUES 
                    (:documento, :tipo_documento, :nombres, :apellidos, :carrera, :correo, :telefono)
                    RETURNING id_estudiante INTO :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("documento", OracleDbType.Varchar2).Value = entidad.Documento;
                    comando.Parameters.Add("tipo_documento", OracleDbType.Varchar2).Value = entidad.TipoDocumento;
                    comando.Parameters.Add("nombres", OracleDbType.Varchar2).Value = entidad.Nombres;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2).Value = entidad.Apellidos;
                    comando.Parameters.Add("carrera", OracleDbType.Varchar2).Value = string.IsNullOrWhiteSpace(entidad.Carrera) ? DBNull.Value : (object)entidad.Carrera;
                    comando.Parameters.Add("correo", OracleDbType.Varchar2).Value = entidad.Correo;
                    comando.Parameters.Add("telefono", OracleDbType.Varchar2).Value = string.IsNullOrWhiteSpace(entidad.Telefono) ? DBNull.Value : (object)entidad.Telefono;

                    // Parámetro de salida para el ID
                    OracleParameter paramId = new OracleParameter("id_estudiante", OracleDbType.Decimal);
                    paramId.Direction = System.Data.ParameterDirection.Output;
                    comando.Parameters.Add(paramId);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    // Obtener el ID generado
                    int nuevoId = Convert.ToInt32(paramId.Value.ToString());
                    entidad.IdEstudiante = nuevoId;
                    entidad.FechaRegistro = DateTime.Now;
                    entidad.Estado = "Activo";

                    return new Response<Estudiante>(true, "Estudiante insertado correctamente", entidad, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error en la base de datos: \n {ex.Message} - ORACLE_ERROR", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al insertar el estudiante \n {ex.Message}", null, null);
            }
        }

        // ============ ACTUALIZAR ============
        public Response<Estudiante> Actualizar(Estudiante entidad)
        {
            try
            {
                if (entidad == null || entidad.IdEstudiante <= 0)
                {
                    return new Response<Estudiante>(false, "Datos inválidos para actualizar", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Nombres))
                {
                    return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                {
                    return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);
                }

                if (string.IsNullOrWhiteSpace(entidad.Correo))
                {
                    return new Response<Estudiante>(false, "El correo es requerido", null, null);
                }

                string sentencia = @"UPDATE ESTUDIANTES SET 
                    nombres = :nombres, 
                    apellidos = :apellidos, 
                    carrera = :carrera, 
                    correo = :correo, 
                    telefono = :telefono, 
                    estado = :estado, 
                    WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("nombres", OracleDbType.Varchar2).Value = entidad.Nombres;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2).Value = entidad.Apellidos;
                    comando.Parameters.Add("carrera", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(entidad.Carrera) ? DBNull.Value : (object)entidad.Carrera;
                    comando.Parameters.Add("correo", OracleDbType.Varchar2).Value = entidad.Correo;
                    comando.Parameters.Add("telefono", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(entidad.Telefono) ? DBNull.Value : (object)entidad.Telefono;
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = entidad.Estado;
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = entidad.IdEstudiante;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<Estudiante>(true, "Estudiante actualizado correctamente", entidad, null);
                    }
                    else
                    {
                        return new Response<Estudiante>(false, "No se encontró el estudiante para actualizar", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error en la base de datos: \n {ex.Message} - ORACLE_ERROR", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al actualizar el estudiante \n {ex.Message}", null, null);
            }
        }

        // ============ ELIMINAR ============
        public Response<Estudiante> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Estudiante>(false, "El ID debe ser mayor a cero", null, null);
                }

                string sentencia = "DELETE FROM ESTUDIANTES WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return new Response<Estudiante>(true, "Estudiante eliminado correctamente", null, null);
                    }
                    else
                    {
                        return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                    }
                }
            }
            catch (OracleException ex)
            {
                // Error 2292: constraint de integridad (FK)
                if (ex.Number == 2292)
                {
                    return new Response<Estudiante>(false, "No se puede eliminar: el estudiante está siendo utilizado", null, null);
                }
                return new Response<Estudiante>(false, $"Error en la base de datos: \n {ex.Message} - ORACLE_ERROR", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al eliminar el estudiante \n {ex.Message}", null, null);
            }
        }

        // ============ OBTENER POR ID ============
        public Response<Estudiante> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new Response<Estudiante>(false, "El ID debe ser mayor a cero", null, null);
                }

                string sentencia = @"SELECT id_estudiante, documento, tipo_documento, nombres, apellidos, 
                    carrera, correo, telefono, fecha_registro, estado
                    FROM ESTUDIANTES 
                    WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = id;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Estudiante estudiante = MapearEstudiante(reader);
                            return new Response<Estudiante>(true, "Estudiante encontrado", estudiante, null);
                        }
                        else
                        {
                            return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error en la base de datos: \n {ex.Message} - ORACLE_ERROR", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al obtener el estudiante \n {ex.Message}", null, null);
            }
        }

        // ============ OBTENER TODOS ============
        public Response<Estudiante> ObtenerTodos()
        {
            try
            {
                IList<Estudiante> listaEstudiantes = new List<Estudiante>();
                string sentencia = @"SELECT id_estudiante, documento, tipo_documento, nombres, apellidos, 
                    carrera, correo, telefono, fecha_registro, estado 
                    FROM ESTUDIANTES 
                    ORDER BY apellidos, nombres";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaEstudiantes.Add(MapearEstudiante(reader));
                        }
                    }
                }

                if (listaEstudiantes.Count > 0)
                {
                    return new Response<Estudiante>(true, $"Se encontraron {listaEstudiantes.Count} estudiantes", null, listaEstudiantes);
                }
                else
                {
                    return new Response<Estudiante>(true, "No hay estudiantes registrados", null, listaEstudiantes);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error en la base de datos: \n {ex.Message} - ORACLE_ERROR", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error al obtener los estudiantes \n {ex.Message}", null, null);
            }
        }

        // ============ MÉTODOS AUXILIARES PRIVADOS ============

        private Estudiante MapearEstudiante(OracleDataReader reader)
        {
            return new Estudiante
            {
                IdEstudiante = Convert.ToInt32(reader["id_estudiante"]),
                Documento = reader["documento"].ToString(),
                TipoDocumento = reader["tipo_documento"].ToString(),
                Nombres = reader["nombres"].ToString(),
                Apellidos = reader["apellidos"].ToString(),
                Carrera = reader["carrera"] == DBNull.Value ? null : reader["carrera"].ToString(),
                Correo = reader["correo"].ToString(),
                Telefono = reader["telefono"] == DBNull.Value ? null : reader["telefono"].ToString(),
                FechaRegistro = Convert.ToDateTime(reader["fecha_registro"]),
                Estado = reader["estado"].ToString(),
            };
        }

        private bool ExisteDocumento(string documento)
        {
            string sentencia = "SELECT COUNT(*) FROM ESTUDIANTES WHERE documento = :documento";

            using (OracleConnection conexion = CrearConexion())
            using (OracleCommand comando = new OracleCommand(sentencia, conexion))
            {
                comando.Parameters.Add("documento", OracleDbType.Varchar2).Value = documento;
                conexion.Open();
                int count = Convert.ToInt32(comando.ExecuteScalar());
                return count > 0;
            }
        }

        private bool ExisteCorreo(string correo)
        {
            string sentencia = "SELECT COUNT(*) FROM ESTUDIANTES WHERE correo = :correo";

            using (OracleConnection conexion = CrearConexion())
            using (OracleCommand comando = new OracleCommand(sentencia, conexion))
            {
                comando.Parameters.Add("correo", OracleDbType.Varchar2).Value = correo;
                conexion.Open();
                int count = Convert.ToInt32(comando.ExecuteScalar());
                return count > 0;
            }
        }
    }
}