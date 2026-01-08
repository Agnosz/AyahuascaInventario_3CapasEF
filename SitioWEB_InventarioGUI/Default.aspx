<%@ Page Title="" Language="C#" MasterPageFile="~/MasterProyecto.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SitioWEB_InventarioGUI.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Ayahuasca</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <!-- El style.css ya está referenciado en el master page -->
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h1 class="mb-4 text-center dashboard-title">Dashboard - Ayahuasca 2025</h1>

        <div class="row mb-4">
            <div class="col-md-6">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title"><i class="bi bi-receipt-cutoff"></i> Total de órdenes</h5>
                        <p class="card-text fs-3">
                            <asp:Literal ID="litTotalOrdenes" runat="server" />
                        </p>
                        <div class="d-flex justify-content-center">
                            <canvas id="barTotalOrdenes" width="220" height="60"></canvas>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card text-center shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title"><i class="bi bi-bar-chart-fill"></i> Promedio de orden</h5>
                        <p class="card-text fs-3">
                            <asp:Literal ID="litPromedioOrden" runat="server" />
                        </p>
                        <div class="d-flex justify-content-center">
                            <canvas id="barPromedioOrden" width="220" height="60"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row mb-4">
            <div class="col-md-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-dark text-light">
                        <h5 class="mb-0">Totales por Fecha</h5>
                    </div>
                    <div class="card-body chart-container">
                        <canvas id="chartTotales"></canvas>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-dark text-light">
                        <h5 class="mb-0">Cantidad de Órdenes por Fecha</h5>
                    </div>
                    <div class="card-body chart-container">
                        <canvas id="chartCantidad"></canvas>
                        <div class="text-danger mt-2">
                            <asp:Literal ID="litError" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:Literal ID="litChartData" runat="server" />
        <asp:Literal ID="litKpiData" runat="server" />
    </div>
<script>
    document.addEventListener("DOMContentLoaded", function () {
        // Paleta variada y contrastante
        const chartPalette = [
            '#c9a876', // gold
            '#d4a574', // light brown
            '#6b4423', // primary brown
            '#87a96b', // sage green
            '#5a7c42', // deep green
            '#f5f3f0', // cream
            '#3d2817', // dark brown
            '#8b5a3c', // secondary brown
            '#faf8f5', // warm white
            '#e67e22', // orange
            '#2980b9', // blue
            '#e74c3c'  // red
        ];

        // Colores para las barras de progreso
        const gold = chartPalette[0];
        const green = chartPalette[3];

        if (typeof kpiData !== "undefined") {
            // Total de órdenes - Progress Bar
            new Chart(document.getElementById('barTotalOrdenes').getContext('2d'), {
                type: 'bar',
                data: {
                    labels: ['Total de órdenes'],
                    datasets: [{
                        data: [kpiData.totalOrdenes],
                        backgroundColor: gold,
                        borderRadius: 12,
                        maxBarThickness: 40
                    }]
                },
                options: {
                    indexAxis: 'y',
                    scales: {
                        x: {
                            min: 0,
                            max: kpiData.maxTotalOrdenes,
                            grid: { display: false },
                            ticks: { color: '#2c1810', font: { weight: 'bold' } }
                        },
                        y: {
                            grid: { display: false },
                            ticks: { color: '#2c1810', font: { weight: 'bold' } }
                        }
                    },
                    plugins: {
                        legend: { display: false },
                        tooltip: { enabled: true }
                    },
                    animation: { duration: 1200 }
                }
            });

            // Promedio de orden - Progress Bar
            new Chart(document.getElementById('barPromedioOrden').getContext('2d'), {
                type: 'bar',
                data: {
                    labels: ['Promedio de orden'],
                    datasets: [{
                        data: [kpiData.promedioOrden],
                        backgroundColor: green,
                        borderRadius: 12,
                        maxBarThickness: 40
                    }]
                },
                options: {
                    indexAxis: 'y',
                    scales: {
                        x: {
                            min: 0,
                            max: kpiData.maxPromedioOrden,
                            grid: { display: false },
                            ticks: { color: '#2c1810', font: { weight: 'bold' } }
                        },
                        y: {
                            grid: { display: false },
                            ticks: { color: '#2c1810', font: { weight: 'bold' } }
                        }
                    },
                    plugins: {
                        legend: { display: false },
                        tooltip: { enabled: true }
                    },
                    animation: { duration: 1200 }
                }
            });
        }

        // Pie Charts por Fecha
        if (typeof chartData === "undefined") return;

        // Totales Pie Chart
        const ctxTotales = document.getElementById('chartTotales').getContext('2d');
        new Chart(ctxTotales, {
            type: 'pie',
            data: {
                labels: chartData.totales.map(x => x.label),
                datasets: [{
                    data: chartData.totales.map(x => x.value),
                    backgroundColor: chartData.totales.map((_, i) => chartPalette[i % chartPalette.length]),
                    borderColor: '#fff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        labels: {
                            color: '#2c1810',
                            font: { weight: 'bold' }
                        }
                    },
                    title: {
                        display: false
                    }
                },
                animation: {
                    animateScale: true
                }
            }
        });

        // Cantidades Pie Chart
        const ctxCantidad = document.getElementById('chartCantidad').getContext('2d');
        new Chart(ctxCantidad, {
            type: 'pie',
            data: {
                labels: chartData.cantidades.map(x => x.label),
                datasets: [{
                    data: chartData.cantidades.map(x => x.value),
                    backgroundColor: chartData.cantidades.map((_, i) => chartPalette[i % chartPalette.length]),
                    borderColor: '#fff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        labels: {
                            color: '#2c1810',
                            font: { weight: 'bold' }
                        }
                    },
                    title: {
                        display: false
                    }
                },
                animation: {
                    animateScale: true
                }
            }
        });
    });
</script>
</asp:Content>