using Inventario_BE;
using Inventario_BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Newtonsoft.Json;

namespace SitioWEB_InventarioGUI
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                CargarGrafico();
            }
        }

        private void CargarGrafico()
        {
            try
            {
                string idProveedor = ""; // Sin filtro de proveedor

                DashboardBL dashboardBL = new DashboardBL();
                List<DashboardBE> datos = dashboardBL.ListarTotalesPorFecha(idProveedor);

                // Agrupar por mes para gráficos circulares
                var totalesPorMes = datos
                    .GroupBy(d => d.fecha.ToString("MMMM yyyy"))
                    .Select(g => new { label = g.Key, value = g.Sum(x => x.Total) })
                    .ToList();

                var cantidadesPorMes = datos
                    .GroupBy(d => d.fecha.ToString("MMMM yyyy"))
                    .Select(g => new { label = g.Key, value = g.Count() })
                    .ToList();

                // KPIs
                int totalOrdenes = datos.Count;
                decimal promedioOrden = totalOrdenes > 0 ? datos.Average(d => d.Total) : 0;

                litTotalOrdenes.Text = totalOrdenes.ToString();
                litPromedioOrden.Text = promedioOrden.ToString("C2");

                // Datos para Chart.js
                var chartData = new
                {
                    totales = totalesPorMes,
                    cantidades = cantidadesPorMes
                };

                litChartData.Text = $"<script>var chartData = {JsonConvert.SerializeObject(chartData)};</script>";

                int maxTotalOrdenes = 20;
                decimal maxPromedioOrden = 1000;

                litKpiData.Text = $"<script>var kpiData = {{ totalOrdenes: {totalOrdenes}, promedioOrden: {promedioOrden}, maxTotalOrdenes: {maxTotalOrdenes}, maxPromedioOrden: {maxPromedioOrden} }};</script>";
            }
            catch (Exception ex)
            {
                litError.Text = "Error: " + ex.Message;
            }
        }
    }
}