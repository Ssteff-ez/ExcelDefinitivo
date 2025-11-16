using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;



  
    namespace DAL
    {
        /// <summary>
        /// Clase base para repositorios con gestión de conexión Oracle
        /// </summary>
        public abstract class BaseRepository : IDisposable
        {
            protected readonly string _connectionString;

            public BaseRepository()
            {
                _connectionString = "User Id=C##USER_SICU;Password=user123;Data Source=146.190.152.236:1521/XE";
            }

            /// <summary>
            /// Crea una nueva conexión a Oracle
            /// </summary>
            protected OracleConnection CrearConexion()
            {
                return new OracleConnection(_connectionString);
            }

            /// <summary>
            /// Crea conexión usando el Singleton existente (opcional)
            /// </summary>
            protected OracleConnection CrearConexionSingleton()
            {
                return Conection.GetInstancia().CrearConexion();
            }

            public void Dispose()
            {
                // Limpieza de recursos si es necesario
            }
        }
    }

