using GestioneDipendenti.Models;
namespace GestioneDipendenti.Repositories
{
    public interface InterfacciaImpiegatoRepository
    {
        Task<IEnumerable<Impiegato>> GetAllAsync();
        Task<Impiegato?> GetByIdAsync(int id);
        Task AddImpiegatoAsync(Impiegato impiegato);
        Task UpdateImpiegatoAsync(Impiegato impiegato);
        Task DeleteImpiegatoAsync(int id);
    }
}
