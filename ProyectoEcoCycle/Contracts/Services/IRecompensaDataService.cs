using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IRecompensaDataService
    {
        Task<IEnumerable<Recompensa>> GetAllRecompensaAsync();

        Task<Recompensa?> GetRecompensaByIdAsync(int recompensaId);

        Task<Recompensa> AddRecompensaAsync(Recompensa recompensa);

        Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa);

        Task DeleteRecompensaAsync(int recompensaId);

        Task<AuthResult> CanjearRecompensaAsync(int usuarioId, int recompensaId);
    }
}
