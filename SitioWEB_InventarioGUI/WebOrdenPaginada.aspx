<%@ Page Title="" Language="C#" MasterPageFile="~/MasterProyecto.Master" AutoEventWireup="true" CodeBehind="WebOrdenPaginada.aspx.cs" Inherits="SitioWEB_InventarioGUI.WebOrdenPaginada" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Listar Ordendes Pedidos</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     
        <div class="tituloForm">
            Listado paginado de Órdenes de Pedido
        </div>

        <div class="row mb-3">
            <div class="col-md-5">
                <label for="cboProveedor" class="form-label">Seleccione proveedor:</label>
                <asp:DropDownList ID="cboProveedor" runat="server" CssClass="form-select rounded" AppendDataBoundItems="True">
                    <asp:ListItem Text="--- Todos ---" Value="X"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-5">
                <label for="cboEmpleado" class="form-label">Seleccione empleado:</label>
                <asp:DropDownList ID="cboEmpleado" runat="server" CssClass="form-select rounded" AppendDataBoundItems="True">
                    <asp:ListItem Text="--- Todos ---" Value="X"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2 d-flex align-items-end">
                <asp:Button ID="btnFiltrar" runat="server" CssClass="btn btn-filtrar w-100" Text="Filtrar" OnClick="btnFiltrar_Click" />
            </div>
        </div>

        <div class="mb-3">
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger fw-bold"></asp:Label>
        </div>

       <asp:GridView ID="grvOrdenes" runat="server" AutoGenerateColumns="False"
      CssClass="table table-bordered table-hover grid-custom"
      ShowHeaderWhenEmpty="True" GridLines="None" Width="100%">
    <Columns>
        <asp:BoundField DataField="Num_orden_de_pedido" HeaderText="Nro. Orden" />
        <asp:BoundField DataField="Fec_orden_de_pedido" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
        <asp:BoundField DataField="Tot_orden_de_pedido" HeaderText="Total (S/.)" DataFormatString="{0:N2}" />
        
        <asp:BoundField DataField="Raz_soc_proveedor" HeaderText="Proveedor" />
        <asp:BoundField DataField="RUC_proveedor" HeaderText="RUC Proveedor" />
        <asp:BoundField DataField="Nom_empleado" HeaderText="Empleado" />
        <asp:BoundField DataField="Num_documento_identidad_empleado" HeaderText="DNI Empleado" />
    </Columns>
</asp:GridView>

        <div class="row">
            <div class="col-md-2">
                <asp:DropDownList ID="cboPaginas" runat="server" CssClass="form-select rounded DropDownList" AutoPostBack="True" OnSelectedIndexChanged="cboPaginas_SelectedIndexChanged" >
                </asp:DropDownList>
            </div>
        </div>

        <!-- esta parte es el overlay de carga -->
<div id="loadingOverlay" style="display:none;position:fixed;top:0;left:0;width:100vw;height:100vh;z-index:2000;background:rgba(44,24,16,0.35);backdrop-filter:blur(2px);justify-content:center;align-items:center;">
    <div style="background:#fff;padding:2rem 2.5rem;border-radius:16px;box-shadow:0 4px 24px rgba(0,0,0,0.18);display:flex;flex-direction:column;align-items:center;">
        <div class="spinner-border text-warning" style="width:3rem;height:3rem;" role="status">
            <span class="visually-hidden">Cargando...</span>
        </div>
        <div style="margin-top:1rem;color:#6b4423;font-weight:bold;">Cargando, por favor espere...</div>
    </div>
</div>

<script type="text/javascript">
    // muestra ek overlay al hacer click en el boton
    function showLoading() {
        document.getElementById('loadingOverlay').style.display = 'flex';
    }

    // ocultar el overlay al cargar la pagina
    window.onload = function () {
        document.getElementById('loadingOverlay').style.display = 'none';
    };

    // esto asocia el evento al boton "consultar"
    window.addEventListener('DOMContentLoaded', function () {
        var btn = document.getElementById('<%= btnFiltrar.ClientID %>');
        if (btn) {
            btn.onclick = function () {
                showLoading();
                
                return true;
            };
        }
    });
</script>
   
</asp:Content>
