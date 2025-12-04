using Microsoft.EntityFrameworkCore;
using GestioneDipendenti.Models;

namespace GestioneDipendenti.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Impiegato> Impiegati { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
