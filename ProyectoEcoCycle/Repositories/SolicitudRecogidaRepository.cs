using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class SolicitudRecogidaRepository : IDisposable, ISolicitudRecogidaRepository
    {
        private readonly EcocycleDBContext _db;

        public SolicitudRecogidaRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();
        }

        public async Task<SolicitudRecogida> AddSolicitudRecogidaAsync(SolicitudRecogida solicitud)
        {
            var addedEntity = await _db.SolicitudesRecogida.AddAsync(solicitud);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteSolicitudRecogidaAsync(int solicitudId)
        {
            var foundSolicitud = await _db.SolicitudesRecogida.FirstOrDefaultAsync(s => s.IdSolicitud.Equals(solicitudId));

            if (foundSolicitud is null)
            {
                return;
            }
            _db.SolicitudesRecogida.Remove(foundSolicitud);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<SolicitudRecogida>> GetAllSolicitudRecogidaAsync()
        {
            return await _db.SolicitudesRecogida.ToListAsync();
        }

        public async Task<SolicitudRecogida> GetSolicitudRecogidaByIdAsync(int solicitudId)
        {
            return await _db.SolicitudesRecogida.FirstOrDefaultAsync(s => s.IdSolicitud.Equals(solicitudId));
        }

        public async Task<SolicitudRecogida> UpdateSolicitudRecogidaAsync(SolicitudRecogida solicitud)
        {
            var foundSolicitud = await _db.SolicitudesRecogida.FirstOrDefaultAsync(s => s.IdSolicitud.Equals(solicitud.IdSolicitud));

            if (foundSolicitud is null)
            {
                return solicitud;
            }

            foundSolicitud.IdUsuario = solicitud.IdUsuario;
            foundSolicitud.Direccion = solicitud.Direccion;
            foundSolicitud.TipoMaterial = solicitud.TipoMaterial;
            foundSolicitud.FechaHoraSolicitada = solicitud.FechaHoraSolicitada;
            foundSolicitud.Observaciones = solicitud.Observaciones;
            foundSolicitud.Estado = solicitud.Estado;
            foundSolicitud.FechaHoraAgendada = solicitud.FechaHoraAgendada;
            foundSolicitud.FechaCompletada = solicitud.FechaCompletada;
            foundSolicitud.IdRecolectorAsignado = solicitud.IdRecolectorAsignado;
            foundSolicitud.ComentarioRecolector = solicitud.ComentarioRecolector;

            await _db.SaveChangesAsync();
            return foundSolicitud;
        }
    }
}
