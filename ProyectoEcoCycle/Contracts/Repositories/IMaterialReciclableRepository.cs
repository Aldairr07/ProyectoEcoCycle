using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Contracts.Repositories
{
    public interface IMaterialReciclableRepository
    {
        Task<IEnumerable<MaterialReciclable>> GetAllMaterialReciclableAsync();

        Task<MaterialReciclable> GetMaterialReciclableByIdAsync(int materialReciclableId);

        Task<MaterialReciclable> AddMaterialReciclableAsync(MaterialReciclable materialReciclable);

        Task<MaterialReciclable> UpdateMaterialReciclableAsync(MaterialReciclable materialReciclable);

        Task DeleteMaterialReciclableAsync(int materialReciclableId);

    }
}
