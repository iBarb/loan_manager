using System;
using System.Data;
using Ext.Net;
using SistemaPrestamos.DAL;

namespace SistemaPrestamos
{
    public partial class RegistroCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!X.IsAjaxRequest)
            {
                // Inicialización de la página en primera carga
				cboTipoPersona.Select(0);
				cboTipoDocumento.Select(0);
				cboTipoPrestamo.Select(0);
                dtFechaDesembolso.SelectedDate = DateTime.Now;
            }
        }

        protected void GenerarCronograma(object sender, DirectEventArgs e)
        {
            try
            {
                // Validar campos del préstamo
                if (!ValidarCamposPrestamo())
                {
					X.Msg.Alert("Revisemos los datos",
						"Nos faltan algunos campos del préstamo. Verifique el tipo de préstamo, monto, tasa, plazo y fecha.").Show();
                    return;
                }

                // Obtener valores
                decimal monto = Convert.ToDecimal(txtMonto.Number);
                decimal tasaAnual = Convert.ToDecimal(txtTasaInteres.Number);
                int plazoMeses = Convert.ToInt32(txtPlazoMeses.Number);
                DateTime fechaInicio = dtFechaDesembolso.SelectedDate;

                // Calcular cronograma
                DataTable dtCronograma = CalcularCronograma(monto, tasaAnual, plazoMeses, fechaInicio);

				// Cargar en el grid
				storeCronograma.DataSource = dtCronograma;
				storeCronograma.DataBind();

				// Persistir en sesión para validación posterior
				Session["Cronograma"] = dtCronograma;

				X.Msg.Alert("¡Cronograma listo!",
                    string.Format("Cronograma generado: {0} cuotas de S/ {1:N2}",
                    plazoMeses,
                    Convert.ToDecimal(dtCronograma.Rows[0]["Cuota"]))).Show();
            }
            catch (Exception ex)
            {
				X.Msg.Alert("No pudimos generar el cronograma",
					"Ocurrió un inconveniente. Intente nuevamente y, si persiste, contacte al soporte. Detalle: " + ex.Message).Show();
            }
        }

        protected void GuardarClientePrestamo(object sender, DirectEventArgs e)
        {
            try
            {
                // Validar campos del cliente
                if (!ValidarCamposCliente())
                {
					X.Msg.Alert("Revisemos los datos",
						"Nos faltan algunos datos del cliente. Complete los campos obligatorios antes de continuar.").Show();
                    return;
                }

                // Validar campos del préstamo
                if (!ValidarCamposPrestamo())
                {
					X.Msg.Alert("Revisemos los datos",
						"Nos faltan algunos campos del préstamo. Verifique el tipo de préstamo, monto, tasa, plazo y fecha.").Show();
                    return;
                }

				// Validar que se haya generado el cronograma (validación confiable desde sesión)
				var cronogramaSesion = Session["Cronograma"] as DataTable;
				if (cronogramaSesion == null || cronogramaSesion.Rows.Count == 0)
                {
					X.Msg.Alert("Falta el cronograma",
						"Genere el cronograma antes de guardar. Haga clic en ‘Generar Cronograma’. ").Show();
                    return;
                }

                // Crear objeto Cliente
                Cliente cliente = new Cliente
                {
                    TipoDocumento = cboTipoDocumento.SelectedItem.Value,
                    NroDocumento = txtNroDocumento.Text.Trim(),
                    TipoPersona = cboTipoPersona.SelectedItem.Value,
                    Nombres = txtNombres.Text.Trim(),
                    ApellidoPaterno = txtApellidoPaterno.Text.Trim(),
                    ApellidoMaterno = txtApellidoMaterno.Text.Trim(),
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

				// Crear objeto Préstamo
				Prestamo prestamo = new Prestamo
				{
					Monto = Convert.ToDecimal(txtMonto.Number),
					TasaInteres = Convert.ToDecimal(txtTasaInteres.Number),
					PlazoMeses = Convert.ToInt32(txtPlazoMeses.Number),
					FechaDesembolso = dtFechaDesembolso.SelectedDate,
					TipoPrestamo = cboTipoPrestamo.SelectedItem.Value
				};

				// Registrar Cliente y Préstamo de forma transaccional (genera cronograma en BD)
				OperacionesDAL operacionesDAL = new OperacionesDAL();
				var resultado = operacionesDAL.RegistrarClienteYPrestamo(cliente, prestamo);
				int clienteId = resultado.clienteId;
				int prestamoId = resultado.prestamoId;

                // Mostrar mensaje de éxito y recargar página
				X.Msg.Alert("¡Registro exitoso!",
                    string.Format("Registro exitoso<br/><br/><b>Cliente ID:</b> {0}<br/><b>Préstamo ID:</b> {1}<br/><b>Documento:</b> {2}",
                    clienteId, prestamoId, cliente.NroDocumento),
                    new JFunction("function() { window.location.reload(); }")
                ).Show();
            }
            catch (Exception ex)
            {
				X.Msg.Alert("No pudimos guardar",
					"Ocurrió un inconveniente al guardar. Revise los datos o intente más tarde. Detalle: " + ex.Message).Show();
            }
        }

        private bool ValidarCamposCliente()
        {
            if (string.IsNullOrEmpty(cboTipoPersona.SelectedItem.Value)) return false;
            if (string.IsNullOrEmpty(cboTipoDocumento.SelectedItem.Value)) return false;
            if (string.IsNullOrEmpty(txtNroDocumento.Text.Trim())) return false;

            // Validación de DNI/RUC por longitud y dígitos
            string tipoDoc = cboTipoDocumento.SelectedItem.Value;
            string nroDoc = txtNroDocumento.Text.Trim();
            if (!EsSoloDigitos(nroDoc)) return false;
            if (tipoDoc == "DNI" && nroDoc.Length != 8) return false;
            if (tipoDoc == "RUC" && nroDoc.Length != 12) return false;

            // Validar según tipo de persona
            if (cboTipoPersona.SelectedItem.Value == "NATURAL")
            {
                if (string.IsNullOrEmpty(txtNombres.Text.Trim())) return false;
                if (string.IsNullOrEmpty(txtApellidoPaterno.Text.Trim())) return false;
            }
            else
            {
                if (string.IsNullOrEmpty(txtRazonSocial.Text.Trim())) return false;
            }

            if (string.IsNullOrEmpty(txtDireccion.Text.Trim())) return false;
            if (string.IsNullOrEmpty(txtTelefono.Text.Trim())) return false;

            return true;
        }

        private bool EsSoloDigitos(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsDigit(value[i])) return false;
            }
            return value.Length > 0;
        }

        private bool ValidarCamposPrestamo()
        {
            if (string.IsNullOrEmpty(cboTipoPrestamo.SelectedItem.Value)) return false;
            if (txtMonto.Number <= 0) return false;
            if (txtTasaInteres.Number < 0) return false;
            if (txtPlazoMeses.Number <= 0) return false;
            if (dtFechaDesembolso.SelectedDate == DateTime.MinValue) return false;

            return true;
        }

        private DataTable CalcularCronograma(decimal monto, decimal tasaAnual, int plazoMeses, DateTime fechaInicio)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("NroCuota", typeof(int));
            dt.Columns.Add("FechaVencimiento", typeof(DateTime));
            dt.Columns.Add("SaldoInicial", typeof(decimal));
            dt.Columns.Add("Capital", typeof(decimal));
            dt.Columns.Add("Interes", typeof(decimal));
            dt.Columns.Add("Cuota", typeof(decimal));
            dt.Columns.Add("SaldoFinal", typeof(decimal));

            // Calcular tasa mensual
            decimal tasaMensual = tasaAnual / 100 / 12;
            decimal cuotaMensual;

            // Calcular cuota mensual usando Sistema Francés
            if (tasaMensual > 0)
            {
                cuotaMensual = monto * (tasaMensual * (decimal)Math.Pow((double)(1 + tasaMensual), plazoMeses)) /
                              ((decimal)Math.Pow((double)(1 + tasaMensual), plazoMeses) - 1);
            }
            else
            {
                cuotaMensual = monto / plazoMeses;
            }

            cuotaMensual = Math.Round(cuotaMensual, 2);
            decimal saldo = monto;

            // Generar cronograma
            for (int i = 1; i <= plazoMeses; i++)
            {
                decimal interes = Math.Round(saldo * tasaMensual, 2);
                decimal capital = Math.Round(cuotaMensual - interes, 2);

                // Ajuste para la última cuota (evitar centavos residuales)
                if (i == plazoMeses)
                {
                    capital = saldo;
                    cuotaMensual = capital + interes;
                }

                DateTime fechaVencimiento = fechaInicio.AddMonths(i);
                decimal saldoFinal = saldo - capital;

                dt.Rows.Add(i, fechaVencimiento, saldo, capital, interes, cuotaMensual, saldoFinal);

                saldo = saldoFinal;
            }

            return dt;
        }
    }
}