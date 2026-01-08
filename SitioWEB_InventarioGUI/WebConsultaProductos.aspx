<%@ Page Title="Consulta de Productos" Language="C#" MasterPageFile="~/MasterProyecto.Master" AutoEventWireup="true" CodeBehind="WebConsultaProductos.aspx.cs" Inherits="SitioWEB_InventarioGUI.WebConsultaProductos" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <title>Consulta de Productos</title>
    <!-- style.css ya está referenciado en el master page -->
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="mb-4">
        <h2 class="titulo-seccion">Productos Bajo de Stock</h2>
<asp:GridView ID="gridBajoStock" runat="server" AutoGenerateColumns="False"
    DataKeyNames="ID_Producto,Stk_actual,Pre_producto"
    CssClass="table table-bordered table-hover grid-custom"
    ShowHeaderWhenEmpty="True" GridLines="None" Width="100%">
    <Columns>
        <asp:TemplateField>
            <ItemStyle CssClass="checkbox-column" Width="50px" />
            <HeaderStyle Width="50px" />
            <ItemTemplate>
                <asp:CheckBox ID="chkSeleccionar" runat="server" />
            </ItemTemplate>
            <HeaderTemplate>
                Seleccionar
            </HeaderTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="ID_Producto" HeaderText="ID del Producto"
            ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px" HeaderStyle-Width="150px" />
        <asp:BoundField DataField="Nom_producto" HeaderText="Nombre del producto" />
        <asp:BoundField DataField="Pre_producto" HeaderText="Precio del producto"
            DataFormatString="S/ {0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="120px" HeaderStyle-Width="190px" />
        <asp:BoundField DataField="Stk_actual" HeaderText="Stock Actual"
            DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="90px" HeaderStyle-Width="130px" />
    </Columns>
</asp:GridView>
        <asp:Button ID="btnGenerarExcel" runat="server" Text="Generar Lista en Excel de productos para reponer"
            CssClass="btn btn-filtrar mt-3" OnClick="btnGenerarExcel_Click" />
    </div>
    <hr />
    <div class="mb-4">
        <div class="d-flex justify-content-center">
    <div class="card card-rotacion text-center my-3" style="min-width:320px;max-width:480px;">
        <div class="card-body">
            <h2 class="titulo-seccion mb-3" style="color:#fff;">Producto Con Mayor Rotación</h2>
            <asp:Label ID="lblProductoRotacion" runat="server" CssClass="rotacion-label" Font-Bold="true"></asp:Label>
        </div>
    </div>
</div>

<div id="descargaMensajeModal">
    <div class="modal-content">
        <i class="bi bi-info-circle-fill"></i>
        Tu descarga estará lista en breve...
    </div>
</div>
</div>

    </div>



<script type="text/javascript">
    window.addEventListener('DOMContentLoaded', function () {
        var btn = document.getElementById('<%= btnGenerarExcel.ClientID %>');
        var modal = document.getElementById('descargaMensajeModal');
        if (btn && modal) {
            btn.onclick = function () {
                modal.style.display = 'flex';
                setTimeout(function () {
                    modal.style.display = 'none';
                }, 2000);
                return true;
            };
        }
    });
</script>

</asp:Content>