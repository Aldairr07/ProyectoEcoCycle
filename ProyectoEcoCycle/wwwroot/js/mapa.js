let mapa = null;
let marcadores = [];

window.inicializarMapa = function () {

    if (mapa !== null)
        return;

    mapa = L.map('mapa').setView([23.6345, -102.5528], 5);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(mapa);
}

window.cargarPuntos = function (puntos) {

    if (mapa === null)
        return;

    // Eliminar marcadores anteriores
    marcadores.forEach(m => mapa.removeLayer(m));
    marcadores = [];

    let limites = [];

    puntos.forEach(punto => {

        let marcador = L.marker([punto.latitud, punto.longitud])
            .addTo(mapa)
            .bindPopup(
                `
            <div style="min-width:220px">
                <h6 style="margin-bottom:8px;">
                    ♻️ ${punto.empresa}
                </h6>

                <b>Dirección:</b><br>
                ${punto.direccion}<br><br>

                <b>Latitud:</b> ${punto.latitud}<br>
                <b>Longitud:</b> ${punto.longitud}
            </div>
            `
              );
        marcadores.push(marcador);

        limites.push([punto.latitud, punto.longitud]);

    });

    if (limites.length > 0) {
        mapa.fitBounds(limites, {
            padding: [40, 40]
        });
    }
}