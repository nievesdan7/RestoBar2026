// Vuelve a pedir la página cada 10 segundos y cambia solo los bloques [data-refrescar].
// No consulta mientras la pantalla está apagada o en otra pestaña.
const CADA = 10_000;

// Lo último que envió el servidor. No se compara con lo que hay en pantalla, porque otros scripts lo modifican
const recibido = [...document.querySelectorAll("[data-refrescar]")].map(bloque => bloque.innerHTML);

async function refrescar() {
    if (document.hidden) return;
    try {
        const respuesta = await fetch(location.href);
        if (respuesta.redirected) return location.reload(); // terminó la sesión
        if (!respuesta.ok) return;
        const nueva = new DOMParser().parseFromString(await respuesta.text(), "text/html");
        if (document.querySelector("[data-tocando]")) return; // hay un dedo sobre el local
        const recientes = nueva.querySelectorAll("[data-refrescar]");
        document.querySelectorAll("[data-refrescar]").forEach((actual, i) => {
            if (actual.contains(document.activeElement)) return; // alguien está usando un botón
            if (recientes[i].innerHTML === recibido[i]) return;
            recibido[i] = recientes[i].innerHTML;
            actual.replaceWith(recientes[i]);
            document.dispatchEvent(new Event("refrescado"));
        });
    } catch {
        // Sin red por un momento: se intenta otra vez en la próxima vuelta
    }
}

setInterval(refrescar, CADA);
document.addEventListener("visibilitychange", refrescar);
