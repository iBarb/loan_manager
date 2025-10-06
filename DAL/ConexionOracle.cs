using System;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace SistemaPrestamos.DAL
{
    /// <summary>
    /// Clase para manejar la conexión a Oracle
    /// </summary>
    public class ConexionOracle
    {
        private string connectionString;

        public ConexionOracle()
        {
            // Obtener cadena de conexión desde Web.config
            connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;
        }

        /// <summary>
        /// Obtiene una nueva conexión a la base de datos Oracle
        /// </summary>
        /// <returns>OracleConnection</returns>
        public OracleConnection ObtenerConexion()
        {
            return new OracleConnection(connectionString);
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        /// <returns>True si la conexión es exitosa</returns>
        public bool ProbarConexion()
        {
            try
            {
                using (OracleConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}