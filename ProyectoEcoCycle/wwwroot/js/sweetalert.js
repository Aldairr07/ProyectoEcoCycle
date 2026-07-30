window.MostrarMensaje = (titulo, texto, icono) => {

    Swal.fire({
        title: titulo,
        text: texto,
        icon: icono,
        confirmButtonColor: "#198754"
    });

}

window.ConfirmarEliminacion = async () => {

    const resultado = await Swal.fire({
        title: "¿Eliminar cuenta?",
        text: "Esta acción es permanente y no se puede deshacer.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#dc3545",
        cancelButtonColor: "#6c757d",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar"
    });

    return resultado.isConfirmed;

}