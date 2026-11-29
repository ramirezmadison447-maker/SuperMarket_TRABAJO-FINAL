/* Factura: "Descargar" e "Imprimir" abren el dialogo de impresion del navegador.
   En "Destino" se elige "Guardar como PDF". El titulo temporal sirve de nombre de archivo. */
(function () {
    'use strict';
    var nombre = document.body.getAttribute('data-archivo') || 'Factura';

    function imprimir() {
        var anterior = document.title;
        document.title = nombre;                       // nombre sugerido del PDF
        window.print();
        setTimeout(function () { document.title = anterior; }, 500);
    }

    ['btn-descargar', 'btn-imprimir'].forEach(function (id) {
        var boton = document.getElementById(id);
        if (boton) boton.addEventListener('click', imprimir);
    });
})();
