using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IUsuarioRecompensaRepository
    {
        Task<IEnumerable<UsuarioRecompensa>> GetAllUsuarioRecompensaAsync();

        Task<IEnumerable<UsuarioRecompensa>> GetUsuarioRecompensasByUsuarioAsync(int usuarioId);

        Task<UsuarioRecompensa?> GetUsuarioRecompensaAsync(int usuarioId, int recompensaId);

        Task<bool> ExisteCanjeAsync(int usuarioId, int recompensaId);

        Task<UsuarioRecompensa> AddUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa);

        Task DeleteUsuarioRecompensaAsync(int usuarioId, int recompensaId);
    }
}
