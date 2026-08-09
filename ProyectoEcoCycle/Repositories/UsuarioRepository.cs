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
            return await _db.Usuarios.AsNoTracking().ToListAsync();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(int usuarioId)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(em => em.IdUsuario.Equals(usuarioId));
        }

        public async Task<Usuario?> GetUsuarioByCorreoAsync(string correo)
        {
            var correoNormalizado = correo.Trim().ToLower();

            return await _db.Usuarios
                .FirstOrDefaultAsync(u => u.Correo.ToLower() == correoNormalizado);
        }

        public async Task<bool> CorreoExisteAsync(string correo)
        {
            var correoNormalizado = correo.Trim().ToLower();

            return await _db.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == correoNormalizado);
        }

        public async Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
        {
            var foundUsuario = await _db.Usuarios.FirstOrDefaultAsync(e => e.IdUsuario.Equals(usuario.IdUsuario));

            if (foundUsuario is null)
            {
                return usuario;
            }

            foundUsuario.Nombre = usuario.Nombre;
            foundUsuario.Correo = usuario.Correo;
            foundUsuario.Contrasena = usuario.Contrasena;
            foundUsuario.Puntos = usuario.Puntos;
            foundUsuario.Rol = usuario.Rol;
            foundUsuario.FotoPerfil = usuario.FotoPerfil;
            foundUsuario.FechaRegistro = usuario.FechaRegistro;
            foundUsuario.NotificarAprobadas = usuario.NotificarAprobadas;
            foundUsuario.NotificarRechazadas = usuario.NotificarRechazadas;
            foundUsuario.NotificarRecompensas = usuario.NotificarRecompensas;
            foundUsuario.NotificarSistema = usuario.NotificarSistema;
            foundUsuario.IdPuntoFavorito = usuario.IdPuntoFavorito;

            await _db.SaveChangesAsync();
            return foundUsuario;
        }

        public async Task CambiarPasswordAsync(int idUsuario, string passwordHash)
        {
            var usuario = await _db.Usuarios
                   .FirstOrDefaultAsync(x => x.IdUsuario == idUsuario);

            if (usuario == null)
                return;

            usuario.Contrasena = passwordHash;

            await _db.SaveChangesAsync();
        }
    }
}
