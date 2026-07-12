window.MostrarMensaje = (titulo, texto, icono) => {

    Swal.fire({
        title: titulo,
        text: texto,
        icon: icono,
        confirmButtonColor: "#198754"
    });

}