using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class UsuarioRecompensaRepository : IDisposable, IUsuarioRecompensaRepository
    {
        private readonly EcocycleDBContext _db;

        public UsuarioRecompensaRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public async Task<UsuarioRecompensa> AddUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa)
        {
            var addedEntity = await _db.UsuariosRecompensas.AddAsync(usuarioRecompensa);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteUsuarioRecompensaAsync(int usuarioId, int recompensaId)
        {
            var foundUsuarioRecompensa = await _db.UsuariosRecompensas
                .FirstOrDefaultAsync(e => e.IdUsuario == usuarioId && e.IdRecompensa == recompensaId);

            if (foundUsuarioRecompensa is null)
            {
                return;
            }

            _db.UsuariosRecompensas.Remove(foundUsuarioRecompensa);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<UsuarioRecompensa>> GetAllUsuarioRecompensaAsync()
        {
            return await _db.UsuariosRecompensas
                .AsNoTracking()
                .OrderByDescending(ur => ur.FechaCanje)
                .ToListAsync();
        }

        public async Task<IEnumerable<UsuarioRecompensa>> GetUsuarioRecompensasByUsuarioAsync(int usuarioId)
        {
            return await _db.UsuariosRecompensas
                .AsNoTracking()
                .Where(ur => ur.IdUsuario == usuarioId)
                .OrderByDescending(ur => ur.FechaCanje)
                .ToListAsync();
        }

        public async Task<UsuarioRecompensa?> GetUsuarioRecompensaAsync(int usuarioId, int recompensaId)
        {
            return await _db.UsuariosRecompensas
                .AsNoTracking()
                .FirstOrDefaultAsync(ur => ur.IdUsuario == usuarioId && ur.IdRecompensa == recompensaId);
        }

        public async Task<bool> ExisteCanjeAsync(int usuarioId, int recompensaId)
        {
            return await _db.UsuariosRecompensas
                .AnyAsync(ur => ur.IdUsuario == usuarioId && ur.IdRecompensa == recompensaId);
        }
    }
}
