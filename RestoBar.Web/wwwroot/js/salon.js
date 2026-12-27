// El salón en el celular: la mesa se eleva al tocarla y el local se agranda sin agrandar la página.

// No hay cursor: la mesa se eleva al poner el dedo y sigue arriba mientras se abre su pedido.
const bajar = () => document.querySelectorAll(".mesa-tocada").forEach(m => m.classList.remove("mesa-tocada"));

document.addEventListener("pointerdown", e => {
    bajar();
    if (e.isPrimary) e.target.closest(".mesa")?.classList.add("mesa-tocada");
});
document.addEventListener("pointerup", () => setTimeout(bajar, 800));
document.addEventListener("pointercancel", bajar); // era para deslizar la página
window.addEventListener("pageshow", bajar);        // al volver atrás

// Agrandar el local. "zoom" es cuántas veces el ancho de la pantalla mide el dibujo; el estilo lo lee de --zoom.
// Moverlo con un dedo es el deslizamiento normal del marco.
const marco = document.querySelector(".salon-marco");
const enCelular = matchMedia("(max-width: 720px)"); // igual que en estilo.css
const MAXIMO = 4, GUARDADO = "salon";
let zoom = 1;

/** Pasa el zoom al estilo. De cerca hay lugar para "Mesa 1" y los letreros, en vez de solo el número. */
function aplicar(nuevo) {
    zoom = Math.min(MAXIMO, Math.max(1, nuevo));
    marco.style.setProperty("--zoom", zoom);
    marco.classList.toggle("salon-cerca", zoom >= 2.2);
}

/** Cambia el zoom y deja quieto el punto (x, y) de la pantalla. "desde" es dónde estaba ese punto antes. */
function agrandar(nuevo, x, y, desde = { x, y }) {
    const antes = marco.getBoundingClientRect(), anterior = zoom;
    const puntoX = marco.scrollLeft + desde.x - antes.left, puntoY = marco.scrollTop + desde.y - antes.top;
    aplicar(nuevo);
    marco.scrollLeft = puntoX * zoom / anterior - (x - antes.left);
    marco.scrollTop = puntoY * zoom / anterior - (y - antes.top);
}

/** Al abrir: como estaba la última vez o, si es la primera, tan grande como permita el alto del marco. */
function empezar() {
    if (!enCelular.matches) return;
    const guardado = JSON.parse(sessionStorage.getItem(GUARDADO) ?? "null");
    aplicar(1);
    aplicar(guardado?.zoom ?? Math.min(2, Math.max(1, parseFloat(getComputedStyle(marco).maxHeight) / marco.scrollHeight)));
    marco.scrollLeft = guardado?.x ?? (marco.scrollWidth - marco.clientWidth) * 0.4; // se ven las mesas y no la cocina
    marco.scrollTop = guardado?.y ?? 0;
}

let dedos = null; // último lugar de los dos dedos
const medir = ([a, b]) => ({
    x: (a.clientX + b.clientX) / 2,
    y: (a.clientY + b.clientY) / 2,
    separacion: Math.hypot(a.clientX - b.clientX, a.clientY - b.clientY)
});

marco.addEventListener("touchstart", e => {
    marco.dataset.tocando = "";
    if (e.touches.length !== 2 || !enCelular.matches) return;
    e.preventDefault();
    bajar();
    dedos = medir(e.touches);
}, { passive: false });

marco.addEventListener("touchmove", e => {
    if (!dedos || e.touches.length !== 2) return;
    e.preventDefault();
    const ahora = medir(e.touches);
    agrandar(zoom * ahora.separacion / dedos.separacion, ahora.x, ahora.y, dedos);
    dedos = ahora;
}, { passive: false });

for (const fin of ["touchend", "touchcancel"])
    marco.addEventListener(fin, e => {
        if (e.touches.length < 2) dedos = null;
        if (e.touches.length === 0) delete marco.dataset.tocando;
    });

document.querySelector(".salon-botones").addEventListener("click", e => {
    const boton = e.target.closest("[data-acercar]");
    if (!boton) return;
    const r = marco.getBoundingClientRect();
    agrandar(zoom * Number(boton.dataset.acercar), r.left + r.width / 2, r.top + r.height / 2);
});

window.addEventListener("pagehide", () => {
    if (enCelular.matches) sessionStorage.setItem(GUARDADO, JSON.stringify({ zoom, x: marco.scrollLeft, y: marco.scrollTop }));
});
enCelular.addEventListener("change", empezar);
empezar();
