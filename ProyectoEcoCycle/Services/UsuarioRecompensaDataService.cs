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

    public Task DeleteUsuarioRecompensaAsync(int usuarioId, int recompensaId)
    {
        return _repository.DeleteUsuarioRecompensaAsync(usuarioId, recompensaId);
    }

    public Task<bool> ExisteCanjeAsync(int usuarioId, int recompensaId)
    {
        return _repository.ExisteCanjeAsync(usuarioId, recompensaId);
    }

    public Task<IEnumerable<UsuarioRecompensa>> GetAllUsuarioRecompensaAsync()
    {
        return _repository.GetAllUsuarioRecompensaAsync();
    }

    public Task<UsuarioRecompensa?> GetUsuarioRecompensaAsync(int usuarioId, int recompensaId)
    {
        return _repository.GetUsuarioRecompensaAsync(usuarioId, recompensaId);
    }

    public Task<IEnumerable<UsuarioRecompensa>> GetUsuarioRecompensasByUsuarioAsync(int usuarioId)
    {
        return _repository.GetUsuarioRecompensasByUsuarioAsync(usuarioId);
    }
}
