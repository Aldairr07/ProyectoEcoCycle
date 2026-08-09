using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface ITarifaMaterialDataService
    {
        Task<IEnumerable<TarifaMaterial>> GetAllTarifaMaterialAsync();

        Task<TarifaMaterial?> GetTarifaMaterialByIdAsync(int tarifaMaterialId);

        Task<TarifaMaterial> AddTarifaMaterialAsync(TarifaMaterial tarifaMaterial);

        Task<TarifaMaterial> UpdateTarifaMaterialAsync(TarifaMaterial tarifaMaterial);

        Task DeleteTarifaMaterialAsync(int tarifaMaterialId);
    }
}
