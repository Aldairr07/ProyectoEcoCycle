using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Repositories
{
    public class EmpresaRecolectoraRepository : IDisposable, IEmpresaRecolectoraRepository
    {
        private readonly EcocycleDBContext _db;
        public EmpresaRecolectoraRepository(IDbContextFactory<EcocycleDBContext> factory)
        {
            this._db = factory.CreateDbContext();
        }

        public async Task<EmpresaRecolectora> AddEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora)
        {
            var addedEntity = await _db.EmpresasRecolectoras.AddAsync(empresaRecolectora);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task DeleteEmpresaRecolectoraAsync(int empresaRecolectoraId)
        {
           var foundEmpresa = await _db.EmpresasRecolectoras.FirstOrDefaultAsync(e => e.IdEmpresa.Equals(empresaRecolectoraId));

            if (foundEmpresa is null)
            {
                return;
            }
            _db.EmpresasRecolectoras.Remove(foundEmpresa);
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

    
        public async Task<IEnumerable<EmpresaRecolectora>> GetAllEmpresaRecolectoraAsync()
        {
           return await _db.EmpresasRecolectoras.ToListAsync();
        }


        public async Task<EmpresaRecolectora> GetEmpresaRecolectoraByIdAsync(int empresaRecolectoraId)
        {
            return await _db.EmpresasRecolectoras.FirstOrDefaultAsync(em => em.IdEmpresa.Equals(empresaRecolectoraId));
        }


        public async Task<EmpresaRecolectora> UpdateEmpresaRecolectoraAsync(EmpresaRecolectora empresaRecolectora)
        {
           var foundEmpresa = await _db.EmpresasRecolectoras.FirstOrDefaultAsync(e => e.IdEmpresa.Equals(empresaRecolectora.IdEmpresa));

            await _db.SaveChangesAsync();
            return null;
        }

           
        }
    }

