using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class NotificacionRepository : IDisposable, INotificacionRepository
    {
        private readonly EcocycleDBContext _db;

        public NotificacionRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();

        }
        public async Task<Notificacion> AddNotificacionAsync(Notificacion notificacion)
        {
            var addedEntity = await _db.Notificaciones.AddAsync(notificacion);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteNotificacionAsync(int notificacionId)
        {
            var foundNotificacion = await _db.Notificaciones.FirstOrDefaultAsync(e => e.IdNotificacion.Equals(notificacionId));

            if (foundNotificacion is null)
            {
                return;
            }
            _db.Notificaciones.Remove(foundNotificacion);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
           _db.Dispose();
        }

        public async Task<IEnumerable<Notificacion>> GetAllNotificacionAsync()
        {
            return await _db.Notificaciones.ToListAsync();
        }

        public async Task<Notificacion> GetNotificacionByIdAsync(int notificacionId)
        {
            return await _db.Notificaciones.FirstOrDefaultAsync(em => em.IdNotificacion.Equals(notificacionId));
        }

        public async Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion)
        {
            var foundNotificacion = await _db.Notificaciones.FirstOrDefaultAsync(e => e.IdNotificacion.Equals(notificacion.IdNotificacion));
            await _db.SaveChangesAsync();
            return null;
        }
    }
}
