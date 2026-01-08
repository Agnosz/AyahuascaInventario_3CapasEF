using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Inventario_BE;
using Inventario_BL;
using System.Data;

namespace SitioWEB_InventarioGUI
{
    public partial class WebOrdenPaginada : System.Web.UI.Page
    {
        OrdenBL objOrden = new OrdenBL();
        EmpleadoBL objEmpleado = new EmpleadoBL();
        ProveedorBL objProveedor = new ProveedorBL();

        String strTextPagina;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsPostBack == false)
                {

                    LlenarCombos();

                    
                    Filtrar(false);

                }

            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void LlenarCombos()
        {
            
            cboProveedor.DataSource = objProveedor.ListarProveedores();
            cboProveedor.DataTextField = "Raz_soc_proveedor";
            cboProveedor.DataValueField = "ID_Proveedor";
            cboProveedor.DataBind();

            
            cboEmpleado.DataSource = objEmpleado.ListarEmpleados();
            cboEmpleado.DataTextField = "Nom_Empleado";
            cboEmpleado.DataValueField = "ID_empleado";
            cboEmpleado.DataBind();
        }

        private void Filtrar(Boolean blnFlag)
        {
            Int16 pagina = 0;
            Int16 intsize = 20;
            Int16 intnumpag;

            string idProveedor = cboProveedor.SelectedValue == "X" ? "" : cboProveedor.SelectedValue;
            string idEmpleado = cboEmpleado.SelectedValue == "X" ? "" : cboEmpleado.SelectedValue;

            if (blnFlag)
            {
                strTextPagina = cboPaginas.SelectedItem.ToString();
                pagina =(short)(Convert.ToInt16(strTextPagina) - 1);
            }

           
            grvOrdenes.DataSource = objOrden.ListarOrdenes_Paginacion(idProveedor, idEmpleado, pagina);
            grvOrdenes.DataBind();


            Int16 intNumPaginas = objOrden.NumPag_ListarOrdenes_Paginacion(idProveedor, idEmpleado);

            
            string strValue = cboPaginas.Text;
            cboPaginas.Items.Clear();

            if (intNumPaginas == 0)
            {
                cboPaginas.Items.Add("0");
                cboPaginas.SelectedIndex = 0;
            }
            else
            {

                for (int i = 1; i <= intNumPaginas; i++)
                    cboPaginas.Items.Add(i.ToString());
            }

            if (blnFlag)
            {
                cboPaginas.Text = strValue;
            }

            System.Threading.Thread.Sleep(1000); 
        }



        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            Filtrar(false);
        }

        protected void cboPaginas_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrar(true);
        }
    }
}