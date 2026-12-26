// Pide confirmación en los botones que llevan data-confirmar.
document.addEventListener("click", evento => {
    const boton = evento.target.closest("[data-confirmar]");
    if (boton && !confirm(boton.dataset.confirmar)) evento.preventDefault();
});
