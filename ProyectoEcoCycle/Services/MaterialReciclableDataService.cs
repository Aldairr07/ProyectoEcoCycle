using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Shared.Domain;

public class MaterialReciclableDataService : IMaterialReciclableDataService
{
    private readonly IMaterialReciclableRepository _repository;

    public MaterialReciclableDataService(IMaterialReciclableRepository repository)
    {
        _repository = repository;
    }

    public Task<MaterialReciclable> AddMaterialReciclableAsync(MaterialReciclable materialReciclable)
    {
        return _repository.AddMaterialReciclableAsync(materialReciclable);
    }

    public Task DeleteMaterialReciclableAsync(int materialReciclableId)
    {
        return _repository.DeleteMaterialReciclableAsync(materialReciclableId);
    }

    public async Task<IEnumerable<MaterialReciclable>> GetAllMaterialReciclableAsync()
    {
        return await _repository.GetAllMaterialReciclableAsync();
    }

    public async Task<MaterialReciclable> GetMaterialReciclableByIdAsync(int materialReciclableId)
    {
        return await _repository.GetMaterialReciclableByIdAsync(materialReciclableId);
    }

    public Task<MaterialReciclable> UpdateMaterialReciclableAsync(MaterialReciclable materialReciclable)
    {
        return _repository.UpdateMaterialReciclableAsync(materialReciclable);
    }
}