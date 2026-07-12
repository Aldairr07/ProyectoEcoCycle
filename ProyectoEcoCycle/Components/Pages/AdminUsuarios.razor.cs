using Microsoft.JSInterop;
using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Components.Pages
{
    public partial class AdminUsuarios
    {
        protected List<Usuario> usuarios = new();

        protected List<Usuario> usuariosFiltrados = new();

        protected Usuario usuarioEditar = new();

        protected bool mostrarFormulario = false;

        protected string mensaje = "";

        protected bool esExito = true;

        protected CambiarPasswordModel passwordModel = new();

        protected bool mostrarPassword = false;

        private string textoBusqueda = "";

        protected string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                textoBusqueda = value;
                Filtrar();
            }
        }
        protected override async Task OnInitializedAsync()
        {
            usuarios = (await UsuarioDataService
                        .GetAllUsuarioAsync())
                        .ToList();

            usuariosFiltrados = usuarios;
        }

        protected void Editar(Usuario usuario)
        {
            if (usuario.Rol == UsuarioRoles.Administrador)
            {
                mensaje = "No se recomienda modificar otro administrador.";

                esExito = false;
            }
            usuarioEditar = new Usuario
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Rol = usuario.Rol,
                Puntos = usuario.Puntos
            };

            mostrarFormulario = true;
        }
        protected void CambiarPassword(Usuario usuario)
        {
            passwordModel = new CambiarPasswordModel
            {
                IdUsuario = usuario.IdUsuario
            };

            mostrarPassword = true;
        }
        protected async Task Eliminar(Usuario usuario)
        {
            if (usuario.Rol == UsuarioRoles.Administrador)
            {
                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Error",
                    "No puede eliminar un administrador",
                    "error");

                esExito = false;

                return;
            }
            try
            {
                await UsuarioDataService.DeleteUsuarioAsync(usuario.IdUsuario);

                usuarios = (await UsuarioDataService
                    .GetAllUsuarioAsync())
                    .ToList();

                Filtrar();

                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Correcto",
                    "Usuario eliminado correctamente",
                    "success");

                esExito = true;
            }
            catch
            {
                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Error",
                    "Ocurrió un problema, intente de nuevo",
                    "error");

                esExito = false;
            }
        }

        protected void Filtrar()
        {
            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                usuariosFiltrados = usuarios;
                return;
            }

            usuariosFiltrados = usuarios
                .Where(x =>
                    x.Nombre.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase)
                    ||
                    x.Correo.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        protected async Task GuardarCambios()
        {
            try
            {
                await UsuarioDataService.UpdateUsuarioAsync(usuarioEditar);

                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Correcto",
                    "Usuario actualizado correctamente",
                    "success");

                esExito = true;

                usuarios = (await UsuarioDataService
                    .GetAllUsuarioAsync())
                    .ToList();

                Filtrar();

                mostrarFormulario = false;
            }
            catch
            {
                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Error",
                    "Ocurrió un problema",
                    "error");

                esExito = false;
            }
            usuarioEditar = new Usuario();
        }
        protected void Cancelar()
        {
            mostrarFormulario = false;
        }
        protected async Task GuardarPassword()
        {
            try
            {
                await UsuarioDataService.CambiarPasswordAsync(
                    passwordModel.IdUsuario,
                    passwordModel.NuevaPassword);

                await JS.InvokeVoidAsync(
                    "MostrarMensaje",
                    "Correcto",
                    "La contraseña fue actualizada correctamente",
                    "success");


                esExito = true;

                mostrarPassword = false;
            }
            catch
            {
                await JS.InvokeVoidAsync(
                "MostrarMensaje",
                "Error",
                "Ocurrió un error al actualizar la contraseña",
                "error");

                esExito = false;
            }
            passwordModel = new CambiarPasswordModel();
        }
        protected void CancelarPassword()
        {
            mostrarPassword = false;
        }
    }
}
