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
            _db = factory.CreateDbContext();
        }

        public async Task<PuntoRecoleccion> AddPuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
        {
            var addedEntity = await _db.PuntosRecoleccion.AddAsync(puntoRecoleccion);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeletePuntoRecoleccionAsync(int puntoRecoleccionId)
        {
            var foundPunto = await _db.PuntosRecoleccion
                .FirstOrDefaultAsync(e => e.IdPunto == puntoRecoleccionId);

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
            return await _db.PuntosRecoleccion
                .AsNoTracking()
                .OrderBy(p => p.Direccion)
                .ToListAsync();
        }

        public async Task<PuntoRecoleccion?> GetPuntoRecoleccionByIdAsync(int puntoRecoleccionId)
        {
            return await _db.PuntosRecoleccion
                .FirstOrDefaultAsync(em => em.IdPunto == puntoRecoleccionId);
        }

        public async Task<PuntoRecoleccion> UpdatePuntoRecoleccionAsync(PuntoRecoleccion puntoRecoleccion)
        {
            var foundPunto = await _db.PuntosRecoleccion
                .FirstOrDefaultAsync(e => e.IdPunto == puntoRecoleccion.IdPunto);

            if (foundPunto is null)
            {
                return puntoRecoleccion;
            }

            foundPunto.Direccion = puntoRecoleccion.Direccion;
            foundPunto.Longitud = puntoRecoleccion.Longitud;
            foundPunto.Latitud = puntoRecoleccion.Latitud;
            foundPunto.IdEmpresa = puntoRecoleccion.IdEmpresa;
            foundPunto.Estado = puntoRecoleccion.Estado;
            foundPunto.Municipio = puntoRecoleccion.Municipio;
            await _db.SaveChangesAsync();
            return foundPunto;
        }
    }
}
