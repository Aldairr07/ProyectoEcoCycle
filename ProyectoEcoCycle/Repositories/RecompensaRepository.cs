using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class RecompensaRepository : IDisposable, IRecompensaRepository
    {
        private readonly EcocycleDBContext _db;

        public RecompensaRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();

        }

        public async Task<Recompensa> AddRecompensaAsync(Recompensa recompensa)
        {
            var addedEntity = await _db.Recompensas.AddAsync(recompensa);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteRecompensaAsync(int recompensaId)
        {
            var foundRecompensa = await _db.Recompensas.FirstOrDefaultAsync(e => e.IdRecompensa.Equals(recompensaId));

            if (foundRecompensa is null)
            {
                return;
            }
            _db.Recompensas.Remove(foundRecompensa);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Recompensa>> GetAllRecompensaAsync()
        {
            return await _db.Recompensas.ToListAsync();
        }

        public async Task<Recompensa> GetRecompensaByIdAsync(int recompensaId)
        {
            return await _db.Recompensas.FirstOrDefaultAsync(em => em.IdRecompensa.Equals(recompensaId));
        }

        public async Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa)
        {
            var foundRecompensa = await _db.Recompensas.FirstOrDefaultAsync(e => e.IdRecompensa.Equals(recompensa.IdRecompensa));
            await _db.SaveChangesAsync();
            return null;
        }
    }
}
