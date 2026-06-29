using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Services
{
    public interface IMaterialReciclableDataService
    {
        Task<IEnumerable<MaterialReciclable>> GetAllMaterialReciclableAsync();

        Task<MaterialReciclable> GetMaterialReciclableByIdAsync(int materialReciclableId);

        Task<MaterialReciclable> AddMaterialReciclableAsync(MaterialReciclable materialReciclable);

        Task<MaterialReciclable> UpdateMaterialReciclableAsync(MaterialReciclable materialReciclable);

        Task DeleteMaterialReciclableAsync(int materialReciclableId);

    }
}
