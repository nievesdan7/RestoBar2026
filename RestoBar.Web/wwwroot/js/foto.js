// Achica la foto en el navegador antes de enviarla y la muestra.
// Una foto de celular pasa de varios MB a unos 100 KB. Sin JavaScript se envía la original.
const LADO_MAXIMO = 800;

for (const entrada of document.querySelectorAll("input[type=file][data-vista]")) {
    entrada.addEventListener("change", async () => {
        const archivo = entrada.files[0];
        if (!archivo) return;
        const vista = document.getElementById(entrada.dataset.vista);
        try {
            const imagen = await createImageBitmap(archivo);
            const escala = Math.min(1, LADO_MAXIMO / Math.max(imagen.width, imagen.height));
            const lienzo = document.createElement("canvas");
            lienzo.width = Math.round(imagen.width * escala);
            lienzo.height = Math.round(imagen.height * escala);
            const pincel = lienzo.getContext("2d");
            pincel.fillStyle = "#fff"; // JPG no tiene transparencia
            pincel.fillRect(0, 0, lienzo.width, lienzo.height);
            pincel.drawImage(imagen, 0, 0, lienzo.width, lienzo.height);

            const reducida = await new Promise(listo => lienzo.toBlob(listo, "image/jpeg", 0.85));
            const lista = new DataTransfer();
            lista.items.add(new File([reducida], "foto.jpg", { type: "image/jpeg" }));
            entrada.files = lista.files;
            vista.src = URL.createObjectURL(reducida);
            vista.hidden = false;
        } catch {
            // No se pudo leer como imagen: el servidor revisará el archivo y dará el aviso
            vista.hidden = true;
        }
    });
}
