using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class MaterialReciclableRepository : IDisposable, IMaterialReciclableRepository
    {

        private readonly EcocycleDBContext _db;

        public MaterialReciclableRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();
        }

        public async Task<MaterialReciclable> AddMaterialReciclableAsync(MaterialReciclable materialReciclable)
        {
            var addedEntity = await _db.MaterialesReciclables.AddAsync(materialReciclable);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteMaterialReciclableAsync(int materialReciclableId)
        {
            var foundMaterial = await _db.MaterialesReciclables.FirstOrDefaultAsync(e => e.IdMaterial.Equals(materialReciclableId));

            if (foundMaterial is null)
            {
                return;
            }
            _db.MaterialesReciclables.Remove(foundMaterial);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<MaterialReciclable>> GetAllMaterialReciclableAsync()
        {
            return await _db.MaterialesReciclables.ToListAsync();
        }

        public async Task<MaterialReciclable> GetMaterialReciclableByIdAsync(int materialReciclableId)
        {
            return await _db.MaterialesReciclables.FirstOrDefaultAsync(em => em.IdMaterial.Equals(materialReciclableId));
        }
        

        public async Task<MaterialReciclable> UpdateMaterialReciclableAsync(MaterialReciclable materialReciclable)
        {
            var foundEmployee = await _db.MaterialesReciclables.FirstOrDefaultAsync(e => e.IdMaterial.Equals(materialReciclable.IdMaterial));

            await _db.SaveChangesAsync();
            return null;

        }
    }
}
