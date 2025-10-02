using Microsoft.EntityFrameworkCore;
using Mottu.PatioAPI.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Moto> Motos { get; set; }
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Movimentacao> Movimentacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Força nomes das tabelas em Oracle
        modelBuilder.Entity<Moto>().ToTable("MOTO");
        modelBuilder.Entity<Pessoa>().ToTable("PESSOA");
        modelBuilder.Entity<Movimentacao>().ToTable("MOVIMENTACAO");
    }
}
