using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class TarifaMaterialDataService : ITarifaMaterialDataService
{
    private readonly ITarifaMaterialRepository _repository;

    public TarifaMaterialDataService(ITarifaMaterialRepository repository)
    {
        _repository = repository;
    }

    public Task<TarifaMaterial> AddTarifaMaterialAsync(TarifaMaterial tarifaMaterial)
    {
        return _repository.AddTarifaMaterialAsync(tarifaMaterial);
    }

    public Task DeleteTarifaMaterialAsync(int tarifaMaterialId)
    {
        return _repository.DeleteTarifaMaterialAsync(tarifaMaterialId);
    }

    public async Task<IEnumerable<TarifaMaterial>> GetAllTarifaMaterialAsync()
    {
        return await _repository.GetAllTarifaMaterialAsync();
    }

    public async Task<TarifaMaterial?> GetTarifaMaterialByIdAsync(int tarifaMaterialId)
    {
        return await _repository.GetTarifaMaterialByIdAsync(tarifaMaterialId);
    }

    public Task<TarifaMaterial> UpdateTarifaMaterialAsync(TarifaMaterial tarifaMaterial)
    {
        return _repository.UpdateTarifaMaterialAsync(tarifaMaterial);
    }
}
