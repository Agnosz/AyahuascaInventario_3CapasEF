<%@ Page Title="" Language="C#" MasterPageFile="~/MasterProyecto.Master" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="SitioWEB_InventarioGUI.Logout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex flex-column justify-content-center align-items-center" style="min-height: 60vh;">
        <span class="tituloForm mb-4 text-center">GRACIAS...VUELVA PRONTO</span>
        <asp:Button ID="btnFinSesion" runat="server" Text="Fin de sesión" CssClass="btn btn-filtrar mb-3" OnClick="btnFinSesion_Click" />
        <asp:Label ID="lblMensaje" runat="server" Font-Bold="True" Font-Names="Arial" Font-Size="10pt" ForeColor="Red" CssClass="labelErrores"></asp:Label>
    </div>
</asp:Content>