// En el celular no hay cursor: la mesa se eleva al poner el dedo y sigue arriba mientras se abre su pedido.
const bajar = () => document.querySelectorAll(".mesa-tocada").forEach(m => m.classList.remove("mesa-tocada"));

document.addEventListener("pointerdown", e => {
    bajar();
    e.target.closest(".mesa")?.classList.add("mesa-tocada");
});
document.addEventListener("pointerup", () => setTimeout(bajar, 800));
document.addEventListener("pointercancel", bajar); // era para deslizar la página
window.addEventListener("pageshow", bajar);        // al volver atrás
