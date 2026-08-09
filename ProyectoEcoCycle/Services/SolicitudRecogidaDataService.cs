using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class SolicitudRecogidaDataService : ISolicitudRecogidaDataService
{
    private readonly ISolicitudRecogidaRepository _repository;

    public SolicitudRecogidaDataService(ISolicitudRecogidaRepository repository)
    {
        _repository = repository;
    }

    public Task<SolicitudRecogida> AddSolicitudRecogidaAsync(SolicitudRecogida solicitud)
    {
        return _repository.AddSolicitudRecogidaAsync(solicitud);
    }

    public Task DeleteSolicitudRecogidaAsync(int solicitudId)
    {
        return _repository.DeleteSolicitudRecogidaAsync(solicitudId);
    }

    public async Task<IEnumerable<SolicitudRecogida>> GetAllSolicitudRecogidaAsync()
    {
        return await _repository.GetAllSolicitudRecogidaAsync();
    }

    public async Task<SolicitudRecogida> GetSolicitudRecogidaByIdAsync(int solicitudId)
    {
        return await _repository.GetSolicitudRecogidaByIdAsync(solicitudId);
    }

    public Task<SolicitudRecogida> UpdateSolicitudRecogidaAsync(SolicitudRecogida solicitud)
    {
        return _repository.UpdateSolicitudRecogidaAsync(solicitud);
    }
}
