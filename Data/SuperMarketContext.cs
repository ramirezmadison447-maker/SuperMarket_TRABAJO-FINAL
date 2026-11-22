using Microsoft.EntityFrameworkCore;
using SuperMarket.Models;

namespace SuperMarket.Data
{
    public class SuperMarketContext : DbContext
    {
        public DbSet<Categoria> Categorias => Set<Categoria>();

        public SuperMarketContext (DbContextOptions<SuperMarketContext> options) : base(options) { }
       

    }
}
