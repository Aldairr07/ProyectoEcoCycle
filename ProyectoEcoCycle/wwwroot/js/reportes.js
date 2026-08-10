let chartEstado = null;
let chartMaterial = null;
let chartEstadosGeo = null;
let chartTendencia = null;

const paletaVerde = ['#198754', '#20c997', '#6f42c1', '#0dcaf0', '#fd7e14', '#dc3545', '#6c757d'];

window.renderReportCharts = function (data) {

    // --- Doughnut: distribución por estado de la donación ---
    const ctxEstado = document.getElementById('chartEstadoDonaciones');
    if (ctxEstado) {
        if (chartEstado) chartEstado.destroy();
        chartEstado = new Chart(ctxEstado, {
            type: 'doughnut',
            data: {
                labels: data.estadoLabels,
                datasets: [{
                    data: data.estadoValores,
                    backgroundColor: ['#ffc107', '#198754', '#dc3545'],
                    borderWidth: 0
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { position: 'bottom', labels: { boxWidth: 14, padding: 16 } }
                },
                cutout: '65%'
            }
        });
    }

    // --- Barras: kilos reciclados por tipo de material ---
    const ctxMaterial = document.getElementById('chartMaterial');
    if (ctxMaterial) {
        if (chartMaterial) chartMaterial.destroy();
        chartMaterial = new Chart(ctxMaterial, {
            type: 'bar',
            data: {
                labels: data.materialLabels,
                datasets: [{
                    label: 'Kilos reciclados',
                    data: data.materialValores,
                    backgroundColor: paletaVerde,
                    borderRadius: 8,
                    maxBarThickness: 46
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    y: { beginAtZero: true, grid: { color: '#eef2ef' } },
                    x: { grid: { display: false } }
                }
            }
        });
    }

    // --- Barras horizontales: donaciones aprobadas por estado (geográfico) ---
    const ctxGeo = document.getElementById('chartEstadosGeo');
    if (ctxGeo) {
        if (chartEstadosGeo) chartEstadosGeo.destroy();
        chartEstadosGeo = new Chart(ctxGeo, {
            type: 'bar',
            data: {
                labels: data.geoLabels,
                datasets: [{
                    label: 'Donaciones aprobadas',
                    data: data.geoValores,
                    backgroundColor: '#198754',
                    borderRadius: 6,
                    maxBarThickness: 26
                }]
            },
            options: {
                indexAxis: 'y',
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    x: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#eef2ef' } },
                    y: { grid: { display: false } }
                }
            }
        });
    }

    // --- Línea: tendencia de donaciones aprobadas por mes ---
    const ctxTendencia = document.getElementById('chartTendencia');
    if (ctxTendencia) {
        if (chartTendencia) chartTendencia.destroy();
        chartTendencia = new Chart(ctxTendencia, {
            type: 'line',
            data: {
                labels: data.tendenciaLabels,
                datasets: [{
                    label: 'Puntos otorgados',
                    data: data.tendenciaValores,
                    borderColor: '#198754',
                    backgroundColor: 'rgba(25,135,84,0.12)',
                    fill: true,
                    tension: 0.35,
                    pointRadius: 4,
                    pointBackgroundColor: '#198754'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    y: { beginAtZero: true, grid: { color: '#eef2ef' } },
                    x: { grid: { display: false } }
                }
            }
        });
    }
};
