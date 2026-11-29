/* Pantalla de Ventas del Cajero.
   El carrito vive aqui, en el navegador, para sumar en vivo. Al pulsar "Facturar" solo se
   envia: metodo de pago, monto recibido y {articuloId, cantidad} por linea. El SERVIDOR
   recalcula precios, ITBIS, comision, total y vuelto: nunca se confia en estos totales. */
(function () {
    'use strict';

    // Estas dos reglas deben ser IDENTICAS en el servidor (VentasController).
    const ITBIS_PORC = 18;      // sobre el subtotal
    const COMISION_PORC = 3;    // solo tarjeta, sobre (subtotal + ITBIS)

    const raiz = document.getElementById('ventas');
    if (!raiz) return;

    const urlFacturar = raiz.dataset.facturarUrl || '/Ventas/Facturar';
    const urlFactura = raiz.dataset.facturaUrl || '/Ventas/Factura';
    const tokenInput = document.querySelector('#token-form input[name="__RequestVerificationToken"]');

    const $ = (id) => document.getElementById(id);
    const el = {
        buscar: $('buscar'), chips: $('chips'), productos: $('productos'), sinResultados: $('sin-resultados'),
        lineas: $('lineas'), subtotal: $('t-subtotal'), itbis: $('t-itbis'),
        filaComision: $('fila-comision'), comision: $('t-comision'), total: $('t-total'),
        facturar: $('btn-facturar'), cancelar: $('btn-cancelar'), aviso: $('aviso'),
        bloqueEfectivo: $('bloque-efectivo'), bloqueTarjeta: $('bloque-tarjeta'),
        recibido: $('recibido'), devuelta: $('devuelta'),
        cajaComision: $('caja-comision'), cajaTotal: $('caja-total'),
    };

    // Todo el dinero se maneja en CENTAVOS (enteros) para evitar errores de decimales.
    const carrito = new Map();   // id -> { id, nombre, precio (centavos), stock, cantidad }
    let categoriaActiva = '';

    const dinero = (cent) => 'RD$ ' + (cent / 100).toLocaleString('es-DO', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const porcentaje = (base, porc) => Math.floor((base * porc + 50) / 100);   // redondea .5 hacia arriba
    const metodo = () => document.querySelector('input[name="metodo"]:checked').value;
    const centavos = (texto) => {
        const n = parseFloat(texto);
        return Number.isFinite(n) && n > 0 ? Math.round(n * 100) : 0;
    };

    function calcular() {
        let subtotal = 0;
        carrito.forEach((l) => { subtotal += l.precio * l.cantidad; });
        const itbis = porcentaje(subtotal, ITBIS_PORC);
        const comision = metodo() === 'Tarjeta' ? porcentaje(subtotal + itbis, COMISION_PORC) : 0;
        return { subtotal, itbis, comision, total: subtotal + itbis + comision };
    }

    // ---------- Pintar ----------
    function crearLinea(l) {
        const li = document.createElement('li');
        li.className = 'linea';

        const info = document.createElement('div');
        info.className = 'linea__info';
        const nombre = document.createElement('span');
        nombre.className = 'linea__nombre';
        nombre.textContent = l.nombre;
        const unit = document.createElement('span');
        unit.className = 'linea__unit';
        unit.textContent = dinero(l.precio) + ' c/u';
        info.append(nombre, unit);

        const cant = document.createElement('div');
        cant.className = 'linea__cantidad';
        const menos = document.createElement('button');
        menos.type = 'button'; menos.className = 'cant'; menos.textContent = '−';
        menos.dataset.id = l.id; menos.dataset.accion = 'menos'; menos.setAttribute('aria-label', 'Quitar uno');
        const valor = document.createElement('span');
        valor.className = 'cant__valor'; valor.textContent = l.cantidad;
        const mas = document.createElement('button');
        mas.type = 'button'; mas.className = 'cant'; mas.textContent = '+';
        mas.dataset.id = l.id; mas.dataset.accion = 'mas'; mas.setAttribute('aria-label', 'Agregar uno');
        mas.disabled = l.cantidad >= l.stock;
        cant.append(menos, valor, mas);

        const importe = document.createElement('span');
        importe.className = 'linea__importe';
        importe.textContent = ((l.precio * l.cantidad) / 100).toLocaleString('es-DO', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

        li.append(info, cant, importe);
        return li;
    }

    function pintarLineas() {
        el.lineas.replaceChildren(...Array.from(carrito.values()).map(crearLinea));
    }

    function pintarTarjetas() {
        el.productos.querySelectorAll('.producto').forEach((card) => {
            const linea = carrito.get(card.dataset.id);
            const cant = linea ? linea.cantidad : 0;
            const stock = parseInt(card.dataset.stock, 10);
            const btn = card.querySelector('.producto__agregar');
            card.classList.toggle('producto--en-carrito', cant > 0);
            btn.classList.toggle('producto__agregar--otro', cant > 0);
            if (stock <= 0) { btn.textContent = 'Agotado'; btn.disabled = true; }
            else if (cant >= stock) { btn.textContent = 'Sin más stock'; btn.disabled = true; }
            else { btn.textContent = cant > 0 ? '+ Agregar otro' : '+ Agregar'; btn.disabled = false; }
        });
    }

    function pintarTotales() {
        const t = calcular();
        const tarjeta = metodo() === 'Tarjeta';
        el.subtotal.textContent = dinero(t.subtotal);
        el.itbis.textContent = dinero(t.itbis);
        el.filaComision.hidden = !tarjeta;
        el.comision.textContent = dinero(t.comision);
        el.total.textContent = dinero(t.total);
        el.bloqueEfectivo.hidden = tarjeta;
        el.bloqueTarjeta.hidden = !tarjeta;
        el.cajaComision.textContent = dinero(t.comision);
        el.cajaTotal.textContent = dinero(t.total);

        const recibido = centavos(el.recibido.value);
        el.devuelta.textContent = dinero(Math.max(recibido - t.total, 0));
        // Facturar solo si hay articulos y, en efectivo, el monto recibido alcanza.
        el.facturar.disabled = carrito.size === 0 || (!tarjeta && recibido < t.total);
    }

    function render() { pintarLineas(); pintarTarjetas(); pintarTotales(); }

    // ---------- Carrito ----------
    function cambiarCantidad(id, delta, datosCard) {
        const actual = carrito.get(id);
        if (!actual && delta > 0 && datosCard) {
            carrito.set(id, { id, nombre: datosCard.dataset.nombre, precio: centavos(datosCard.dataset.precio),
                              stock: parseInt(datosCard.dataset.stock, 10), cantidad: 0 });
        }
        const linea = carrito.get(id);
        if (!linea) return;
        const nueva = linea.cantidad + delta;
        if (nueva > linea.stock) return;            // nunca mas de lo que hay en inventario
        if (nueva <= 0) carrito.delete(id); else linea.cantidad = nueva;
        ocultarAviso();
        render();
    }

    el.productos.addEventListener('click', (e) => {
        const btn = e.target.closest('.producto__agregar');
        if (!btn || btn.disabled) return;
        const card = btn.closest('.producto');
        cambiarCantidad(card.dataset.id, 1, card);
    });

    el.lineas.addEventListener('click', (e) => {
        const btn = e.target.closest('button[data-accion]');
        if (!btn || btn.disabled) return;
        cambiarCantidad(btn.dataset.id, btn.dataset.accion === 'mas' ? 1 : -1);
    });

    // ---------- Filtros ----------
    function filtrar() {
        const texto = el.buscar.value.trim().toLowerCase();
        const numero = /^\d+$/.test(texto) ? parseInt(texto, 10) : null;
        let visibles = 0;
        el.productos.querySelectorAll('.producto').forEach((card) => {
            const okCategoria = !categoriaActiva || card.dataset.categoria === categoriaActiva;
            const okTexto = !texto
                || card.dataset.nombre.toLowerCase().includes(texto)
                || (numero !== null && parseInt(card.dataset.id, 10) === numero);
            card.hidden = !(okCategoria && okTexto);
            if (!card.hidden) visibles++;
        });
        el.sinResultados.hidden = visibles !== 0;
    }

    el.buscar.addEventListener('input', filtrar);
    el.chips.addEventListener('click', (e) => {
        const chip = e.target.closest('.chip');
        if (!chip) return;
        categoriaActiva = chip.dataset.categoria;
        el.chips.querySelectorAll('.chip').forEach((c) => c.classList.toggle('chip--activo', c === chip));
        filtrar();
    });

    // ---------- Metodo de pago ----------
    document.querySelectorAll('input[name="metodo"]').forEach((radio) => {
        radio.addEventListener('change', () => {
            document.querySelectorAll('.pago__opcion').forEach((op) =>
                op.classList.toggle('pago__opcion--activa', op.querySelector('input').checked));
            pintarTotales();
        });
    });
    el.recibido.addEventListener('input', pintarTotales);

    // ---------- Avisos, cancelar y facturar ----------
    function mostrarAviso(texto) { el.aviso.textContent = texto; el.aviso.hidden = false; }
    function ocultarAviso() { el.aviso.hidden = true; el.aviso.textContent = ''; }

    el.cancelar.addEventListener('click', () => {
        carrito.clear();
        el.recibido.value = '';
        ocultarAviso();
        render();
    });

    el.facturar.addEventListener('click', async () => {
        ocultarAviso();
        const tarjeta = metodo() === 'Tarjeta';
        const cuerpo = {
            metodoPago: metodo(),                                        // "Efectivo" | "Tarjeta"
            montoRecibido: tarjeta ? null : centavos(el.recibido.value) / 100,
            items: Array.from(carrito.values()).map((l) => ({ articuloId: parseInt(l.id, 10), cantidad: l.cantidad })),
        };

        el.facturar.disabled = true;
        el.facturar.textContent = 'Facturando…';
        try {
            const resp = await fetch(urlFacturar, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': tokenInput ? tokenInput.value : '',
                },
                body: JSON.stringify(cuerpo),
            });
            let datos = null;
            try { datos = await resp.json(); } catch (_) { /* respuesta sin JSON */ }

            if (resp.ok && datos && datos.ok) {                         // { ok: true, ventaId: 12 }
                window.location.href = urlFactura + '/' + datos.ventaId;
                return;
            }
            mostrarAviso((datos && datos.error) || 'No se pudo facturar. Intenta de nuevo.');   // { ok: false, error: "..." }
        } catch (_) {
            mostrarAviso('No se pudo conectar con el servidor.');
        }
        el.facturar.textContent = 'Facturar';
        pintarTotales();
    });

    render();
    filtrar();
})();
