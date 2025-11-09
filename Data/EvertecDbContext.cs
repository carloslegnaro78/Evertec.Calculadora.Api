
using Microsoft.EntityFrameworkCore;
using Evertec.Calculadora.Api.Models;

namespace Evertec.Calculadora.Api.Data;

public class EvertecDbContext : DbContext
{
    public EvertecDbContext(DbContextOptions<EvertecDbContext> options) : base(options) {}

    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cotacao>(e =>
        {
            e.ToTable("Cotacao");
            e.HasKey(x => x.Id);
            e.Property(x => x.Data).IsRequired();
            e.Property(x => x.Indexador).IsRequired().HasMaxLength(30);
            e.Property(x => x.Valor).HasColumnType("decimal(10,2)");
            e.HasIndex(x => new { x.Data, x.Indexador });
        });
    }
}
