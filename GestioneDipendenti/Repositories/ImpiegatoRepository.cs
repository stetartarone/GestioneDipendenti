using GestioneDipendenti.Data;
using GestioneDipendenti.Models;
using Microsoft.EntityFrameworkCore;

namespace GestioneDipendenti.Repositories
{
    public class ImpiegatoRepository : InterfacciaImpiegatoRepository
    {
        private readonly AppDbContext _dbContext;
        public ImpiegatoRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddImpiegatoAsync(Impiegato impiegato)
        {
           await _dbContext.Impiegati.AddAsync(impiegato);
           await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteImpiegatoAsync(int id)
        {
            var impiegato = await _dbContext.Impiegati.FindAsync(id);
            if(impiegato == null)
            {
               throw new KeyNotFoundException($"Impiegato non trovato con {id}");
            }
            _dbContext.Impiegati.Remove(impiegato!);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<IEnumerable<Impiegato>> GetAllAsync()
        {
            return await _dbContext.Impiegati.ToListAsync();
        }

        public async Task<Impiegato?> GetByIdAsync(int id)
        {
            return await _dbContext.Impiegati.FindAsync(id);
        }
        public async Task UpdateImpiegatoAsync(Impiegato impiegato)
        {
            _dbContext.Impiegati.Update(impiegato);
            await _dbContext.SaveChangesAsync();
        }
    }
}
