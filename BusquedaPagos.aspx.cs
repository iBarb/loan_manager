using System;
using System.Data;
using System.IO;
using Ext.Net;
using SistemaPrestamos.DAL;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Globalization;

namespace SistemaPrestamos
{
    public partial class BusquedaPagos : System.Web.UI.Page
    {
        /// <summary>
        /// Evento de carga de página. Inicializa fecha por defecto y auto-búsqueda por querystring.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!X.IsAjaxRequest)
            {
                // Inicialización en primera carga
                dtFechaPago.SelectedDate = DateTime.Now;

				// Si viene con querystring ?doc=... iniciar búsqueda automática
				string doc = Request.QueryString["doc"];
				if (!string.IsNullOrWhiteSpace(doc))
				{
					txtBuscarDocumento.Text = doc.Trim();
					// Ejecutar búsqueda
					BuscarCuotas(this, null);
				}
            }
        }

        /// <summary>
        /// Ejecuta la búsqueda de cuotas para el documento ingresado y actualiza la UI.
        /// </summary>
        protected void BuscarCuotas(object sender, DirectEventArgs e)
        {
            try
            {
                string nroDocumento = ObtenerDocumentoONotificar();
                if (nroDocumento == null) return;

                // Guardar en Session para el reporte
                Session["DocumentoBusqueda"] = nroDocumento;

                // Buscar cuotas pendientes
                PrestamoDAL prestamoDAL = new PrestamoDAL();
                DataTable dtCuotas = prestamoDAL.BuscarCuotasPendientes(nroDocumento);

                if (dtCuotas.Rows.Count == 0)
                {
                    MostrarSinResultados();
                    return;
                }

                // Rellenar cabecera cliente y grid
                RellenarInfoCliente(dtCuotas);
                VincularCuotasAGrid(dtCuotas);

                // Totales e información
                var totales = CalcularTotales(dtCuotas);
                string mensaje = string.Format(
                    "Se encontraron {0} cuota(s) pendiente(s)<br/>" +
                    "<b>Cuotas vencidas:</b> {1}<br/>" +
                    "<b>Monto total:</b> S/ {2:N2}",
                    dtCuotas.Rows.Count, totales.totalVencidas, totales.totalMonto);
                X.Msg.Alert("Resultados encontrados", mensaje).Show();
            }
            catch (Exception ex)
            {
                X.Msg.Alert("No pudimos completar la búsqueda",
                    "Ocurrió un inconveniente. Intente nuevamente y, si persiste, contacte al soporte. Detalle: " + ex.Message).Show();
            }
        }

        /// <summary>
        /// Confirma el pago de una cuota y refresca el grid al completar.
        /// </summary>
        protected void ConfirmarPago(object sender, DirectEventArgs e)
        {
            try
            {
                int cuotaId = int.Parse(txtCuotaId.Text, CultureInfo.InvariantCulture);
                decimal montoPagar = Convert.ToDecimal(txtMontoPagar.Number);
                decimal montoCuota = decimal.Parse(hdMontoCuota.Text, CultureInfo.InvariantCulture);

                // Validar monto
                if (montoPagar < montoCuota)
                {
                    X.Msg.Alert("Monto insuficiente",
                        string.Format("El monto a pagar (S/ {0:N2}) no puede ser menor a la cuota (S/ {1:N2}).",
                        montoPagar, montoCuota)).Show();
                    return;
                }

                // Registrar pago
                PrestamoDAL prestamoDAL = new PrestamoDAL();
                string resultado = prestamoDAL.PagarCuota(cuotaId, montoPagar);

                if (resultado.StartsWith("OK"))
                {
                    WindowPago.Hide();

                    // Refrescar resultados inmediatamente
                    BuscarCuotas(this, null);

                    X.Msg.Alert("¡Pago registrado!",
                        string.Format("Pago registrado correctamente<br/><br/>" +
                        "<b>Cuota ID:</b> {0}<br/>" +
                        "<b>Monto pagado:</b> S/ {1:N2}<br/>" +
                        "<b>Fecha:</b> {2:dd/MM/yyyy}",
                        cuotaId, montoPagar, dtFechaPago.SelectedDate)
                    ).Show();
                }
                else
                {
                    X.Msg.Alert("No pudimos registrar el pago",
                        resultado.Replace("ERROR: ", "")).Show();
                }
            }
            catch (Exception ex)
            {
                X.Msg.Alert("No pudimos procesar el pago",
                    "Ocurrió un inconveniente. Intente nuevamente y, si persiste, contacte al soporte. Detalle: " + ex.Message).Show();
            }
        }

        /// <summary>
        /// Genera el PDF del reporte para el documento en sesión y lo muestra en un iframe.
        /// </summary>
        protected void GenerarReporte(object sender, DirectEventArgs e)
        {
            try
            {
                string nroDocumento = Session["DocumentoBusqueda"]?.ToString();

                if (string.IsNullOrEmpty(nroDocumento))
                {
                    X.Msg.Alert("Falta información",
                        "No hay documento en sesión. Realice una búsqueda antes de generar el reporte.").Show();
                    return;
                }

                // Obtener datos para el reporte
                PrestamoDAL prestamoDAL = new PrestamoDAL();
                DataTable dtReporte = prestamoDAL.ObtenerDatosReporte(nroDocumento);

                if (dtReporte.Rows.Count == 0)
                {
                    X.Msg.Alert("Sin datos",
                        "No encontramos préstamos para generar el reporte con el documento indicado.").Show();
                    return;
                }

                // Generar PDF con Crystal Reports
                GenerarPDFCrystalReports(dtReporte, nroDocumento);
            }
            catch (Exception ex)
            {
                X.Msg.Alert("No pudimos generar el reporte",
                    "Ocurrió un inconveniente al generar el PDF. Intente nuevamente. Detalle: " + ex.Message).Show();
            }
        }

        /// <summary>
        /// Crea el ReportDocument, desconecta conexiones embebidas y exporta el PDF usando PUSH dataset.
        /// </summary>
        private void GenerarPDFCrystalReports(DataTable datos, string nroDocumento)
        {
            ReportDocument reporte = new ReportDocument();

            try
            {
                // Cargar el archivo .rpt (debe existir). Permitir override por appSettings
                string rutaReporte = System.Configuration.ConfigurationManager.AppSettings["CrystalReportPath"];
                if (string.IsNullOrWhiteSpace(rutaReporte))
                {
                    rutaReporte = Server.MapPath("~/Reportes/ReportePrestamos.rpt");
                }

                if (!System.IO.File.Exists(rutaReporte))
                {
                    // Intentar buscar el .rpt en toda la aplicación como fallback
                    string raiz = Server.MapPath("~/");
                    string[] encontrados = System.IO.Directory.GetFiles(raiz, "ReportePrestamos.rpt", System.IO.SearchOption.AllDirectories);
                    if (encontrados.Length > 0)
                    {
                        rutaReporte = encontrados[0];
                    }
                    else
                    {
                        X.Msg.Alert("Falta el archivo de reporte",
                            "No se encontró el archivo Crystal Reports en: " + rutaReporte +
                            "<br/>Asegúrese de que exista 'ReportePrestamos.rpt' dentro de la carpeta 'Reportes' del sitio (" + raiz + "Reportes) o configure la clave 'CrystalReportPath' en Web.config apuntando a la ruta absoluta.").Show();
                        return;
                    }
                }

                reporte.Load(rutaReporte);

                // Usar PUSH model (evita conexión directa de Crystal a la BD)
                var dataSet = new DataSet("ReportePrestamosDataSet");
                var dt = datos.Copy();
                // El nombre de la tabla debe coincidir con el que usa el .rpt
                dt.TableName = "ReportePrestamos";
                dataSet.Tables.Add(dt);

                // Desconectar cualquier conexión guardada en el .rpt y subreportes
                DesconectarConexionesCrystal(reporte);

                // Forzar tablas a ubicarse por nombre y asignar dataset (reporte y subreportes)
                foreach (Table tbl in reporte.Database.Tables)
                {
                    tbl.Location = tbl.Name;
                }
                reporte.SetDataSource(dataSet);
                foreach (ReportDocument sub in reporte.Subreports)
                {
                    foreach (Table tbl in sub.Database.Tables)
                    {
                        tbl.Location = tbl.Name;
                    }
                    sub.SetDataSource(dataSet);
                }

                // Configurar parámetros si los hay (opcional)
                // reporte.SetParameterValue("NombreParametro", valor);

                // Exportar a PDF como Base64 para embeber en iframe (evita descargas forzadas)
                using (var stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat))
                {
                    byte[] buffer = new byte[stream.Length];
                    stream.Read(buffer, 0, buffer.Length);
                    string base64 = Convert.ToBase64String(buffer);

                    // Mostrar en ventana modal con iframe
                    string dataUrl = "data:application/pdf;base64," + base64;
                    X.AddScript("#{pdfViewer}.getEl().dom.src='" + dataUrl + "'; #{wndPdf}.show();");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar PDF: " + ex.Message);
            }
            finally
            {
                reporte.Close();
                reporte.Dispose();
            }
        }

        /// <summary>
        /// Desacopla cualquier configuración de conexión (principal y subreportes) para evitar conexión directa a BD.
        /// </summary>
        private static void DesconectarConexionesCrystal(ReportDocument reporte)
        {
            try
            {
                // Limpiar conexiones de nivel ReportDocument
                try
                {
                    var conns = reporte.DataSourceConnections;
                    if (conns != null)
                    {
                        for (int i = 0; i < conns.Count; i++)
                        {
                            try
                            {
                                var c = conns[i];
                                c.SetConnection(string.Empty, string.Empty, string.Empty, string.Empty);
                                c.IntegratedSecurity = true;
                            }
                            catch { }
                        }
                    }
                }
                catch { }

                // Remover credenciales de tablas en reporte principal
                foreach (Table tbl in reporte.Database.Tables)
                {
                    try
                    {
                        var loi = tbl.LogOnInfo;
                        loi.ConnectionInfo.ServerName = string.Empty;
                        loi.ConnectionInfo.DatabaseName = string.Empty;
                        loi.ConnectionInfo.UserID = string.Empty;
                        loi.ConnectionInfo.Password = string.Empty;
                        loi.ConnectionInfo.IntegratedSecurity = true;
                        tbl.ApplyLogOnInfo(loi);
                        tbl.Location = tbl.Name;
                    }
                    catch { }
                }

                // Repetir para subreportes
                foreach (ReportDocument sub in reporte.Subreports)
                {
                    try
                    {
                        var subConns = sub.DataSourceConnections;
                        if (subConns != null)
                        {
                            for (int i = 0; i < subConns.Count; i++)
                            {
                                try
                                {
                                    var c = subConns[i];
                                    c.SetConnection(string.Empty, string.Empty, string.Empty, string.Empty);
                                    c.IntegratedSecurity = true;
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }

                    foreach (Table tbl in sub.Database.Tables)
                    {
                        try
                        {
                            var loi = tbl.LogOnInfo;
                            loi.ConnectionInfo.ServerName = string.Empty;
                            loi.ConnectionInfo.DatabaseName = string.Empty;
                            loi.ConnectionInfo.UserID = string.Empty;
                            loi.ConnectionInfo.Password = string.Empty;
                            loi.ConnectionInfo.IntegratedSecurity = true;
                            tbl.ApplyLogOnInfo(loi);
                            tbl.Location = tbl.Name;
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Obtiene el documento ingresado; si falta, notifica al usuario.
        /// </summary>
        private string ObtenerDocumentoONotificar()
        {
			string nroDocumento = txtBuscarDocumento.Text.Trim();
			if (string.IsNullOrEmpty(nroDocumento))
			{
				X.Msg.Alert("Falta el documento",
					"Ingrese el número de documento para realizar la búsqueda.").Show();
				return null;
			}

			// Validar que sea numérico y longitud 8 (DNI) o 12 (RUC)
			if (!EsSoloDigitos(nroDocumento) || (nroDocumento.Length != 8 && nroDocumento.Length != 12))
			{
				X.Msg.Alert("Documento inválido",
					"El documento debe ser numérico y tener 8 dígitos (DNI) o 12 dígitos (RUC).").Show();
				return null;
			}

			return nroDocumento;
        }

		private bool EsSoloDigitos(string value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				if (!char.IsDigit(value[i])) return false;
			}
			return value.Length > 0;
		}

        /// <summary>
        /// Actualiza panel de información de cliente con datos de la primera fila.
        /// </summary>
        private void RellenarInfoCliente(DataTable dtCuotas)
        {
            DataRow firstRow = dtCuotas.Rows[0];
            string nombreCliente = !string.IsNullOrEmpty(firstRow["CLIENTE"].ToString())
                ? firstRow["CLIENTE"].ToString()
                : firstRow["CLI_RAZON_SOCIAL"].ToString();

            dfCliente.Text = nombreCliente;
            dfDocumento.Text = firstRow["CLI_NRO_DOCUMENTO"].ToString();
            dfTotalCuotas.Text = string.Format("<span style='color:red;font-weight:bold;'>{0}</span> cuota(s) pendiente(s)",
                dtCuotas.Rows.Count);

            pnlInfoCliente.Hidden = false;
            btnImprimir.Disabled = false;
        }

        /// <summary>
        /// Enlaza las cuotas al store del grid y refresca la vista.
        /// </summary>
        private void VincularCuotasAGrid(DataTable dtCuotas)
        {
            storeCuotas.DataSource = dtCuotas;
            storeCuotas.DataBind();
            X.AddScript("#{gridCuotas}.getView().refresh();");
        }

        /// <summary>
        /// Limpia la UI y el grid cuando no hay resultados y muestra mensaje.
        /// </summary>
        private void MostrarSinResultados()
        {
            pnlInfoCliente.Hidden = true;
            btnImprimir.Disabled = true;
            storeCuotas.RemoveAll();
            storeCuotas.DataSource = new System.Collections.Generic.List<object>();
            storeCuotas.DataBind();
            X.AddScript("#{gridCuotas}.getView().refresh();");

            X.Msg.Alert("Sin resultados",
                "No se encontraron cuotas pendientes o vencidas para el documento ingresado.").Show();
        }

        /// <summary>
        /// Calcula monto total y número de cuotas vencidas.
        /// </summary>
        private (decimal totalMonto, int totalVencidas) CalcularTotales(DataTable dtCuotas)
        {
            decimal totalMonto = 0;
            int totalVencidas = 0;
            foreach (DataRow row in dtCuotas.Rows)
            {
                totalMonto += Convert.ToDecimal(row["CRO_CUOTA"]);
                if (row["ESTADO_REAL"].ToString() == "VENCIDO")
                    totalVencidas++;
            }
            return (totalMonto, totalVencidas);
        }
    }
}