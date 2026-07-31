using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class NotificacionDataService : INotificacionDataService
{
    private readonly INotificacionRepository _repository;

    public NotificacionDataService(INotificacionRepository repository)
    {
        _repository = repository;
    }

    public Task<Notificacion> AddNotificacionAsync(Notificacion notificacion)
    {
        return _repository.AddNotificacionAsync(notificacion);
    }

    public Task DeleteNotificacionAsync(int notificacionId)
    {
        return _repository.DeleteNotificacionAsync(notificacionId);
    }

    public async Task<IEnumerable<Notificacion>> GetAllNotificacionAsync()
    {
        return await _repository.GetAllNotificacionAsync();
    }

    public async Task<Notificacion> GetNotificacionByIdAsync(int notificacionId)
    {
        return await _repository.GetNotificacionByIdAsync(notificacionId);
    }

    public async Task<IEnumerable<Notificacion>> GetNotificacionesUsuarioAsync(int idUsuario)
    {
        return await _repository.GetNotificacionesUsuarioAsync(idUsuario);
    }

    public async Task<int> ContarNoLeidasAsync(int idUsuario)
    {
        return await _repository.ContarNoLeidasAsync(idUsuario);
    }

    public Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion)
    {
        return _repository.UpdateNotificacionAsync(notificacion);
    }
    public async Task CrearNotificacionAsync(
    int idUsuario,
    string mensaje,
    string tipo)
    {
        await _repository.AddNotificacionAsync(new Notificacion
        {
            IdUsuario = idUsuario,
            Mensaje = mensaje,
            Tipo = tipo,
            Fecha = DateTime.Now,
            Leida = false
        });
    }

    public Task MarcarComoLeidasAsync(int idUsuario)
    {
        return _repository.MarcarComoLeidasAsync(idUsuario);
    }

    public Task MarcarComoLeidaAsync(int idNotificacion)
    {
        return _repository.MarcarComoLeidaAsync(idNotificacion);
    }
}