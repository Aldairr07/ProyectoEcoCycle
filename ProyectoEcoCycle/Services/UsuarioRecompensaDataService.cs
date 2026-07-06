using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class UsuarioRecompensaDataService : IUsuarioRecompensaDataService
{
    private readonly IUsuarioRecompensaRepository _repository;

    public UsuarioRecompensaDataService(IUsuarioRecompensaRepository repository)
    {
        _repository = repository;
    }

    public Task<UsuarioRecompensa> AddUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa)
    {
        return _repository.AddUsuarioRecompensaAsync(usuarioRecompensa);
    }

    public Task DeleteUsuarioRecompensaAsync(int usuarioRecompensaId)
    {
        return _repository.DeleteUsuarioRecompensaAsync(usuarioRecompensaId);
    }

    public async Task<IEnumerable<UsuarioRecompensa>> GetAllUsuarioRecompensaAsync()
    {
        return await _repository.GetAllUsuarioRecompensaAsync();
    }

    public async Task<UsuarioRecompensa> GetUsuarioRecompensaByIdAsync(int usuarioRecompensaId)
    {
        return await _repository.GetUsuarioRecompensaByIdAsync(usuarioRecompensaId);
    }

    public Task<UsuarioRecompensa> UpdateUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa)
    {
        return _repository.UpdateUsuarioRecompensaAsync(usuarioRecompensa);
    }
}