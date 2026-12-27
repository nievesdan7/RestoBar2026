// El pedido del cliente: contadores, barra con el total y resumen antes de enviar.
// El total es solo una guía: el servidor lo calcula de nuevo con los precios de la base de datos.
const formulario = document.getElementById("pedido-cliente");
const barra = formulario.querySelector(".carta-barra");
const resumen = document.getElementById("resumen");
const entradas = [...formulario.querySelectorAll("input[data-precio]")];
const numero = new Intl.NumberFormat("es-BO", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const dinero = monto => `Bs ${numero.format(monto)}`;

function linea(cantidad, nombre, monto) {
    const li = document.createElement("li");
    for (const [etiqueta, texto] of [["b", cantidad], ["span", nombre], ["span", dinero(monto)]]) {
        const parte = document.createElement(etiqueta);
        parte.textContent = texto; // como texto, nunca como HTML
        li.append(parte);
    }
    li.lastChild.className = "monto";
    return li;
}

function actualizar() {
    const lineas = [];
    let total = 0;
    for (const e of entradas) {
        const cantidad = Number(e.value) || 0;
        e.closest(".carta-plato").classList.toggle("carta-elegido", cantidad > 0);
        if (cantidad <= 0) continue;
        const monto = cantidad * Number(e.dataset.precio);
        total += monto;
        lineas.push(linea(cantidad, e.dataset.nombre, monto));
    }
    barra.hidden = lineas.length === 0;
    barra.querySelector("b").textContent = dinero(total);
    const suma = linea("", "Total", total);
    suma.className = "suma";
    resumen.querySelector("ul").replaceChildren(...lineas, suma);
}

formulario.addEventListener("click", e => {
    const boton = e.target.closest("[data-sumar]");
    if (!boton) return;
    const entrada = boton.parentElement.querySelector("input");
    entrada.value = Math.min(entrada.max, Math.max(0, (Number(entrada.value) || 0) + Number(boton.dataset.sumar)));
    actualizar();
});
formulario.addEventListener("input", actualizar);
formulario.addEventListener("change", e => {
    if (!entradas.includes(e.target)) return;
    e.target.value = Math.min(e.target.max, Math.max(0, Math.trunc(e.target.value))); // escrita a mano
    actualizar();
});

const abrir = () => resumen.showModal();
document.getElementById("ver-pedido").addEventListener("click", abrir);
resumen.addEventListener("click", e => {
    if (e.target.closest("[data-cerrar]")) resumen.close();
});

formulario.addEventListener("submit", e => {
    // Enter en una cantidad no envía: primero se revisa el pedido
    if (!resumen.open) {
        e.preventDefault();
        return abrir();
    }
    const boton = resumen.querySelector(".boton");
    boton.disabled = true;
    boton.textContent = "Enviando…";
});
// Al volver con el botón Atrás la página conserva el pedido anterior
addEventListener("pageshow", e => { if (e.persisted) location.reload(); });
actualizar();
