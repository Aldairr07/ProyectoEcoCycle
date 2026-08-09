using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface ISolicitudRecogidaRepository
    {
        Task<IEnumerable<SolicitudRecogida>> GetAllSolicitudRecogidaAsync();

        Task<SolicitudRecogida> GetSolicitudRecogidaByIdAsync(int solicitudId);

        Task<SolicitudRecogida> AddSolicitudRecogidaAsync(SolicitudRecogida solicitud);

        Task<SolicitudRecogida> UpdateSolicitudRecogidaAsync(SolicitudRecogida solicitud);

        Task DeleteSolicitudRecogidaAsync(int solicitudId);
    }
}
