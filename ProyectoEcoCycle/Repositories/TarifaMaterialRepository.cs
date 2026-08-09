using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class TarifaMaterialRepository : IDisposable, ITarifaMaterialRepository
    {
        private readonly EcocycleDBContext _db;

        public TarifaMaterialRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public async Task<TarifaMaterial> AddTarifaMaterialAsync(TarifaMaterial tarifaMaterial)
        {
            var addedEntity = await _db.TarifasMateriales.AddAsync(tarifaMaterial);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteTarifaMaterialAsync(int tarifaMaterialId)
        {
            var foundTarifa = await _db.TarifasMateriales
                .FirstOrDefaultAsync(e => e.IdTarifa == tarifaMaterialId);

            if (foundTarifa is null)
            {
                return;
            }

            _db.TarifasMateriales.Remove(foundTarifa);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<TarifaMaterial>> GetAllTarifaMaterialAsync()
        {
            return await _db.TarifasMateriales.AsNoTracking().ToListAsync();
        }

        public async Task<TarifaMaterial?> GetTarifaMaterialByIdAsync(int tarifaMaterialId)
        {
            return await _db.TarifasMateriales
                .FirstOrDefaultAsync(e => e.IdTarifa == tarifaMaterialId);
        }

        public async Task<TarifaMaterial> UpdateTarifaMaterialAsync(TarifaMaterial tarifaMaterial)
        {
            var foundTarifa = await _db.TarifasMateriales
                .FirstOrDefaultAsync(e => e.IdTarifa == tarifaMaterial.IdTarifa);

            if (foundTarifa is null)
            {
                return tarifaMaterial;
            }

            foundTarifa.Tipo = tarifaMaterial.Tipo;
            foundTarifa.PuntosPorKg = tarifaMaterial.PuntosPorKg;
            foundTarifa.Activo = tarifaMaterial.Activo;

            await _db.SaveChangesAsync();
            return foundTarifa;
        }
    }
}
