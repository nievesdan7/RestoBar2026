// Contadores, total y buscador de la carta. El total es solo una guía:
// el servidor lo calcula de nuevo con los precios de la base de datos.
const formulario = document.getElementById("pedido");
if (formulario) {
    const entradas = [...formulario.querySelectorAll("input[data-precio]")];
    const total = document.getElementById("total");
    const dinero = new Intl.NumberFormat("es-BO", { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    const sumar = () => {
        let monto = 0, cuantos = 0;
        for (const e of entradas) {
            const cantidad = Number(e.value) || 0;
            monto += cantidad * Number(e.dataset.precio);
            cuantos += cantidad;
            e.closest(".plato").classList.toggle("plato-elegido", cantidad > 0);
        }
        total.textContent = cuantos ? `Bs ${dinero.format(monto)}` : "";
    };

    formulario.addEventListener("click", evento => {
        const boton = evento.target.closest("[data-sumar]");
        if (!boton) return;
        const entrada = boton.parentElement.querySelector("input");
        entrada.value = Math.min(99, Math.max(0, (Number(entrada.value) || 0) + Number(boton.dataset.sumar)));
        sumar();
    });
    formulario.addEventListener("input", sumar);

    const simple = texto => texto.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
    const filtro = document.getElementById("filtro");
    filtro.addEventListener("input", () => {
        const buscado = simple(filtro.value.trim());
        for (const p of formulario.querySelectorAll(".plato")) p.hidden = !simple(p.dataset.nombre).includes(buscado);
        for (const g of formulario.querySelectorAll(".grupo")) g.hidden = !g.querySelector(".plato:not([hidden])");
        document.getElementById("sin-resultados").hidden = !!formulario.querySelector(".plato:not([hidden])");
    });
    // Enter en el buscador no debe enviar el pedido
    filtro.addEventListener("keydown", evento => { if (evento.key === "Enter") evento.preventDefault(); });

    formulario.addEventListener("submit", () => {
        const boton = formulario.querySelector(".enviar .boton");
        boton.disabled = true;
        boton.textContent = "Enviando…";
    });
    // Al volver con el botón Atrás la página conserva el botón apagado
    addEventListener("pageshow", evento => { if (evento.persisted) location.reload(); });
    sumar();
}
