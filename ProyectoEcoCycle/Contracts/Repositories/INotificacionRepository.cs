using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface INotificacionRepository
    {
        Task<IEnumerable<Notificacion>> GetAllNotificacionAsync();

        Task<Notificacion> GetNotificacionByIdAsync(int notificacionId);

        Task<IEnumerable<Notificacion>> GetNotificacionesUsuarioAsync(int idUsuario);
        Task<int> ContarNoLeidasAsync(int idUsuario);

        Task<Notificacion> AddNotificacionAsync(Notificacion notificacion);

        Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion);

        Task DeleteNotificacionAsync(int notificacionId);
        Task MarcarComoLeidasAsync(int idUsuario);
        Task MarcarComoLeidaAsync(int idNotificacion);
    }
}
