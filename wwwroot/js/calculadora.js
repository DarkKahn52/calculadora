let guardadoAutomaticoTimer = null;

const TOTAL_MATERIAS = 5;

document.addEventListener("DOMContentLoaded", async function () {
    crearTablaMaterias();
    configurarGuardadoAutomatico();
    await cargarCalificacionesBD();
});

function crearTablaMaterias() {
    const tabla = document.getElementById("tablaMaterias");

    if (!tabla) {
        console.error("No existe el tbody con id tablaMaterias");
        return;
    }

    tabla.innerHTML = "";

    for (let i = 1; i <= TOTAL_MATERIAS; i++) {
        tabla.innerHTML += `
            <tr>
                <td>${i}</td>
                <td><input id="materia${i}" class="campo-guardar" placeholder="Materia ${i}"></td>
                <td><input id="parcial${i}" class="campo-guardar" type="number" min="0" max="10" step="0.1" placeholder="0 - 10"></td>
                <td id="necesitas${i}">-</td>
                <td><input id="examen${i}" class="campo-guardar" type="number" min="0" max="10" step="0.1" placeholder="0 - 10"></td>
                <td id="final${i}">-</td>
                <td id="resultado${i}">-</td>
            </tr>
        `;
    }
}

function configurarGuardadoAutomatico() {
    const campos = [
        document.getElementById("nombreAlumno"),
        document.getElementById("carrera"),
        ...document.querySelectorAll(".campo-guardar")
    ];

    campos.forEach(campo => {
        if (!campo) return;

        campo.addEventListener("input", function () {
            recalcularVistaSinAlertas();
            guardarAutomaticamente();
        });

        campo.addEventListener("change", function () {
            recalcularVistaSinAlertas();
            guardarAutomaticamente();
        });
    });
}

function guardarAutomaticamente() {
    clearTimeout(guardadoAutomaticoTimer);

    guardadoAutomaticoTimer = setTimeout(function () {
        guardarCalificacionesBD(false);
    }, 800);
}

function calcular() {
    const valido = recalcularVista(true);

    if (valido) {
        guardarCalificacionesBD(true);
    }
}

function recalcularVistaSinAlertas() {
    recalcularVista(false);
}

function recalcularVista(mostrarAlertas) {
    let suma = 0;
    let contador = 0;

    for (let i = 1; i <= TOTAL_MATERIAS; i++) {
        const parcialInput = document.getElementById(`parcial${i}`);
        const examenInput = document.getElementById(`examen${i}`);

        const parcial = parseFloat(parcialInput.value);
        const examen = parseFloat(examenInput.value);

        document.getElementById(`necesitas${i}`).innerText = "-";
        document.getElementById(`final${i}`).innerText = "-";
        document.getElementById(`resultado${i}`).innerText = "-";

        if ((!isNaN(parcial) && (parcial < 0 || parcial > 10)) ||
            (!isNaN(examen) && (examen < 0 || examen > 10))) {
            if (mostrarAlertas) {
                alert("Las calificaciones deben estar entre 0 y 10");
            }
            return false;
        }

        if (!isNaN(parcial)) {
            const puntosParcial = parcial * 0.4;
            let examenNecesario = (6 - puntosParcial) / 0.6;

            if (examenNecesario < 0) examenNecesario = 0;
            if (examenNecesario > 10) examenNecesario = 10;

            document.getElementById(`necesitas${i}`).innerText = examenNecesario.toFixed(1);
        }

        if (!isNaN(parcial) && !isNaN(examen)) {
            let final = (parcial * 0.4) + (examen * 0.6);
            final = parseFloat(final.toFixed(1));

            document.getElementById(`final${i}`).innerText = final.toFixed(1);
            document.getElementById(`resultado${i}`).innerText = mensajePorCalificacion(final);

            suma += final;
            contador++;
        }
    }

    if (contador > 0) {
        const promedio = (suma / contador).toFixed(1);

        document.getElementById("promedioGeneral").innerText = promedio;
        document.getElementById("resultadoGeneral").innerText =
            parseFloat(promedio) >= 6 ? "Aprobado" : "Reprobado";

        document.getElementById("recomendacion").innerText =
            mensajeGeneral(parseFloat(promedio));
    } else {
        document.getElementById("promedioGeneral").innerText = "-";
        document.getElementById("resultadoGeneral").innerText = "-";
        document.getElementById("recomendacion").innerText = "Ingresa tus calificaciones para obtener una recomendación.";

        if (mostrarAlertas) {
            alert("Ingresa al menos una materia con parcial y examen");
        }
    }

    return true;
}

function mensajePorCalificacion(calificacion) {
    if (calificacion >= 9) return "Excelente, muy buen desempeño.";
    if (calificacion >= 8) return "Muy bien, vas por buen camino.";
    if (calificacion >= 7) return "Bien, pero todavía puedes mejorar.";
    if (calificacion >= 6) return "Pasaste, pero debes estudiar más.";
    if (calificacion >= 5) return "Debiste estudiar más y sacar mejores parciales.";
    if (calificacion >= 4) return "Necesitas esforzarte mucho más.";
    return "Riesgo alto, necesitas apoyo y estudiar bastante.";
}

function mensajeGeneral(promedio) {
    if (promedio >= 9) return "Excelente trabajo, tus calificaciones muestran mucho esfuerzo.";
    if (promedio >= 8) return "Muy buen resultado, sigue estudiando para mantenerlo.";
    if (promedio >= 7) return "Buen resultado, pero puedes subir más tu promedio.";
    if (promedio >= 6) return "Aprobaste, pero necesitas reforzar tus materias.";
    if (promedio >= 5) return "Debiste estudiar más y sacar mejores calificaciones en los parciales.";
    return "Necesitas mejorar tus hábitos de estudio y prepararte mejor para los exámenes.";
}

async function cargarCalificacionesBD() {
    try {
        const respuesta = await fetch("/Home/CargarCalificaciones", {
            method: "GET",
            cache: "no-store"
        });

        if (!respuesta.ok) {
            console.warn("No se pudieron cargar calificaciones", respuesta.status);
            return;
        }

        const datos = await respuesta.json();

        if (!datos || datos.length === 0) {
            return;
        }

        document.getElementById("nombreAlumno").value = datos[0].nombreAlumno || "";
        document.getElementById("carrera").value = datos[0].carrera || "";

        datos.forEach((calificacion, index) => {
            const i = index + 1;

            if (i > TOTAL_MATERIAS) return;

            document.getElementById(`materia${i}`).value = calificacion.materia || "";
            document.getElementById(`parcial${i}`).value = calificacion.promedioParciales ?? "";
            document.getElementById(`examen${i}`).value = calificacion.calificacionExamen ?? "";
        });

        recalcularVistaSinAlertas();
    } catch (error) {
        console.error("Error al cargar calificaciones:", error);
    }
}

async function guardarCalificacionesBD(mostrarMensaje) {
    const calificaciones = [];
    const nombreAlumno = document.getElementById("nombreAlumno").value.trim();
    const carrera = document.getElementById("carrera").value;

    for (let i = 1; i <= TOTAL_MATERIAS; i++) {
        const materia = document.getElementById(`materia${i}`).value.trim();
        const parcialTexto = document.getElementById(`parcial${i}`).value;
        const examenTexto = document.getElementById(`examen${i}`).value;

        const parcial = parseFloat(parcialTexto);
        const examen = parseFloat(examenTexto);
        const necesita = parseFloat(document.getElementById(`necesitas${i}`).innerText);
        const final = parseFloat(document.getElementById(`final${i}`).innerText);

        if (materia !== "" || parcialTexto !== "" || examenTexto !== "") {
            calificaciones.push({
                nombreAlumno: nombreAlumno,
                carrera: carrera,
                materia: materia,
                promedioParciales: isNaN(parcial) ? null : parcial,
                necesitaExamen: isNaN(necesita) ? null : necesita,
                calificacionExamen: isNaN(examen) ? null : examen,
                calificacionFinal: isNaN(final) ? null : final,
                mensaje: document.getElementById(`resultado${i}`).innerText === "-"
                    ? ""
                    : document.getElementById(`resultado${i}`).innerText
            });
        }
    }

    try {
        const respuesta = await fetch("/Home/GuardarCalificaciones", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(calificaciones)
        });

        let resultado = {};
        try {
            resultado = await respuesta.json();
        } catch { }

        if (!respuesta.ok) {
            if (mostrarMensaje) {
                alert(resultado.mensaje || "No se pudieron guardar las calificaciones");
            }
            console.error(resultado.mensaje || "Error al guardar");
            return;
        }

        mostrarEstadoGuardado("Guardado en base de datos");

        if (mostrarMensaje) {
            alert(resultado.mensaje || "Calificaciones guardadas correctamente");
        }
    } catch (error) {
        if (mostrarMensaje) {
            alert("Error al guardar calificaciones en la base de datos");
        }
        console.error(error);
    }
}

function mostrarEstadoGuardado(texto) {
    let estado = document.getElementById("estadoGuardado");

    if (!estado) {
        estado = document.createElement("p");
        estado.id = "estadoGuardado";
        estado.style.color = "#00ff95";
        estado.style.fontWeight = "bold";
        estado.style.marginTop = "10px";

        const acciones = document.querySelector(".acciones");
        if (acciones) {
            acciones.insertAdjacentElement("afterend", estado);
        }
    }

    estado.innerText = texto;
}

async function limpiar() {
    const confirmar = confirm("¿Quieres borrar las materias y calificaciones guardadas de este estudiante?");

    if (!confirmar) return;

    document.getElementById("nombreAlumno").value = "";
    document.getElementById("carrera").value = "";
    document.getElementById("promedioGeneral").innerText = "-";
    document.getElementById("resultadoGeneral").innerText = "-";
    document.getElementById("recomendacion").innerText = "Ingresa tus calificaciones para obtener una recomendación.";

    crearTablaMaterias();
    configurarGuardadoAutomatico();

    await guardarCalificacionesBD(true);
}
