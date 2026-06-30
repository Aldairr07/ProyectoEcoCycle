using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class UsuarioRepository : IDisposable, IUsuarioRepository
    {
        private readonly EcocycleDBContext _db;

        public UsuarioRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();

        }

        public async Task<Usuario> AddUsuarioAsync(Usuario usuario)
        {
            var addedEntity = await _db.Usuarios.AddAsync(usuario);

            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteUsuarioAsync(int usuarioId)
        {
            var foundUsuario = await _db.Usuarios.FirstOrDefaultAsync(e => e.IdUsuario.Equals(usuarioId));

            if (foundUsuario is null)
            {
                return;
            }
            _db.Usuarios.Remove(foundUsuario);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
          _db.Dispose();
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuarioAsync()
        {
            return await _db.Usuarios.ToListAsync();
        }

        public async Task<Usuario> GetUsuarioByIdAsync(int usuarioId)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(em => em.IdUsuario.Equals(usuarioId));
        }

        public async Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
        {
            var foundUsuarioRecompensa = await _db.Usuarios.FirstOrDefaultAsync(e => e.IdUsuario.Equals(usuario.IdUsuario));
            await _db.SaveChangesAsync();
            return null;
        }
    }
}
