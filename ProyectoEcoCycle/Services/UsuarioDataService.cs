using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class UsuarioDataService : IUsuarioDataService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioDataService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    public Task<Usuario> AddUsuarioAsync(Usuario usuario)
    {
        return _repository.AddUsuarioAsync(usuario);
    }

    public Task DeleteUsuarioAsync(int usuarioId)
    {
        return _repository.DeleteUsuarioAsync(usuarioId);
    }

    public async Task<IEnumerable<Usuario>> GetAllUsuarioAsync()
    {
        return await _repository.GetAllUsuarioAsync();
    }

    public async Task<Usuario> GetUsuarioByIdAsync(int usuarioId)
    {
        return await _repository.GetUsuarioByIdAsync(usuarioId);
    }

    public Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
    {
        return _repository.UpdateUsuarioAsync(usuario);
    }
}