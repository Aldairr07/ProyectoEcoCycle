using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class RecompensaDataService : IRecompensaDataService
{
    private readonly IRecompensaRepository _repository;

    public RecompensaDataService(IRecompensaRepository repository)
    {
        _repository = repository;
    }

    public Task<Recompensa> AddRecompensaAsync(Recompensa recompensa)
    {
        return _repository.AddRecompensaAsync(recompensa);
    }

    public Task DeleteRecompensaAsync(int recompensaId)
    {
        return _repository.DeleteRecompensaAsync(recompensaId);
    }

    public async Task<IEnumerable<Recompensa>> GetAllRecompensaAsync()
    {
        return await _repository.GetAllRecompensaAsync();
    }

    public async Task<Recompensa> GetRecompensaByIdAsync(int recompensaId)
    {
        return await _repository.GetRecompensaByIdAsync(recompensaId);
    }

    public Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa)
    {
        return _repository.UpdateRecompensaAsync(recompensa);
    }
}