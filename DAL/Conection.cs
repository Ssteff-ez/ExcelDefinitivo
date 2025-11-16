using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Data;
namespace DAL
{
    public class Conection
    {
        private static Conection con = null;

        public Conection() 
        { 
        }
        public OracleConnection CrearConexion()
        {
            OracleConnection cadena = new OracleConnection();
            try
            { 
                cadena.ConnectionString = "User Id=C##USER_SICU;Password=user123;Data Source=146.190.152.236:1521/XE";
            }
            catch (Exception ex)
            {
                cadena = null;
                throw ex;
            }
            return cadena;
        }
        public static Conection GetInstancia()
        { 
        if (con == null)
            {
                con = new Conection();
            }
            return con;
        }
    }
}
