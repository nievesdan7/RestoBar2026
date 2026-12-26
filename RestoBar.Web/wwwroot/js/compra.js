// Líneas de una compra: agregar, quitar, mostrar solo las unidades que corresponden y sumar.
// El total es solo una guía: el servidor lo calcula de nuevo.
const formulario = document.getElementById("compra");
if (formulario) {
    const lineas = document.getElementById("lineas");
    const total = document.getElementById("total");
    const dinero = new Intl.NumberFormat("es-BO", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    let siguiente = lineas.children.length;

    // Un ingrediente en gramos se puede comprar en kilos o gramos, pero no en litros
    const ajustarUnidades = linea => {
        const elegido = linea.querySelector("[data-articulo]").selectedOptions[0];
        const unidades = linea.querySelector("[data-unidades]");
        const opciones = [...unidades.options];
        for (const o of opciones) o.hidden = o.disabled = !!elegido.value && o.dataset.base !== elegido.dataset.unidad;
        unidades.disabled = !elegido.value;
        if (unidades.selectedOptions[0]?.disabled ?? true) unidades.value = opciones.find(o => !o.disabled).value;
    };

    const sumar = () => {
        let monto = 0;
        for (const e of lineas.querySelectorAll("[data-pagado]")) monto += Number(e.value) || 0;
        total.textContent = monto ? `Bs ${dinero.format(monto)}` : "";
        for (const b of lineas.querySelectorAll("[data-quitar]")) b.hidden = lineas.children.length === 1;
    };

    document.getElementById("agregar").addEventListener("click", () => {
        const plantilla = document.getElementById("linea-nueva").innerHTML.replaceAll("NUEVA", siguiente++);
        lineas.insertAdjacentHTML("beforeend", plantilla);
        const nueva = lineas.lastElementChild;
        ajustarUnidades(nueva);
        nueva.querySelector("[data-articulo]").focus();
        sumar();
    });
    lineas.addEventListener("click", evento => {
        const boton = evento.target.closest("[data-quitar]");
        if (!boton) return;
        boton.closest(".linea-compra").remove();
        sumar();
    });
    lineas.addEventListener("change", evento => {
        if (evento.target.matches("[data-articulo]")) ajustarUnidades(evento.target.closest(".linea-compra"));
    });
    lineas.addEventListener("input", sumar);

    formulario.addEventListener("submit", () => {
        const boton = formulario.querySelector(".enviar .boton");
        boton.disabled = true;
        boton.textContent = "Guardando…";
    });
    // Al volver con el botón Atrás la página conserva el botón apagado
    addEventListener("pageshow", evento => { if (evento.persisted) location.reload(); });

    for (const linea of lineas.children) ajustarUnidades(linea);
    sumar();
}
