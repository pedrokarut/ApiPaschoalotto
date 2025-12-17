using APIPaschoalotto.Models;
using Microsoft.EntityFrameworkCore;

namespace APIPaschoalotto.Data
{
    public class AppDbContext : DbContext
    {
        DbSet<Produto> Produtos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Banco.sqlite");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
