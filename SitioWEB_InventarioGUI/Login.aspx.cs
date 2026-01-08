using Inventario_BE;
using Inventario_BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SitioWEB_InventarioGUI
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                String Usu_registro = txtUsername.Text.Trim();
                String clave = txtPassword.Text.Trim();

               
                UsuarioBL objUsuarioBL = new UsuarioBL();
                UsuarioBE objusuarioBE = objUsuarioBL.ConsultarUsuario(Usu_registro, clave);

                if (objusuarioBE != null && objusuarioBE.Usu_registro != null)
                {
                    Session["usuario"] = objusuarioBE.Usu_registro;
                    Session["nivel_usuario"] = objusuarioBE.nivel_usuario;
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    ErrorMessage.Text = "<div class='alert alert-danger' role='alert'>Usuario o contraseña incorrectos</div>";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = "<div class='alert alert-danger' role='alert'>" + ex.Message + "</div>";
            }
        }
    }
}