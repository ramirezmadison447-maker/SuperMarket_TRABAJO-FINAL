/* Reportes: "Exportar a PDF" abre el dialogo de impresion del navegador.
   En "Destino" se elige "Guardar como PDF". El titulo temporal sirve de nombre de archivo. */
(function () {
    'use strict';
    var boton = document.getElementById('btn-exportar');
    if (!boton) return;

    boton.addEventListener('click', function () {
        var anterior = document.title;
        document.title = boton.getAttribute('data-archivo') || 'Reporte';
        window.print();
        setTimeout(function () { document.title = anterior; }, 500);
    });
})();
