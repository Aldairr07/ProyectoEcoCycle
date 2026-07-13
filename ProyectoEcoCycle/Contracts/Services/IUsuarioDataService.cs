using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IUsuarioDataService
    {
        Task<IEnumerable<Usuario>> GetAllUsuarioAsync();

        Task<Usuario?> GetUsuarioByIdAsync(int usuarioId);

        Task<Usuario?> GetUsuarioByCorreoAsync(string correo);

        Task<bool> CorreoExisteAsync(string correo);

        Task<Usuario> AddUsuarioAsync(Usuario usuario);

        Task<Usuario> UpdateUsuarioAsync(Usuario usuario);

        Task DeleteUsuarioAsync(int usuarioId);

        Task<AuthResult> RegistrarUsuarioAsync(RegisterModel model);

        Task<AuthResult> IniciarSesionAsync(LoginModel model);

        Task<AuthResult> CambiarRolAsync(int usuarioId, string nuevoRol);
        Task CambiarPasswordAsync(int idUsuario, string passwordHash);

    }
}
