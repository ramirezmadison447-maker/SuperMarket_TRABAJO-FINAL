using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperMarket.Models;

namespace SuperMarket.Data
{
    public class SuperMarketContext : DbContext
    {
        public DbSet<Categoria> Categorias => Set<Categoria>();

        public DbSet<Articulo> Articulos => Set<Articulo>();

        public DbSet<Usuarios> Usuario => Set<Usuarios>();

        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();
        public SuperMarketContext (DbContextOptions<SuperMarketContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Articulo>()
                .Property(i => i.FechaIngreso)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Venta>()
                .Property(f => f.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Usuarios>()
                .HasIndex(p => p.NombreUsuario)
                .IsUnique();

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(a => a.Articulo)
                .WithMany()
                .HasForeignKey(a => a.ArticuloId)
                .OnDelete(DeleteBehavior.Restrict);
        }
       

    }
}
