using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IUsuarioRecompensaRepository
    {
        Task<IEnumerable<UsuarioRecompensa>> GetAllUsuarioRecompensaAsync();

        Task<UsuarioRecompensa> GetUsuarioRecompensaByIdAsync(int usuarioRecompensaId);

        Task<UsuarioRecompensa> AddUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa);

        Task<UsuarioRecompensa> UpdateUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa);

        Task DeleteUsuarioRecompensaAsync(int usuarioRecompensaId);
    }
}
