using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IUsuarioRecompensaDataService
    {
        Task<IEnumerable<Usuario>> GetAllUsuarioAsync();

        Task<Usuario> GetUsuarioByIdAsync(int usuarioId);

        Task<Usuario> AddUsuarioAsync(Usuario usuario);

        Task<Usuario> UpdateUsuarioAsync(Usuario usuario);

        Task DeleteUsuarioAsync(int usuarioId);

    }
}
