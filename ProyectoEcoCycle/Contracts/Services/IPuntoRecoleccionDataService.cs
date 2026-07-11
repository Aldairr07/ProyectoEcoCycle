using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IPuntoRecoleccionDataService
    {
        Task<IEnumerable<PuntoRecoleccion>> GetAllPuntoRecoleccionAsync();

        Task<PuntoRecoleccion?> GetPuntoRecoleccionByIdAsync(int puntoRecoleccionId);

        Task<PuntoRecoleccion> AddPuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion);

        Task<PuntoRecoleccion> UpdatePuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion);

        Task DeletePuntoRecoleccionAsync(int puntoRecoleccionId);

    }
}
