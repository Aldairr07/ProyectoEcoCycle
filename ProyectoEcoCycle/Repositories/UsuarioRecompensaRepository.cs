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
            this._db = factory.CreateDbContext();

        }

        public async Task<UsuarioRecompensa> AddUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa)
        {
            var addedEntity = await _db.UsuariosRecompensas.AddAsync(usuarioRecompensa);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteUsuarioRecompensaAsync(int usuarioRecompensaId)
        {
            var foundUsuarioRecompensa = await _db.UsuariosRecompensas.FirstOrDefaultAsync(e => e.IdRecompensa.Equals(usuarioRecompensaId));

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
            return await _db.UsuariosRecompensas.ToListAsync();
        }

        public async Task<UsuarioRecompensa> GetUsuarioRecompensaByIdAsync(int usuarioRecompensaId)
        {
            return await _db.UsuariosRecompensas.FirstOrDefaultAsync(em => em.IdRecompensa.Equals(usuarioRecompensaId));
        }

        public async Task<UsuarioRecompensa> UpdateUsuarioRecompensaAsync(UsuarioRecompensa usuarioRecompensa)
        {
            var foundUsuarioRecompensa = await _db.UsuariosRecompensas.FirstOrDefaultAsync(e => e.IdRecompensa.Equals(usuarioRecompensa.IdRecompensa));
            await _db.SaveChangesAsync();
            return null;
        }
    }
}
