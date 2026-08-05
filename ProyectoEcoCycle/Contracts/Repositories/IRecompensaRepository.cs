using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IRecompensaRepository
    {
        Task<IEnumerable<Recompensa>> GetAllRecompensaAsync();

        Task<Recompensa?> GetRecompensaByIdAsync(int recompensaId);

        Task<Recompensa> AddRecompensaAsync(Recompensa recompensa);

        Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa);

        Task DeleteRecompensaAsync(int recompensaId);
    }
}
