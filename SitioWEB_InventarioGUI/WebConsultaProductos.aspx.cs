using Inventario_BE;
using Inventario_BL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SitioWEB_InventarioGUI
{
    public partial class WebConsultaProductos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // validación de acceso solo para los de nivel 1
            if (Session["nivel_usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            int nivel = Convert.ToInt32(Session["nivel_usuario"]);
            if (nivel != 1)
            {
                Response.Write("<script>alert('No tienes los permisos suficientes para visitar esta página');window.location='Default.aspx';</script>");
                Response.End();
                return;
            }
            if (!IsPostBack)
            {
                decimal umbralStock = 10;
                ProductoBL objProductoBL = new ProductoBL();
                var productosBajoStock = objProductoBL.ListarProductosBajoStock(umbralStock);
                gridBajoStock.DataSource = productosBajoStock;
                gridBajoStock.DataBind();

                var productoMayorRotacion = objProductoBL.ObtenerProductoMayorRotacion();
                lblProductoRotacion.Text = productoMayorRotacion != null
                    ? $"Producto: {productoMayorRotacion.Nom_producto}"
                    : "No hay información de rotación.";
            }
        }

        protected void btnGenerarExcel_Click(object sender, EventArgs e)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Grupo:_4");
            var productosSeleccionados = new List<ProductoBE>();
            for (int i = 0; i < gridBajoStock.Rows.Count; i++)
            {
                GridViewRow row = gridBajoStock.Rows[i];
                CheckBox chk = (CheckBox)row.FindControl("chkSeleccionar");
                if (chk != null && chk.Checked)
                {
                    int idProducto = 0;
                    decimal stock = 0;
                    decimal precio = 0;
                    object idObj = gridBajoStock.DataKeys[i]["ID_Producto"];
                    object stockObj = gridBajoStock.DataKeys[i]["Stk_actual"];
                    object precioObj = gridBajoStock.DataKeys[i]["Pre_producto"];
                    string nombre = row.Cells[2].Text;

                    if (idObj is int)
                        idProducto = (int)idObj;
                    else
                        int.TryParse(idObj?.ToString(), out idProducto);

                    if (stockObj is decimal)
                        stock = (decimal)stockObj;
                    else
                        decimal.TryParse(stockObj?.ToString(), out stock);

                    if (precioObj is decimal)
                        precio = (decimal)precioObj;
                    else
                        decimal.TryParse(precioObj?.ToString(), out precio);

                    productosSeleccionados.Add(new ProductoBE
                    {
                        ID_Producto = idProducto,
                        Nom_producto = nombre,
                        Stk_actual = stock,
                        Pre_producto = precio
                    });
                }
            }

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Productos a Reponer");
                ws.Cells[1, 1].Value = "ID Producto";
                ws.Cells[1, 2].Value = "Nombre";
                ws.Cells[1, 3].Value = "Precio";
                ws.Cells[1, 4].Value = "Stock Actual";
                ws.Row(1).Style.Font.Bold = true;

                int rowIndex = 2;
                foreach (var prod in productosSeleccionados)
                {
                    ws.Cells[rowIndex, 1].Value = prod.ID_Producto;
                    ws.Cells[rowIndex, 2].Value = prod.Nom_producto;
                    ws.Cells[rowIndex, 3].Value = prod.Pre_producto;
                    ws.Cells[rowIndex, 3].Style.Numberformat.Format = "\"S/\" #,##0.00";
                    ws.Cells[rowIndex, 4].Value = (int)prod.Stk_actual; // sin decimales
                    rowIndex++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=ProductosParaReponer.xlsx");
                Response.BinaryWrite(package.GetAsByteArray());
                Response.End();
            }
        }
    }
}