using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IPuntoRecoleccionRepository
    {
        Task<IEnumerable<PuntoRecoleccion>> GetAllPuntoRecoleccionAsync();

        Task<PuntoRecoleccion?> GetPuntoRecoleccionByIdAsync(int puntoRecoleccionId);

        Task<PuntoRecoleccion> AddPuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion);

        Task<PuntoRecoleccion> UpdatePuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion);

        Task DeletePuntoRecoleccionAsync(int puntoRecoleccionId);
    }
}
