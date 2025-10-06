using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace SistemaPrestamos.DAL
{
    /// <summary>
    /// Clase de acceso a datos para Préstamos
    /// </summary>
    public class PrestamoDAL
    {
        private ConexionOracle conexion = new ConexionOracle();

        /// <summary>
        /// Registra un nuevo préstamo y genera su cronograma automáticamente
        /// </summary>
        /// <param name="prestamo">Objeto Prestamo con los datos</param>
        /// <returns>ID del préstamo creado</returns>
        public int RegistrarPrestamo(Prestamo prestamo)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_REGISTRAR_PRESTAMO", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;

                    // Parámetros de entrada
                    cmd.Parameters.Add("p_cli_id", OracleDbType.Int32).Value = prestamo.ClienteId;
                    cmd.Parameters.Add("p_monto", OracleDbType.Decimal).Value = prestamo.Monto;
                    cmd.Parameters.Add("p_tasa_interes", OracleDbType.Decimal).Value = prestamo.TasaInteres;
                    cmd.Parameters.Add("p_plazo_meses", OracleDbType.Int32).Value = prestamo.PlazoMeses;
                    cmd.Parameters.Add("p_fecha_desembolso", OracleDbType.Date).Value = prestamo.FechaDesembolso;
                    cmd.Parameters.Add("p_tipo_prestamo", OracleDbType.Varchar2).Value = prestamo.TipoPrestamo;

                    // Parámetro de salida
                    OracleParameter outParam = new OracleParameter("p_pre_id", OracleDbType.Int32);
                    outParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParam.Value.ToString());
                }
            }
        }

        /// <summary>
        /// Obtiene el cronograma de pagos de un préstamo
        /// </summary>
        /// <param name="prestamoId">ID del préstamo</param>
        /// <returns>DataTable con el cronograma</returns>
        public DataTable ObtenerCronograma(int prestamoId)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_OBTENER_CRONOGRAMA", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_pre_id", OracleDbType.Int32).Value = prestamoId;

                    OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(cursorParam);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    return dt;
                }
            }
        }

        /// <summary>
        /// Obtiene todos los préstamos de un cliente
        /// </summary>
        /// <param name="clienteId">ID del cliente</param>
        /// <returns>DataTable con los préstamos</returns>
        public DataTable ObtenerPrestamosCliente(int clienteId)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_OBTENER_PRESTAMOS_CLIENTE", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_cli_id", OracleDbType.Int32).Value = clienteId;

                    OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(cursorParam);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    return dt;
                }
            }
        }

        /// <summary>
        /// Busca cuotas pendientes o vencidas de un cliente
        /// </summary>
        /// <param name="nroDocumento">Número de documento del cliente</param>
        /// <returns>DataTable con las cuotas</returns>
        public DataTable BuscarCuotasPendientes(string nroDocumento)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_BUSCAR_CUOTAS_PENDIENTES", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_nro_documento", OracleDbType.Varchar2).Value = nroDocumento;

                    OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(cursorParam);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    return dt;
                }
            }
        }

        /// <summary>
        /// Registra el pago de una cuota
        /// </summary>
        /// <param name="cuotaId">ID de la cuota</param>
        /// <param name="montoPagado">Monto pagado</param>
        /// <returns>Mensaje de resultado</returns>
        public string PagarCuota(int cuotaId, decimal montoPagado)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_PAGAR_CUOTA", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_cro_id", OracleDbType.Int32).Value = cuotaId;
                    cmd.Parameters.Add("p_monto_pagado", OracleDbType.Decimal).Value = montoPagado;

                    OracleParameter resultParam = new OracleParameter("p_resultado", OracleDbType.Varchar2, 200);
                    resultParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(resultParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return resultParam.Value.ToString();
                }
            }
        }

        /// <summary>
        /// Obtiene datos para el reporte de préstamos
        /// </summary>
        /// <param name="nroDocumento">Número de documento del cliente</param>
        /// <returns>DataTable con datos del reporte</returns>
        public DataTable ObtenerDatosReporte(string nroDocumento)
        {
            using (OracleConnection conn = conexion.ObtenerConexion())
            {
                using (OracleCommand cmd = new OracleCommand("SP_REPORTE_PRESTAMOS", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_nro_documento", OracleDbType.Varchar2).Value = nroDocumento;

                    OracleParameter cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(cursorParam);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    return dt;
                }
            }
        }
    }

    /// <summary>
    /// Clase entidad Prestamo
    /// </summary>
    public class Prestamo
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal Monto { get; set; }
        public decimal TasaInteres { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaDesembolso { get; set; }
        public string TipoPrestamo { get; set; }
        public decimal CuotaMensual { get; set; }
        public decimal TotalInteres { get; set; }
        public decimal TotalPagar { get; set; }
        public string Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}