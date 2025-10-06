<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistroCliente.aspx.cs" Inherits="SistemaPrestamos.RegistroCliente" %>
<%@ Register Assembly="Ext.Net" Namespace="Ext.Net" TagPrefix="ext" %>

<!DOCTYPE html>
<html>

<head runat="server">
    <title>Registro de Cliente y Préstamo</title>
</head>
<body>
    <form id="form1" runat="server">
        <ext:ResourceManager ID="ResourceManager1" runat="server" />
        
        <ext:Viewport ID="Viewport1" runat="server" Layout="border">
            <Items>
                <ext:Panel ID="MainPanel" runat="server" Region="Center" 
                    Title="Sistema de Gestión de Préstamos - Registro de Cliente" 
                    Padding="10" AutoScroll="true">
                    <Items>
                        <%-- DATOS DEL CLIENTE --%>
                        <ext:FieldSet ID="FieldSetCliente" runat="server" 
                            Title="DATOS DEL CLIENTE" 
                            DefaultAnchor="100%" Padding="10">
                            <Items>
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:ComboBox ID="cboTipoPersona" runat="server" 
                                            FieldLabel="Tipo Persona" 
                                            Width="300" MarginSpec="0 10 10 0"
                                            AllowBlank="false" Editable="false">
                                            <Items>
                                                <ext:ListItem Text="Persona Natural" Value="NATURAL" />
                                                <ext:ListItem Text="Microempresa" Value="JURIDICA" />
                                            </Items>
                                            <Listeners>
                                                <Select Handler="
                                                    if (this.getValue() == 'NATURAL') {
                                                        #{txtNombres}.enable();
                                                        #{txtApellidoPaterno}.enable();
                                                        #{txtApellidoMaterno}.enable();
                                                        #{txtRazonSocial}.disable().setValue('');
                                                    } else {
                                                        #{txtNombres}.disable().setValue('');
                                                        #{txtApellidoPaterno}.disable().setValue('');
                                                        #{txtApellidoMaterno}.disable().setValue('');
                                                        #{txtRazonSocial}.enable();
                                                    }
                                                " />
                                            </Listeners>
                                        </ext:ComboBox>
                                        
                                        <ext:ComboBox ID="cboTipoDocumento" runat="server" 
                                            FieldLabel="Tipo Documento" 
                                            Width="250" MarginSpec="0 10 10 0"
                                            AllowBlank="false" Editable="false">
                                            <Items>
                                                <ext:ListItem Text="DNI" Value="DNI" />
                                                <ext:ListItem Text="RUC" Value="RUC" />
                                                <ext:ListItem Text="Carnet Extranjería" Value="CE" />
                                            </Items>
                                        </ext:ComboBox>
                                        
                                        <ext:TextField ID="txtNroDocumento" runat="server" 
                                            FieldLabel="Nro Documento" 
                                            Width="300" MarginSpec="0 0 10 0"
                                            AllowBlank="false" />
                                    </Items>
                                </ext:Container>
                                
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:TextField ID="txtNombres" runat="server" 
                                            FieldLabel="Nombres" 
                                            Width="300" MarginSpec="0 10 10 0" />
                                        
                                        <ext:TextField ID="txtApellidoPaterno" runat="server" 
                                            FieldLabel="Apellido Paterno" 
                                            Width="300" MarginSpec="0 10 10 0" />
                                        
                                        <ext:TextField ID="txtApellidoMaterno" runat="server" 
                                            FieldLabel="Apellido Materno" 
                                            Width="300" MarginSpec="0 0 10 0" />
                                    </Items>
                                </ext:Container>
                                
                                <ext:TextField ID="txtRazonSocial" runat="server" 
                                    FieldLabel="Razón Social" 
                                    Anchor="100%" MarginSpec="0 0 10 0"
                                    Disabled="true" />
                                
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:TextField ID="txtDireccion" runat="server" 
                                            FieldLabel="Dirección" 
                                            Width="500" MarginSpec="0 10 10 0"
                                            AllowBlank="false" />
                                        
                                        <ext:TextField ID="txtTelefono" runat="server" 
                                            FieldLabel="Teléfono" 
                                            Width="250" MarginSpec="0 10 10 0"
                                            AllowBlank="false" />
                                        
                                        <ext:TextField ID="txtEmail" runat="server" 
                                            FieldLabel="Email" 
                                            Width="300" MarginSpec="0 0 10 0"
                                            Vtype="email" />
                                    </Items>
                                </ext:Container>
                            </Items>
                        </ext:FieldSet>
                        
                        <%-- DATOS DEL PRÉSTAMO --%>
                        <ext:FieldSet ID="FieldSetPrestamo" runat="server" 
                            Title="DATOS DEL PRÉSTAMO" 
                            DefaultAnchor="100%" Padding="10" MarginSpec="10 0 0 0">
                            <Items>
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:ComboBox ID="cboTipoPrestamo" runat="server" 
                                            FieldLabel="Tipo Préstamo" 
                                            Width="300" MarginSpec="0 10 10 0"
                                            AllowBlank="false" Editable="false">
                                            <Items>
                                                <ext:ListItem Text="Personal" Value="PERSONAL" />
                                                <ext:ListItem Text="Vehicular" Value="VEHICULAR" />
                                                <ext:ListItem Text="Hipotecario" Value="HIPOTECARIO" />
                                                <ext:ListItem Text="Microempresa" Value="MICROEMPRESA" />
                                            </Items>
                                        </ext:ComboBox>
                                        
                                        <ext:NumberField ID="txtMonto" runat="server" 
                                            FieldLabel="Monto (S/)" 
                                            Width="250" MarginSpec="0 10 10 0"
                                            AllowBlank="false" 
                                            MinValue="100" 
                                            DecimalPrecision="2" />
                                        
                                        <ext:NumberField ID="txtTasaInteres" runat="server" 
                                            FieldLabel="Tasa Anual (%)" 
                                            Width="200" MarginSpec="0 10 10 0"
                                            AllowBlank="false" 
                                            MinValue="0" 
                                            MaxValue="100"
                                            DecimalPrecision="2" />
                                        
                                        <ext:NumberField ID="txtPlazoMeses" runat="server" 
                                            FieldLabel="Plazo (meses)" 
                                            Width="200" MarginSpec="0 0 10 0"
                                            AllowBlank="false" 
                                            MinValue="1" 
                                            MaxValue="360"
                                            DecimalPrecision="0" />
                                    </Items>
                                </ext:Container>
                                
                                <ext:DateField ID="dtFechaDesembolso" runat="server" 
                                    FieldLabel="Fecha Desembolso" 
                                    Width="300" MarginSpec="0 0 10 0"
                                    AllowBlank="false" 
                                    Format="dd/MM/yyyy" />
                                
                                <ext:Container runat="server" Layout="HBoxLayout">
                                    <Items>
                                        <ext:Button ID="btnGenerarCronograma" runat="server" 
                                            Text="Generar Cronograma" 
                                            Icon="Calculator" 
                                            Width="180" MarginSpec="10 10 0 0">
                                            <DirectEvents>
                                                <Click OnEvent="GenerarCronograma">
                                                    <EventMask ShowMask="true" Msg="Generando cronograma..." />
                                                </Click>
                                            </DirectEvents>
                                        </ext:Button>
                                        
                                        <ext:Button ID="btnGuardar" runat="server" 
                                            Text="Guardar Cliente y Préstamo" 
                                            Icon="Disk" 
                                            Width="200" MarginSpec="10 0 0 0">
                                            <DirectEvents>
                                                <Click OnEvent="GuardarClientePrestamo">
                                                    <EventMask ShowMask="true" Msg="Guardando..." />
                                                </Click>
                                            </DirectEvents>
                                        </ext:Button>

								<ext:Button ID="btnIrABusqueda" runat="server"
									Text="Ir a Búsqueda de Cuotas"
									Icon="ApplicationGo"
									Width="200" MarginSpec="10 0 0 10">
									<Listeners>
										<Click Handler="var doc = #{txtNroDocumento}.getValue(); window.location = 'BusquedaPagos.aspx' + (doc ? ('?doc=' + encodeURIComponent(doc)) : '');" />
									</Listeners>
								</ext:Button>
                                    </Items>
                                </ext:Container>
                            </Items>
                        </ext:FieldSet>
                        
                        <%-- CRONOGRAMA DE PAGOS --%>
                        <ext:FieldSet ID="FieldSetCronograma" runat="server" 
                            Title="CRONOGRAMA DE PAGOS" 
                            DefaultAnchor="100%" Padding="10" MarginSpec="10 0 0 0">
                            <Items>
                                <ext:GridPanel ID="gridCronograma" runat="server" 
                                    Height="350" 
                                    AutoScroll="true">
                                    <Store>
                                        <ext:Store ID="storeCronograma" runat="server">
                                            <Model>
                                                <ext:Model runat="server">
                                                    <Fields>
                                                        <ext:ModelField Name="NroCuota" Type="Int" />
                                                        <ext:ModelField Name="FechaVencimiento" Type="Date" />
                                                        <ext:ModelField Name="SaldoInicial" Type="Float" />
                                                        <ext:ModelField Name="Capital" Type="Float" />
                                                        <ext:ModelField Name="Interes" Type="Float" />
                                                        <ext:ModelField Name="Cuota" Type="Float" />
                                                        <ext:ModelField Name="SaldoFinal" Type="Float" />
                                                    </Fields>
                                                </ext:Model>
                                            </Model>
                                        </ext:Store>
                                    </Store>
                                    <ColumnModel>
                                        <Columns>
                                            <ext:Column runat="server" Text="Cuota" DataIndex="NroCuota" Width="60" Align="Center" />
                                            <ext:DateColumn runat="server" Text="F. Vencimiento" DataIndex="FechaVencimiento" 
                                                Width="120" Format="dd/MM/yyyy" />
                                            <ext:Column runat="server" Text="Saldo Inicial" DataIndex="SaldoInicial" 
                                                Width="120" Align="End">
                                                <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                            </ext:Column>
                                            <ext:Column runat="server" Text="Capital" DataIndex="Capital" 
                                                Width="120" Align="End">
                                                <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                            </ext:Column>
                                            <ext:Column runat="server" Text="Interés" DataIndex="Interes" 
                                                Width="120" Align="End">
                                                <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                            </ext:Column>
                                            <ext:Column runat="server" Text="Cuota" DataIndex="Cuota" 
                                                Width="120" Align="End">
                                                <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                            </ext:Column>
                                            <ext:Column runat="server" Text="Saldo Final" DataIndex="SaldoFinal" 
                                                Width="120" Align="End">
                                                <Renderer Fn="Ext.util.Format.numberRenderer('0,0.00')" />
                                            </ext:Column>
                                        </Columns>
                                    </ColumnModel>
                                </ext:GridPanel>
                            </Items>
                        </ext:FieldSet>
                    </Items>
                </ext:Panel>
            </Items>
        </ext:Viewport>
    </form>
</body>
</html>