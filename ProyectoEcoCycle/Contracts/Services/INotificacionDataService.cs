using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface INotificacionDataService
    {
        Task<IEnumerable<Notificacion>> GetAllNotificacionAsync();

        Task<Notificacion> GetNotificacionByIdAsync(int notificacionId);

        Task<Notificacion> AddNotificacionAsync(Notificacion notificacion);

        Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion);

        Task DeleteNotificacionAsync(int notificacionId);

    }
}
