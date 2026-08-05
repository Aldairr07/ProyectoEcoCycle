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
            return await _db.Notificaciones
                .AsNoTracking()
                .OrderByDescending(n => n.Fecha)
                .ToListAsync();
        }
        public async Task<Notificacion> GetNotificacionByIdAsync(int notificacionId)
        {
            return await _db.Notificaciones.FirstOrDefaultAsync(em => em.IdNotificacion.Equals(notificacionId));
        }

        public async Task<Notificacion> UpdateNotificacionAsync(Notificacion notificacion)
        {
            var foundNotificacion = await _db.Notificaciones
                .FirstOrDefaultAsync(e => e.IdNotificacion == notificacion.IdNotificacion);

            if (foundNotificacion is null)
            {
                return notificacion;
            }

            foundNotificacion.Tipo = notificacion.Tipo;
            foundNotificacion.Mensaje = notificacion.Mensaje;
            foundNotificacion.Fecha = notificacion.Fecha;
            foundNotificacion.Leida = notificacion.Leida;
            foundNotificacion.IdUsuario = notificacion.IdUsuario;

            await _db.SaveChangesAsync();

            return foundNotificacion;
        }
        public async Task<IEnumerable<Notificacion>> GetNotificacionesUsuarioAsync(int idUsuario)
        {
            return await _db.Notificaciones
                .AsNoTracking()
                .Where(n => n.IdUsuario == idUsuario)
                .OrderByDescending(n => n.Fecha)
                .ToListAsync();
        }
        public async Task<int> ContarNoLeidasAsync(int idUsuario)
        {
            return await _db.Notificaciones
                .CountAsync(n => n.IdUsuario == idUsuario && !n.Leida);
        }

        public async Task MarcarComoLeidasAsync(int idUsuario)
        {
            var notificaciones = await _db.Notificaciones
                .Where(n => n.IdUsuario == idUsuario && !n.Leida)
                .ToListAsync();

            foreach (var notificacion in notificaciones)
            {
                notificacion.Leida = true;
            }

            await _db.SaveChangesAsync();
        }

        public async Task MarcarComoLeidaAsync(int idNotificacion)
        {
            var notificacion = await _db.Notificaciones
                .FirstOrDefaultAsync(x => x.IdNotificacion == idNotificacion);

            if (notificacion == null)
                return;

            notificacion.Leida = true;

            await _db.SaveChangesAsync();
        }
    }
}
