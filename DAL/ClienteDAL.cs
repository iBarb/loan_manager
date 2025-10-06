using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace SistemaPrestamos.DAL
{
    /// <summary>
    /// Clase de acceso a datos para Clientes
    /// </summary>
    public class ClienteDAL
    {
        private ConexionOracle conexion = new ConexionOracle();

        /// <summary>
        /// Registra un nuevo cliente en la base de datos
        /// </summary>
        /// <param name="cliente">Objeto Cliente con los datos</param>
        /// <returns>ID del cliente creado</returns>
        public int RegistrarCliente(Cliente cliente)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_REGISTRAR_CLIENTE", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;

                    // Parámetros de entrada
                    cmd.Parameters.Add("p_tipo_documento", OracleDbType.Varchar2).Value = cliente.TipoDocumento;
                    cmd.Parameters.Add("p_nro_documento", OracleDbType.Varchar2).Value = cliente.NroDocumento;
                    cmd.Parameters.Add("p_tipo_persona", OracleDbType.Varchar2).Value = cliente.TipoPersona;
                    cmd.Parameters.Add("p_nombres", OracleDbType.Varchar2).Value =
                        string.IsNullOrEmpty(cliente.Nombres) ? (object)DBNull.Value : cliente.Nombres;
                    cmd.Parameters.Add("p_apellido_paterno", OracleDbType.Varchar2).Value =
                        string.IsNullOrEmpty(cliente.ApellidoPaterno) ? (object)DBNull.Value : cliente.ApellidoPaterno;
                    cmd.Parameters.Add("p_apellido_materno", OracleDbType.Varchar2).Value =
                        string.IsNullOrEmpty(cliente.ApellidoMaterno) ? (object)DBNull.Value : cliente.ApellidoMaterno;
                    cmd.Parameters.Add("p_razon_social", OracleDbType.Varchar2).Value =
                        string.IsNullOrEmpty(cliente.RazonSocial) ? (object)DBNull.Value : cliente.RazonSocial;
                    cmd.Parameters.Add("p_direccion", OracleDbType.Varchar2).Value = cliente.Direccion;
                    cmd.Parameters.Add("p_telefono", OracleDbType.Varchar2).Value = cliente.Telefono;
                    cmd.Parameters.Add("p_email", OracleDbType.Varchar2).Value =
                        string.IsNullOrEmpty(cliente.Email) ? (object)DBNull.Value : cliente.Email;

                    // Parámetros de salida
                    OracleParameter outParam = new OracleParameter("p_cli_id", OracleDbType.Int32)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outParam);

                    OracleParameter resultadoParam = new OracleParameter("p_resultado", OracleDbType.Varchar2, 200)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(resultadoParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string resultado = resultadoParam.Value != null ? resultadoParam.Value.ToString() : string.Empty;
                    if (!string.IsNullOrEmpty(resultado) && resultado.StartsWith("ERROR"))
                    {
                        throw new Exception(resultado);
                    }

                    return Convert.ToInt32(outParam.Value.ToString());
                }
            }
        }

        /// <summary>
        /// Busca un cliente por número de documento
        /// </summary>
        /// <param name="nroDocumento">Número de documento</param>
        /// <returns>Objeto Cliente o null si no existe</returns>
        public Cliente BuscarPorDocumento(string nroDocumento)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                string query = @"SELECT CLI_ID, CLI_TIPO_DOCUMENTO, CLI_NRO_DOCUMENTO, CLI_TIPO_PERSONA,
                                CLI_NOMBRES, CLI_APELLIDO_PATERNO, CLI_APELLIDO_MATERNO, CLI_RAZON_SOCIAL,
                                CLI_DIRECCION, CLI_TELEFONO, CLI_EMAIL
                                FROM CLIENTES
                                WHERE CLI_NRO_DOCUMENTO = :nroDocumento";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add("nroDocumento", OracleDbType.Varchar2).Value = nroDocumento;

                    conn.Open();
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        Cliente cliente = new Cliente
                        {
                            Id = Convert.ToInt32(reader["CLI_ID"]),
                            TipoDocumento = reader["CLI_TIPO_DOCUMENTO"].ToString(),
                            NroDocumento = reader["CLI_NRO_DOCUMENTO"].ToString(),
                            TipoPersona = reader["CLI_TIPO_PERSONA"].ToString(),
                            Nombres = reader["CLI_NOMBRES"] != DBNull.Value ? reader["CLI_NOMBRES"].ToString() : null,
                            ApellidoPaterno = reader["CLI_APELLIDO_PATERNO"] != DBNull.Value ? reader["CLI_APELLIDO_PATERNO"].ToString() : null,
                            ApellidoMaterno = reader["CLI_APELLIDO_MATERNO"] != DBNull.Value ? reader["CLI_APELLIDO_MATERNO"].ToString() : null,
                            RazonSocial = reader["CLI_RAZON_SOCIAL"] != DBNull.Value ? reader["CLI_RAZON_SOCIAL"].ToString() : null,
                            Direccion = reader["CLI_DIRECCION"].ToString(),
                            Telefono = reader["CLI_TELEFONO"].ToString(),
                            Email = reader["CLI_EMAIL"] != DBNull.Value ? reader["CLI_EMAIL"].ToString() : null
                        };
                        return cliente;
                    }
                    return null;
                }
            }
        }
    }

    /// <summary>
    /// Clase entidad Cliente
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string TipoPersona { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string RazonSocial { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; }

        /// <summary>
        /// Obtiene el nombre completo del cliente
        /// </summary>
        public string NombreCompleto
        {
            get
            {
                if (TipoPersona == "NATURAL")
                {
                    return $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();
                }
                else
                {
                    return RazonSocial;
                }
            }
        }
    }
}