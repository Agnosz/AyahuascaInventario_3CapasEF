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
    public partial class WebOrdenProveedor : System.Web.UI.Page
    {
        OrdenBL objOrden = new OrdenBL();
        ProveedorOrdenBE objProvOrden = new ProveedorOrdenBE();
        ProveedorBL objProveedor = new ProveedorBL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["nivel_usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            int nivel = Convert.ToInt32(Session["nivel_usuario"]);
            if (nivel != 1 && nivel != 2)
            {
                Response.Write("<script>alert('No tienes los permisos suficientes para visitar esta página');window.location='Default.aspx';</script>");
                Response.End();
                return;
            }
            try
            {
                if(Page.IsPostBack == false)
                {

                } 

            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {

            try
            {
                System.Threading.Thread.Sleep(2000);

                // Consultamos proveedor
                objProvOrden = objProveedor.ConsultarProveedor(Convert.ToInt32(txtCodProveedor.Text.Trim()));

                if (objProvOrden == null)
                {
                    LimpiarDatos(this);
                    throw new Exception("Proveedor no existe.");
                }
                else
                {
                    
                    txtRazonSocial.Text = objProvOrden.Raz_soc_prv;
                    txtRUC.Text = objProvOrden.Ruc_Prv;
                    txtestadoProveedor.Text = objProvOrden.Estado;
                    txtCorreo.Text = objProvOrden.Correo_prov;
                    txtContacto.Text = objProvOrden.Contacto_prov;

                   
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void CargarDatos()
        {
            try
            {
                string codProveedor = txtCodProveedor.Text.Trim();

                if (string.IsNullOrEmpty(codProveedor))
                    throw new Exception("Debe ingresar un código de proveedor.");

                
                List<OrdenBE> listaOrdenes = objOrden.ListarOrdenesPorProveedor(codProveedor);

                
                grvOrdenesProveedor.DataSource = listaOrdenes;
                grvOrdenesProveedor.DataBind();

                if (listaOrdenes.Count == 0)
                    lblMensaje.Text = "No se encontraron órdenes para el proveedor.";
                else
                    lblMensaje.Text = "Órdenes encontradas: " + listaOrdenes.Count.ToString();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar órdenes: " + ex.Message;
            }
        }

        protected void LimpiarDatos(Control _control)
        {
            foreach (Control miControl in _control.Controls)
            {
                if (miControl is TextBox)
                {
                    ((TextBox)miControl).Text = String.Empty;
                }

                if (miControl.Controls.Count > 0)
                {
                    LimpiarDatos(miControl);
                }
            }

            grvOrdenesProveedor.DataSource = null;
            grvOrdenesProveedor.DataBind();
            lblMensaje.Text = "";
        }

        protected void grvOrdenesProveedor_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            grvOrdenesProveedor.PageIndex = e.NewPageIndex;
            CargarDatos();
        }
    }
}