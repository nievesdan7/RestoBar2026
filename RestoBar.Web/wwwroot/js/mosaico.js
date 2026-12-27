// La carta en mosaico, como Pinterest: cada producto sube hasta el primer hueco libre, y las
// etiquetas de arriba muestran una categoría o todas. Sin JavaScript queda en filas parejas.
const etiquetas = document.querySelector(".carta-categorias");
const FILA = 4; // alto de cada fila de la cuadrícula, igual que en estilo.css
let categoria; // sin valor: todas

// Un producto ocupa tantas filas pequeñas como mide. Se vuelve a medir si cambia su ancho o su letra
const medidor = new ResizeObserver(cambios => {
    for (const { target: plato } of cambios) {
        if (plato.hidden) continue;
        const separacion = parseFloat(getComputedStyle(plato.parentElement).columnGap) + 6;
        plato.style.gridRowEnd = `span ${Math.ceil((plato.offsetHeight + separacion) / FILA)}`;
    }
});

function filtrar() {
    for (const plato of document.querySelectorAll(".carta-plato"))
        plato.hidden = categoria !== undefined && plato.dataset.categoria !== categoria;
}

function preparar() {
    const mosaico = document.querySelector(".carta-mosaico");
    mosaico.classList.add("mosaico-listo");
    medidor.disconnect();
    for (const plato of mosaico.children) medidor.observe(plato);
    filtrar();
}

etiquetas?.addEventListener("click", e => {
    const boton = e.target.closest("button");
    if (!boton) return;
    categoria = boton.dataset.categoria;
    for (const b of etiquetas.children) b.setAttribute("aria-pressed", b === boton);
    filtrar();
    boton.scrollIntoView({ block: "nearest", inline: "center" });
    // Si ya se había bajado, se vuelve al comienzo de lo elegido
    const mosaico = document.querySelector(".carta-mosaico");
    if (mosaico.getBoundingClientRect().top < etiquetas.offsetHeight) mosaico.scrollIntoView();
});

document.addEventListener("refrescado", preparar); // refrescar.js cambió la lista
preparar();
