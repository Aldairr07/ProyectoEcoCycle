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

    public Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion)
    {
        return _repository.UpdateNotificacionAsync(notificacion);
    }
}