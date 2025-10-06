<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BusquedaPagos.aspx.cs" 
    Inherits="SistemaPrestamos.BusquedaPagos" %>
<%@ Register Assembly="Ext.Net" Namespace="Ext.Net" TagPrefix="ext" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Búsqueda y Pago de Cuotas</title>
    <style>
        .estado-pendiente { background-color: #fff3cd !important; }
        .estado-vencido { background-color: #f8d7da !important; }
        .estado-pagado { background-color: #d4edda !important; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <ext:ResourceManager ID="ResourceManager1" runat="server" />
        
        <ext:Viewport ID="Viewport1" runat="server" Layout="border">
            <Items>
                <ext:Panel ID="MainPanel" runat="server" Region="Center" 
                    Title="Búsqueda y Pago de Cuotas Pendientes/Vencidas" 
                    Padding="10">
                    <TopBar>
                        <ext:Toolbar runat="server">
                            <Items>
                                <ext:ToolbarTextItem runat="server" Text="Buscar por Documento:" />
                                <ext:ToolbarSpacer runat="server" Width="10" />
                                <ext:TextField ID="txtBuscarDocumento" runat="server" 
                                    EmptyText="Ingrese número de documento" 
                                    Width="250">
                                    <Listeners>
                                        <SpecialKey Handler="if (e.getKey() == e.ENTER) { #{btnBuscar}.fireEvent('click'); }" />
                                    </Listeners>
                                </ext:TextField>
                                <ext:ToolbarSpacer runat="server" Width="10" />
                                <ext:Button ID="btnBuscar" runat="server" 
                                    Text="Buscar" 
                                    Icon="Magnifier">
                                    <DirectEvents>
                                        <Click OnEvent="BuscarCuotas">
                                            <EventMask ShowMask="true" Msg="Buscando cuotas..." />
                                        </Click>
                                    </DirectEvents>
                                </ext:Button>
                                <ext:ToolbarFill runat="server" />
                                <ext:Button ID="btnImprimir" runat="server" 
                                    Text="Imprimir Préstamos" 
                                    Icon="Printer"
                                    Disabled="true"
                                    UI="Success"
                                    Scale="Medium">
                                    <Listeners>
                                        <AfterRender Handler="this.setTooltip('Generar PDF del listado de préstamos');" />
                                    </Listeners>
                                    <DirectEvents>
                                        <Click OnEvent="GenerarReporte">
                                            <EventMask ShowMask="true" Msg="Generando PDF..." />
                                        </Click>
                                    </DirectEvents>
                                </ext:Button>
                            </Items>
                        </ext:Toolbar>
                    </TopBar>
                    <Items>
                        <%-- Panel de Información del Cliente --%>
                        <ext:Panel ID="pnlInfoCliente" runat="server" 
                            Title="Información del Cliente" 
                            Padding="10" 
                            Hidden="true"
                            MarginSpec="0 0 10 0"
                            BodyStyle="background-color: #f0f8ff;">
                            <Items>
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:DisplayField ID="dfCliente" runat="server" 
                                            FieldLabel="Cliente" 
                                            LabelWidth="100"
                                            Width="400"
                                            MarginSpec="0 20 0 0" />
                                        
                                        <ext:DisplayField ID="dfDocumento" runat="server" 
                                            FieldLabel="Documento" 
                                            LabelWidth="100"
                                            Width="250"
                                            MarginSpec="0 20 0 0" />
                                        
                                        <ext:DisplayField ID="dfTotalCuotas" runat="server" 
                                            FieldLabel="Total Cuotas" 
                                            LabelWidth="100"
                                            Width="200" />
                                    </Items>
                                </ext:Container>
                            </Items>
                        </ext:Panel>
                        
                        <%-- Grid de Cuotas --%>
                        <ext:GridPanel ID="gridCuotas" runat="server" 
                            Height="450">
                            <Store>
                                <ext:Store ID="storeCuotas" runat="server">
                                    <Model>
                                        <ext:Model runat="server" IDProperty="CRO_ID">
                                            <Fields>
                                                <ext:ModelField Name="CRO_ID" Type="Int" />
                                                <ext:ModelField Name="PRE_ID" Type="Int" />
                                                <ext:ModelField Name="PRE_TIPO_PRESTAMO" />
                                                <ext:ModelField Name="CRO_NRO_CUOTA" Type="Int" />
                                                <ext:ModelField Name="CRO_FECHA_VENCIMIENTO" Type="Date" />
                                                <ext:ModelField Name="CRO_CUOTA" Type="Float" />
                                                <ext:ModelField Name="CRO_ESTADO" />
                                                <ext:ModelField Name="ESTADO_REAL" />
                                                <ext:ModelField Name="DIAS_MORA" Type="Int" />
                                            </Fields>
                                        </ext:Model>
                                    </Model>
                                </ext:Store>
                            </Store>
                            <ColumnModel>
                                <Columns>
                                    <ext:Column runat="server" Text="Préstamo ID" DataIndex="PRE_ID" Width="100" Align="Center" />
                                    <ext:Column runat="server" Text="Tipo Préstamo" DataIndex="PRE_TIPO_PRESTAMO" Width="150" />
                                    <ext:Column runat="server" Text="Nro Cuota" DataIndex="CRO_NRO_CUOTA" Width="80" Align="Center" />
                                    <ext:DateColumn runat="server" Text="F. Vencimiento" DataIndex="CRO_FECHA_VENCIMIENTO" 
                                        Width="120" Format="dd/MM/yyyy" />
                                    <ext:Column runat="server" Text="Monto Cuota (S/)" DataIndex="CRO_CUOTA" 
                                        Width="130" Align="End">
                                        <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                    </ext:Column>
                                    <ext:Column runat="server" Text="Estado" DataIndex="ESTADO_REAL" Width="100" Align="Center">
                                        <Renderer Handler="
                                            if (value == 'VENCIDO') {
                                                return '<span style=&quot;color:red;font-weight:bold;padding:3px 8px;background-color:#f8d7da;border-radius:3px;&quot;>' + value + '</span>';
                                            } else if (value == 'PENDIENTE') {
                                                return '<span style=&quot;color:orange;font-weight:bold;padding:3px 8px;background-color:#fff3cd;border-radius:3px;&quot;>' + value + '</span>';
                                            }
                                            return value;
                                        " />
                                    </ext:Column>
                                    <ext:Column runat="server" Text="Días Mora" DataIndex="DIAS_MORA" Width="100" Align="Center">
                                        <Renderer Handler="
                                            if (value > 0) {
                                                return '<span style=&quot;color:red;font-weight:bold;font-size:14px;&quot;>' + value + '</span>';
                                            }
                                            return '<span style=&quot;color:green;&quot;>-</span>';
                                        " />
                                    </ext:Column>
                                    <ext:CommandColumn runat="server" Width="120" Align="Center">
                                        <Commands>
                                            <ext:GridCommand Icon="MoneyDollar" CommandName="Pagar" Text="">
                                                <ToolTip Text="Pagar Cuota" />
                                            </ext:GridCommand>
                                        </Commands>
                                        <Listeners>
                                            <Command Handler="
                                                if (command == 'Pagar') {
                                                    #{WindowPago}.show();
                                                    var cro = record.get('CRO_ID');
                                                    var monto = record.get('CRO_CUOTA');
                                                    var cuota = record.get('CRO_NRO_CUOTA');
                                                    var preId = record.get('PRE_ID');
                                                    var tipo = record.get('PRE_TIPO_PRESTAMO');
                                                    if (cro != null) { #{txtCuotaId}.setValue(cro); }
                                                    if (monto != null) { #{txtMontoCuota}.setValue(Ext.util.Format.number(monto, '0,0.00')); #{txtMontoPagar}.setValue(monto); #{hdMontoCuota}.setValue(monto); }
                                                    if (cuota != null) { #{dfNroCuota}.setValue(cuota); }
                                                    if (preId != null) { #{dfPrestamoId}.setValue(preId); }
                                                    if (tipo) { #{dfTipoPrestamo}.setValue(tipo); }
                                                }
                                            " />
                                        </Listeners>
                                    </ext:CommandColumn>
                                </Columns>
                            </ColumnModel>
                            <SelectionModel>
                                <ext:RowSelectionModel runat="server" Mode="Single" />
                            </SelectionModel>
                            
                            <BottomBar>
                                <ext:StatusBar runat="server">
                                    <Items>
                                        <ext:ToolbarTextItem runat="server" 
                                            Text="Seleccione una cuota y haga clic en el botón de pago para registrar el pago" />
                                    </Items>
                                </ext:StatusBar>
                            </BottomBar>
                        </ext:GridPanel>
                    </Items>
                </ext:Panel>
            </Items>
        </ext:Viewport>
        
        <%-- Ventana para ver PDF (moderna, responsiva) --%>
        <ext:Window ID="wndPdf" runat="server"
            Title="Reporte de Préstamos"
            Width="900" Height="650"
            Modal="true" Hidden="true"
            Layout="FitLayout"
            Closable="true"
            Icon="Report">
            <Items>
                <ext:Component runat="server" ID="pdfViewer" AutoEl="iframe" />
            </Items>
        </ext:Window>

        <%-- Ventana Modal para Pago --%>
        <ext:Window ID="WindowPago" runat="server" 
            Title="Registrar Pago de Cuota" 
            Width="450" 
            Height="350" 
            Modal="true" 
            Hidden="true"
            Layout="FormLayout"
            Padding="15"
            Icon="MoneyDollar">
            <Items>
                <ext:Hidden ID="txtCuotaId" runat="server" />
                <ext:Hidden ID="hdMontoCuota" runat="server" />
                
                <ext:DisplayField ID="dfPrestamoId" runat="server" 
                    FieldLabel="Préstamo ID" 
                    LabelWidth="150"
                    FieldStyle="font-weight:bold;" />
                
                <ext:DisplayField ID="dfTipoPrestamo" runat="server" 
                    FieldLabel="Tipo Préstamo" 
                    LabelWidth="150" />
                
                <ext:DisplayField ID="dfNroCuota" runat="server" 
                    FieldLabel="Nro. Cuota" 
                    LabelWidth="150"
                    FieldStyle="font-weight:bold;font-size:14px;" />
                
                <ext:DisplayField ID="txtMontoCuota" runat="server" 
                    FieldLabel="Monto Cuota (S/)" 
                    LabelWidth="150"
                    FieldStyle="font-weight:bold;color:blue;font-size:16px;" />
                
                <ext:NumberField ID="txtMontoPagar" runat="server" 
                    FieldLabel="Monto a Pagar (S/)" 
                    LabelWidth="150"
                    AllowBlank="false"
                    MinValue="0"
                    DecimalPrecision="2"
                    FieldStyle="font-size:14px;" />
                
                <ext:DateField ID="dtFechaPago" runat="server" 
                    FieldLabel="Fecha Pago" 
                    LabelWidth="150"
                    Format="dd/MM/yyyy"
                    AllowBlank="false" />
            </Items>
            <Buttons>
                <ext:Button ID="btnConfirmarPago" runat="server" 
                    Text="Confirmar Pago" 
                    Icon="Accept"
                    Scale="Large">
                    <DirectEvents>
                        <Click OnEvent="ConfirmarPago">
                            <EventMask ShowMask="true" Msg="Procesando pago..." />
                        </Click>
                    </DirectEvents>
                </ext:Button>
                <ext:Button ID="btnCancelar" runat="server" 
                    Text="Cancelar" 
                    Icon="Cancel"
                    Scale="Large">
                    <Listeners>
                        <Click Handler="#{WindowPago}.hide();" />
                    </Listeners>
                </ext:Button>
            </Buttons>
        </ext:Window>
    </form>
</body>
</html>