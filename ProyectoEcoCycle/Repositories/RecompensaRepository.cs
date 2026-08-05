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
            _db = factory.CreateDbContext();
        }

        public async Task<Recompensa> AddRecompensaAsync(Recompensa recompensa)
        {
            var addedEntity = await _db.Recompensas.AddAsync(recompensa);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteRecompensaAsync(int recompensaId)
        {
            var foundRecompensa = await _db.Recompensas
                .FirstOrDefaultAsync(e => e.IdRecompensa == recompensaId);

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
            return await _db.Recompensas
                .AsNoTracking()
                .OrderBy(r => r.PuntosNecesarios)
                .ThenBy(r => r.Nombre)
                .ToListAsync();
        }

        public async Task<Recompensa?> GetRecompensaByIdAsync(int recompensaId)
        {
            return await _db.Recompensas
                .FirstOrDefaultAsync(em => em.IdRecompensa == recompensaId);
        }

        public async Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa)
        {
            var foundRecompensa = await _db.Recompensas
                .FirstOrDefaultAsync(e => e.IdRecompensa == recompensa.IdRecompensa);

            if (foundRecompensa is null)
            {
                return recompensa;
            }

            foundRecompensa.Nombre = recompensa.Nombre;
            foundRecompensa.Descripcion = recompensa.Descripcion;
            foundRecompensa.PuntosNecesarios = recompensa.PuntosNecesarios;
            foundRecompensa.Activa = recompensa.Activa;
            foundRecompensa.Imagen = recompensa.Imagen;

            await _db.SaveChangesAsync();
            return foundRecompensa;
        }
    }
}
