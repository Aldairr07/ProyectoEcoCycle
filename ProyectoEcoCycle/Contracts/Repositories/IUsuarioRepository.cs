using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllUsuarioAsync();

        Task<Usuario?> GetUsuarioByIdAsync(int usuarioId);

        Task<Usuario?> GetUsuarioByCorreoAsync(string correo);

        Task<bool> CorreoExisteAsync(string correo);

        Task<Usuario> AddUsuarioAsync(Usuario usuario);

        Task<Usuario> UpdateUsuarioAsync(Usuario usuario);

        Task DeleteUsuarioAsync(int usuarioId);

        Task CambiarPasswordAsync(int idUsuario, string passwordHash);
    }
}
