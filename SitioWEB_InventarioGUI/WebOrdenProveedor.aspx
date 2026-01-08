<%@ Page Title="" Language="C#" MasterPageFile="~/MasterProyecto.Master" AutoEventWireup="true" CodeBehind="WebOrdenProveedor.aspx.cs" Inherits="SitioWEB_InventarioGUI.WebOrdenProveedor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Consulta de ordenes de proveedor</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 style="text-align:center; margin-bottom:20px;">Órdenes de Proveedor</h2>

    <table style="width:100%; margin-bottom:20px;">
        <tr>
            <td><strong>Código de proveedor:</strong></td>
            <td>
                <asp:TextBox ID="txtCodProveedor" runat="server" Width="150px"></asp:TextBox>
            </td>
            <td><strong>Estado Prov:</strong></td> 
            <td>
                   <asp:TextBox ID="txtestadoProveedor" runat="server" Width="150px" ReadOnly="True"></asp:TextBox>
            </td>
            <td rowspan="3">
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="btn btn-filtrar w-100" OnClick="btnConsultar_Click" />
            </td>
        </tr>
          <tr>
        <td colspan="5">
           
        </td>
    </tr>
        <tr>
            <td><strong>Razón Social:</strong></td>
            <td>
                <asp:TextBox ID="txtRazonSocial" runat="server" Width="300px" ReadOnly="true"></asp:TextBox>
            </td>
            <td><strong>Correo:</strong></td>
            <td>
                <asp:TextBox ID="txtCorreo" runat="server" Width="300px" ReadOnly="true"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td><strong>RUC:</strong></td>
            <td>
                <asp:TextBox ID="txtRUC" runat="server" Width="150px" ReadOnly="true"></asp:TextBox>
            </td>
            <td><strong>Contacto:</strong></td>
            <td>
                <asp:TextBox ID="txtContacto" runat="server" Width="150px" ReadOnly="true"></asp:TextBox>
            </td>
        </tr>
    </table>

     <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
   <asp:GridView ID="grvOrdenesProveedor" 
              runat="server" 
              AutoGenerateColumns="False" 
              CssClass="table table-bordered table-hover grid-custom"
              Width="100%" 
              OnPageIndexChanging="grvOrdenesProveedor_PageIndexChanging"
              AllowPaging="True" 
              PageSize="5">
    <Columns>
        <asp:BoundField DataField="Num_orden_de_pedido" HeaderText="N° Orden de Pedido" />
        <asp:BoundField DataField="Tot_orden_de_pedido" HeaderText="Total Orden Pedido" DataFormatString="{0:C}" />
        <asp:BoundField DataField="Fec_orden_de_pedido" HeaderText="Fecha de Orden" DataFormatString="{0:dd/MM/yyyy}" />
        <asp:BoundField DataField="Nom_producto" HeaderText="Producto" />
        <asp:BoundField DataField="Prec_costo_producto" HeaderText="Costo Producto" DataFormatString="{0:C}" />
    </Columns>
</asp:GridView>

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
        var btn = document.getElementById('<%= btnConsultar.ClientID %>');
        if (btn) {
            btn.onclick = function () {
                showLoading();
                
                return true;
            };
        }
    });
</script>


</asp:Content>
