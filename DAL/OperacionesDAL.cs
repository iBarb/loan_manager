using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace SistemaPrestamos.DAL
{
    /// <summary>
    /// Operaciones compuestas que involucran varias entidades (cliente y préstamo)
    /// y requieren transacciones atómicas en Oracle.
    /// </summary>
    public class OperacionesDAL
    {
        private readonly ConexionOracle conexion = new ConexionOracle();

        /// <summary>
        /// Registra un nuevo cliente y su préstamo asociado en una misma transacción.
        /// Si falla cualquiera de los pasos, hace rollback de toda la operación.
        /// </summary>
        /// <param name="cliente">Datos del cliente a registrar.</param>
        /// <param name="prestamo">Datos del préstamo a registrar.</param>
        /// <returns>Tupla con el ID del cliente creado y el ID del préstamo creado.</returns>
        public (int clienteId, int prestamoId) RegistrarClienteYPrestamo(Cliente cliente, Prestamo prestamo)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();
                using (OracleTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int clienteId;
                        // 1) Registrar cliente
						using (OracleCommand cmdCli = new OracleCommand("SP_REGISTRAR_CLIENTE", conn))
                        {
                            cmdCli.Transaction = tx;
                            cmdCli.CommandType = CommandType.StoredProcedure;
							cmdCli.BindByName = true;
                            cmdCli.Parameters.Add("p_tipo_documento", OracleDbType.Varchar2).Value = cliente.TipoDocumento;
                            cmdCli.Parameters.Add("p_nro_documento", OracleDbType.Varchar2).Value = cliente.NroDocumento;
                            cmdCli.Parameters.Add("p_tipo_persona", OracleDbType.Varchar2).Value = cliente.TipoPersona;
                            cmdCli.Parameters.Add("p_nombres", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(cliente.Nombres) ? (object)DBNull.Value : cliente.Nombres;
                            cmdCli.Parameters.Add("p_apellido_paterno", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(cliente.ApellidoPaterno) ? (object)DBNull.Value : cliente.ApellidoPaterno;
                            cmdCli.Parameters.Add("p_apellido_materno", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(cliente.ApellidoMaterno) ? (object)DBNull.Value : cliente.ApellidoMaterno;
                            cmdCli.Parameters.Add("p_razon_social", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(cliente.RazonSocial) ? (object)DBNull.Value : cliente.RazonSocial;
                            cmdCli.Parameters.Add("p_direccion", OracleDbType.Varchar2).Value = cliente.Direccion;
                            cmdCli.Parameters.Add("p_telefono", OracleDbType.Varchar2).Value = cliente.Telefono;
                            cmdCli.Parameters.Add("p_email", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(cliente.Email) ? (object)DBNull.Value : cliente.Email;

							OracleParameter pCliId = new OracleParameter("p_cli_id", OracleDbType.Int32) { Direction = ParameterDirection.Output };
							cmdCli.Parameters.Add(pCliId);

							OracleParameter pResultado = new OracleParameter("p_resultado", OracleDbType.Varchar2, 200) { Direction = ParameterDirection.Output };
							cmdCli.Parameters.Add(pResultado);

							cmdCli.ExecuteNonQuery();
							string resCli = pResultado.Value != null ? pResultado.Value.ToString() : string.Empty;
							if (!string.IsNullOrEmpty(resCli) && resCli.StartsWith("ERROR"))
							{
								throw new Exception(resCli);
							}
							clienteId = Convert.ToInt32(pCliId.Value.ToString());
                        }

                        // 2) Registrar préstamo (genera cronograma)
                        int prestamoId;
						using (OracleCommand cmdPre = new OracleCommand("SP_REGISTRAR_PRESTAMO", conn))
                        {
                            cmdPre.Transaction = tx;
                            cmdPre.CommandType = CommandType.StoredProcedure;
							cmdPre.BindByName = true;
                            cmdPre.Parameters.Add("p_cli_id", OracleDbType.Int32).Value = clienteId;
                            cmdPre.Parameters.Add("p_monto", OracleDbType.Decimal).Value = prestamo.Monto;
                            cmdPre.Parameters.Add("p_tasa_interes", OracleDbType.Decimal).Value = prestamo.TasaInteres;
                            cmdPre.Parameters.Add("p_plazo_meses", OracleDbType.Int32).Value = prestamo.PlazoMeses;
                            cmdPre.Parameters.Add("p_fecha_desembolso", OracleDbType.Date).Value = prestamo.FechaDesembolso;
                            cmdPre.Parameters.Add("p_tipo_prestamo", OracleDbType.Varchar2).Value = prestamo.TipoPrestamo;

                            OracleParameter pPreId = new OracleParameter("p_pre_id", OracleDbType.Int32) { Direction = ParameterDirection.Output };
                            cmdPre.Parameters.Add(pPreId);

                            cmdPre.ExecuteNonQuery();
                            prestamoId = Convert.ToInt32(pPreId.Value.ToString());
                        }

                        tx.Commit();
                        return (clienteId, prestamoId);
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}


