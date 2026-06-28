async function obtenerCocheAleatorio() {
    const contenedor = document.getElementById("cocheResultado");

    try {
        const respuesta = await fetch("/Car/Random");
        const datos = await respuesta.json();

        contenedor.innerHTML = `
            <img src="${datos.imagen}" alt="Coche aleatorio">
        `;
    } catch {
        contenedor.innerHTML = "<p>No se pudo cargar la imagen.</p>";
    }
}

function mostrarCoche() {
    document.getElementById("seccionCoche").style.display = "grid";
    document.getElementById("seccionCalculadora").style.display = "block";

    document.getElementById("tabCoche").classList.add("activo");
    document.getElementById("tabCalc").classList.remove("activo");
}

function mostrarCalculadora() {
    document.getElementById("seccionCoche").style.display = "none";

    document.getElementById("tabCoche").classList.remove("activo");
    document.getElementById("tabCalc").classList.add("activo");

    document.getElementById("seccionCalculadora").scrollIntoView({
        behavior: "smooth"
    });
}