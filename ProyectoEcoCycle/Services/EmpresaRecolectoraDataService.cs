using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class EmpresaRecolectoraDataService : IEmpresaRecolectoraDataService
{
    private readonly IEmpresaRecolectoraRepository _repository;

    public EmpresaRecolectoraDataService(IEmpresaRecolectoraRepository repository)
    {
        _repository = repository;
    }

    public Task<EmpresaRecolectora> AddEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora)
    {
        return _repository.AddEmpresaRecolectoraAsync(empresaRecolectora);
    }

    public Task DeleteEmpresaRecolectoraAsync(int empresaRecolectoraId)
    {
        return _repository.DeleteEmpresaRecolectoraAsync(empresaRecolectoraId);
    }

    public async Task<IEnumerable<EmpresaRecolectora>> GetAllEmpresaRecolectoraAsync()
    {
        return await _repository.GetAllEmpresaRecolectoraAsync();
    }

    public async Task<EmpresaRecolectora?> GetEmpresaRecolectoraByIdAsync(int empresaRecolectoraId)
    {
        return await _repository.GetEmpresaRecolectoraByIdAsync(empresaRecolectoraId);
    }

    public Task<EmpresaRecolectora> UpdateEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora)
    {
        return _repository.UpdateEmpresaRecolectoraAsync(empresaRecolectora);
    }

    public Task<Dictionary<int, double>> GetPesoAcumuladoPorEmpresaAsync()
    {
        return _repository.GetPesoAcumuladoPorEmpresaAsync();
    }
}