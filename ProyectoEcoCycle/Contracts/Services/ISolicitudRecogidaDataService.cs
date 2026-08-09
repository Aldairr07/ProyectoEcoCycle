using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface ISolicitudRecogidaDataService
    {
        Task<IEnumerable<SolicitudRecogida>> GetAllSolicitudRecogidaAsync();

        Task<SolicitudRecogida> GetSolicitudRecogidaByIdAsync(int solicitudId);

        Task<SolicitudRecogida> AddSolicitudRecogidaAsync(SolicitudRecogida solicitud);

        Task<SolicitudRecogida> UpdateSolicitudRecogidaAsync(SolicitudRecogida solicitud);

        Task DeleteSolicitudRecogidaAsync(int solicitudId);
    }
}
