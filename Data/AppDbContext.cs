using Microsoft.EntityFrameworkCore;
using Mottu.PatioAPI.Models;

namespace Mottu.PatioAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Moto> Motos => Set<Moto>();
        public DbSet<Pessoa> Pessoas => Set<Pessoa>();
        public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração para Moto
            modelBuilder.Entity<Moto>(entity =>
            {
                entity.ToTable("MOTO");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Placa).HasColumnName("PLACA").HasMaxLength(10).IsRequired();
                entity.Property(e => e.Modelo).HasColumnName("MODELO").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Status).HasColumnName("STATUS").HasMaxLength(20).HasDefaultValue("Disponível");
            });

            // Configuração para Pessoa
            modelBuilder.Entity<Pessoa>(entity =>
            {
                entity.ToTable("PESSOA");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Nome).HasColumnName("NOME").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Cargo).HasColumnName("CARGO").HasMaxLength(50).IsRequired();
            });

            // Configuração para Movimentacao
            modelBuilder.Entity<Movimentacao>(entity =>
            {
                entity.ToTable("MOVIMENTACAO");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.MotoId).HasColumnName("MOTO_ID");
                entity.Property(e => e.PessoaId).HasColumnName("PESSOA_ID");
                entity.Property(e => e.Destino).HasColumnName("DESTINO").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Entrada).HasColumnName("ENTRADA");
                entity.Property(e => e.Saida).HasColumnName("SAIDA");

                // Relacionamentos
                entity.HasOne(e => e.Moto)
                    .WithMany()
                    .HasForeignKey(e => e.MotoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Pessoa)
                    .WithMany()
                    .HasForeignKey(e => e.PessoaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}