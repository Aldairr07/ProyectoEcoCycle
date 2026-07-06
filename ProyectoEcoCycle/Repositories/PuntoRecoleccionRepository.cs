using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class PuntoRecoleccionRepository : IDisposable, IPuntoRecoleccionRepository
    {
        private readonly EcocycleDBContext _db;

        public PuntoRecoleccionRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();

        }

        public async Task<PuntoRecoleccion> AddPuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
        {
            var addedEntity = await _db.PuntosRecoleccion.AddAsync(puntoRecoleccion);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeletePuntoRecoleccionAsync(int puntoRecoleccionId)
        {
            var foundPunto = await _db.PuntosRecoleccion.FirstOrDefaultAsync(e => e.IdPunto.Equals(puntoRecoleccionId));

            if (foundPunto is null)
            {
                return;
            }
            _db.PuntosRecoleccion.Remove(foundPunto);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<PuntoRecoleccion>> GetAllPuntoRecoleccionAsync()
        {
            return await _db.PuntosRecoleccion.ToListAsync();
        }

        public async Task<PuntoRecoleccion> GetPuntoRecoleccionByIdAsync(int puntoRecoleccionId)
        {
            return await _db.PuntosRecoleccion.FirstOrDefaultAsync(em => em.IdPunto.Equals(puntoRecoleccionId));
        }

        public async Task<PuntoRecoleccion> UpdatePuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
        {
            var foundPunto = await _db.PuntosRecoleccion.FirstOrDefaultAsync(e => e.IdPunto.Equals(puntoRecoleccion.IdPunto));
            await _db.SaveChangesAsync();
            return null;
        }
    }
}
