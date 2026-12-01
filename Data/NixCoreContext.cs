using Microsoft.EntityFrameworkCore;
using NixCore.Models;

namespace NixCore.Data
{
    public class NixCoreContext : DbContext
    {
        public NixCoreContext(
            DbContextOptions<NixCoreContext> options
        ) : base(options)
        {
        }

        public DbSet<Lancamento> Lancamentos { get; set; }
            = null!;

        public DbSet<Categoria> Categorias { get; set; }
            = null!;

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Impede excluir categorias vinculadas
            // a lançamentos financeiros.
            modelBuilder.Entity<Lancamento>()
                .HasOne(l => l.Categoria)
                .WithMany(c => c.Lancamentos)
                .HasForeignKey(l => l.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
