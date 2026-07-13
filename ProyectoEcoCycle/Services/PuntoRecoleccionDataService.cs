using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class PuntoRecoleccionDataService : IPuntoRecoleccionDataService
{
    private readonly IPuntoRecoleccionRepository _repository;

    public PuntoRecoleccionDataService(IPuntoRecoleccionRepository repository)
    {
        _repository = repository;
    }

    public Task<PuntoRecoleccion> AddPuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
    {
        return _repository.AddPuntoRecoleccionAsync(puntoRecoleccion);
    }

    public Task DeletePuntoRecoleccionAsync(int puntoRecoleccionId)
    {
        return _repository.DeletePuntoRecoleccionAsync(puntoRecoleccionId);
    }

    public async Task<IEnumerable<PuntoRecoleccion>> GetAllPuntoRecoleccionAsync()
    {
        return await _repository.GetAllPuntoRecoleccionAsync();
    }

    public async Task<PuntoRecoleccion?> GetPuntoRecoleccionByIdAsync(int puntoRecoleccionId)
    {
        return await _repository.GetPuntoRecoleccionByIdAsync(puntoRecoleccionId);
    }

    public Task<PuntoRecoleccion> UpdatePuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
    {
        return _repository.UpdatePuntoRecoleccionAsync(puntoRecoleccion);
    }
}