using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IEntregaRepository
    {
        Task<IEnumerable<Entrega>> GetAllEntregaAsync();

        Task<Entrega> GetEntregaByIdAsync(int entregaId);

        Task<Entrega> AddEntregaAsync(Entrega entrega);

        Task<Entrega> UpdateEntregaAsync(Entrega entrega);

        Task DeleteEntregaAsync(int entregaId);

    }
}
