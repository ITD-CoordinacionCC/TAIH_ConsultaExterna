// CU-02: vuelve a cargar la consulta cuando el socket avisa de un cambio en la especialidad y la
// fecha que se muestran. La conexión va al proxy de la Web, que agrega el token de la sesión.
"use strict";

(() => {
    const seccion = document.getElementById("disponibilidad");
    if (seccion === null) {
        return;
    }

    const { hub, mensaje, especialidad, fecha } = seccion.dataset;
    const conexion = new signalR.HubConnectionBuilder().withUrl(hub).withAutomaticReconnect().build();
    conexion.on(mensaje, (espacios) => {
        const afecta = espacios.some((espacio) => espacio.especialidad === especialidad && espacio.fecha === fecha);
        if (afecta) {
            window.location.reload();
        }
    });
    conexion.start().catch((error) => console.error(error));
})();
