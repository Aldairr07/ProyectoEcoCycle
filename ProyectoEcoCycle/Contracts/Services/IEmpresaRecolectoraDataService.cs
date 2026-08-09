using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IEmpresaRecolectoraDataService
    {
        Task<IEnumerable<EmpresaRecolectora>> GetAllEmpresaRecolectoraAsync();

        Task<EmpresaRecolectora?> GetEmpresaRecolectoraByIdAsync(int empresaRecolectoraId);

        Task<EmpresaRecolectora> AddEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora);

        Task<EmpresaRecolectora> UpdateEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora);

        Task DeleteEmpresaRecolectoraAsync(int empresaRecolectoraId);

        Task<Dictionary<int, double>> GetPesoAcumuladoPorEmpresaAsync();

    }
}
