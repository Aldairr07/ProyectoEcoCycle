using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class EntregaDataService : IEntregaDataService
{
    private readonly IEntregaRepository _repository;

    public EntregaDataService(IEntregaRepository repository)
    {
        _repository = repository;
    }

    public Task<Entrega> AddEntregaAsync(Entrega entrega)
    {
        return _repository.AddEntregaAsync(entrega);
    }

    public Task DeleteEntregaAsync(int entregaId)
    {
        return _repository.DeleteEntregaAsync(entregaId);
    }

    public async Task<IEnumerable<Entrega>> GetAllEntregaAsync()
    {
        return await _repository.GetAllEntregaAsync();
    }

    public async Task<Entrega> GetEntregaByIdAsync(int entregaId)
    {
        return await _repository.GetEntregaByIdAsync(entregaId);
    }

    public Task<Entrega> UpdateEntregaAsync(Entrega entrega)
    {
        return _repository.UpdateEntregaAsync(entrega);
    }
}