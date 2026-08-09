using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface ITarifaMaterialRepository
    {
        Task<IEnumerable<TarifaMaterial>> GetAllTarifaMaterialAsync();

        Task<TarifaMaterial?> GetTarifaMaterialByIdAsync(int tarifaMaterialId);

        Task<TarifaMaterial> AddTarifaMaterialAsync(TarifaMaterial tarifaMaterial);

        Task<TarifaMaterial> UpdateTarifaMaterialAsync(TarifaMaterial tarifaMaterial);

        Task DeleteTarifaMaterialAsync(int tarifaMaterialId);
    }
}
