# SistemaPrestamos

Objetivo
- Aplicación WebForms para registrar clientes y préstamos, gestionar cuotas (búsqueda, pago) y generar reportes en PDF (Crystal Reports).

Configuración
- Web.config
  - connectionStrings: OracleDB (cadena de conexión a Oracle).
  - appSettings: CrystalReportPath (opcional) ruta absoluta del .rpt.

Navegación principal
- BusquedaPagos.aspx
  - Buscar cuotas por documento, pagar cuotas, imprimir reporte PDF.

Archivos y responsabilidades

UI / Pages
- BusquedaPagos.aspx
  - Vista Ext.NET: Toolbar de búsqueda, GridPanel de cuotas, ventana modal de pago, ventana visor PDF.
  - Comando “Pagar” abre modal y precarga campos; usa hdMontoCuota para monto sin formato.
- BusquedaPagos.aspx.cs
  - Page_Load: inicializa fecha y soporta ?doc= para búsqueda automática.
  - BuscarCuotas: valida documento, llama a DAL, pinta datos cliente, enlaza grid, maneja “sin resultados”.
  - ConfirmarPago: valida montos (cultura invariante), registra pago vía DAL y actualiza grid.
  - GenerarReporte: obtiene datos y llama a Crystal en modo PUSH.
  - Helpers: ObtenerDocumentoONotificar, RellenarInfoCliente, VincularCuotasAGrid, MostrarSinResultados, CalcularTotales, DesconectarConexionesCrystal.

Reportes
- Reportes/ReportePrestamos.rpt
  - Debe usar tabla ReportePrestamos (coincide con el nombre de DataTable).
  - El código desconecta cualquier conexión embebida y establece SetDataSource(DataSet).

DAL (Data Access Layer)
- DAL/ConexionOracle.cs
  - ObtenerConexion(): retorna OracleConnection desde Web.config (OracleDB).
  - ProbarConexion(): abre/cierra para validar.
- DAL/ClienteDAL.cs
  - RegistrarCliente(Cliente): SP_REGISTRAR_CLIENTE, bind por nombre, maneja p_resultado y retorna p_cli_id.
  - BuscarPorDocumento(string): SELECT directo a CLIENTES y mapea a Cliente.
  - Entidad Cliente con NombreCompleto calculado.
- DAL/PrestamoDAL.cs
  - RegistrarPrestamo(Prestamo): SP_REGISTRAR_PRESTAMO, retorna p_pre_id.
  - ObtenerCronograma(int): SP_OBTENER_CRONOGRAMA, retorna RefCursor en DataTable.
  - ObtenerPrestamosCliente(int): SP_OBTENER_PRESTAMOS_CLIENTE.
  - BuscarCuotasPendientes(string): SP_BUSCAR_CUOTAS_PENDIENTES (usa p_cursor).
  - PagarCuota(int, decimal): SP_PAGAR_CUOTA, retorna mensaje en p_resultado.
  - ObtenerDatosReporte(string): SP_REPORTE_PRESTAMOS.
  - Entidad Prestamo con campos de negocio (monto, tasas, plazos, etc.).
- DAL/OperacionesDAL.cs
  - RegistrarClienteYPrestamo(Cliente, Prestamo): transacción para alta de cliente y préstamo, rollback en error.

