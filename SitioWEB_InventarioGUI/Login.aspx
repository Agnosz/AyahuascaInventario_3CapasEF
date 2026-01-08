<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SitioWEB_InventarioGUI.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body class="login-page">
     <!-- Bootstrap CSS -->
 <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
  <link href="Css/styles.css" rel="stylesheet" type="text/css" />  
    <style type="text/css">
    /* Solo para la página de login, forzamos que los labels sean blancos */
    .login-page .form-label {
        color: #fff !important;
    }
</style>
     <!-- Bootstrap JavaScript (requiere jQuery y Popper.js) -->
 <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
 <script src="https://cdn.jsdelivr.net/npm/popper.js@1.16.1/dist/umd/popper.min.js"></script>
 <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>

  <form id="form1" runat="server">
  <div class="login-card">
    <h4>Iniciar Sesión</h4>
    <asp:Literal ID="ErrorMessage" runat="server" EnableViewState="False" />
    <asp:Panel ID="LoginPanel" runat="server">
      <div class="mb-3">
        <label for="txtUsername" class="form-label">Usuario</label>
        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Ingrese su usuario" />
      </div>
      <div class="mb-3">
        <label for="txtPassword" class="form-label">Contraseña</label>
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Ingrese su contraseña" />
      </div>
      <div class="d-grid">
        <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-login" Text="Ingresar" OnClick="btnLogin_Click" />
      </div>
    </asp:Panel>
  </div>
</form>

</body>
</html>
