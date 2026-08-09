using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IEmpresaRecolectoraRepository
    {
        Task<IEnumerable<EmpresaRecolectora>> GetAllEmpresaRecolectoraAsync();

        Task<EmpresaRecolectora?> GetEmpresaRecolectoraByIdAsync(int empresaRecolectoraId);

        Task<EmpresaRecolectora> AddEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora);

        Task<EmpresaRecolectora> UpdateEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora);

        Task DeleteEmpresaRecolectoraAsync(int empresaRecolectoraId);

        /// <summary>
        /// Suma, en kilogramos, el peso de todas las entregas aprobadas de cada empresa
        /// (a través de los puntos de recolección que le pertenecen). Las empresas sin
        /// entregas aprobadas no aparecen en el diccionario devuelto.
        /// </summary>
        Task<Dictionary<int, double>> GetPesoAcumuladoPorEmpresaAsync();
    }
}
