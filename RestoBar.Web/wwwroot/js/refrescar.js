// Vuelve a pedir la página cada 10 segundos y cambia solo el bloque [data-refrescar].
// No consulta mientras la pantalla está apagada o en otra pestaña.
const CADA = 10_000;

async function refrescar() {
    if (document.hidden) return;
    try {
        const respuesta = await fetch(location.href);
        if (respuesta.redirected) return location.reload(); // terminó la sesión
        if (!respuesta.ok) return;
        const nueva = new DOMParser().parseFromString(await respuesta.text(), "text/html");
        const actual = document.querySelector("[data-refrescar]");
        if (actual.contains(document.activeElement)) return; // alguien está usando un botón
        const reciente = nueva.querySelector("[data-refrescar]");
        if (reciente.innerHTML === actual.innerHTML) return;
        const corrido = actual.querySelector(".salon-marco")?.scrollLeft ?? 0;
        actual.replaceWith(reciente);
        if (corrido) reciente.querySelector(".salon-marco").scrollLeft = corrido;
    } catch {
        // Sin red por un momento: se intenta otra vez en la próxima vuelta
    }
}

setInterval(refrescar, CADA);
document.addEventListener("visibilitychange", refrescar);
