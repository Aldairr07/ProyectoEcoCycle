using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class EntregaRepository : IDisposable, IEntregaRepository
    {
        private readonly EcocycleDBContext _db;

        public EntregaRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();
        }

        public async Task<Entrega> AddEntregaAsync(Entrega entrega)
        {
            var addedEntity = await _db.Entregas.AddAsync(entrega);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteEntregaAsync(int entregaId)
        {
            var foundEntrega = await _db.Entregas.FirstOrDefaultAsync(e => e.IdEntrega.Equals(entregaId));

            if (foundEntrega is null)
            {
                return;
            }
            _db.Entregas.Remove(foundEntrega);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Entrega>> GetAllEntregaAsync()
        {
            return await _db.Entregas.ToListAsync();
        }

        public async Task<Entrega> GetEntregaByIdAsync(int entregaId)
        {
            return await _db.Entregas.FirstOrDefaultAsync(em => em.IdEntrega.Equals(entregaId));
        }

        public async Task<Entrega> UpdateEntregaAsync(Entrega entrega)
        {
            var foundEntrega = await _db.Entregas.FirstOrDefaultAsync(e => e.IdEntrega.Equals(entrega.IdEntrega));

            if (foundEntrega is null)
            {
                return entrega;
            }

            foundEntrega.Fecha = entrega.Fecha;
            foundEntrega.Estado = entrega.Estado;
            foundEntrega.IdUsuario = entrega.IdUsuario;
            foundEntrega.IdMaterial = entrega.IdMaterial;
            foundEntrega.PuntosCalculados = entrega.PuntosCalculados;
            foundEntrega.Observaciones = entrega.Observaciones;
            foundEntrega.FechaRevision = entrega.FechaRevision;
            foundEntrega.IdAdministradorRevision = entrega.IdAdministradorRevision;
            foundEntrega.ComentarioRevision = entrega.ComentarioRevision;

            await _db.SaveChangesAsync();
            return foundEntrega;
        }
    }
}
