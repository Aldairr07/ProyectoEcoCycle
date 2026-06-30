using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface INotificacionRepository
    {
        Task<IEnumerable<Notificacion>> GetAllNotificacionAsync();

        Task<Notificacion> GetNotificacionByIdAsync(int notificacionId);

        Task<Notificacion> AddNotificacionAsync(Notificacion notificacion);

        Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion);

        Task DeleteNotificacionAsync(int notificacionId);
    }
}
