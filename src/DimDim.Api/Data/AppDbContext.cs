using DimDim.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Contratacao> Contratacoes => Set<Contratacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Nome)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(c => c.Cpf)
                .HasMaxLength(14)
                .IsRequired();

            entity.HasIndex(c => c.Cpf)
                .IsUnique();

            entity.Property(c => c.Email)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(c => c.Telefone)
                .HasMaxLength(20);

            entity.Property(c => c.CriadoEm)
                .HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produtos");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nome)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(p => p.Tipo)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(p => p.TaxaJuros)
                .HasColumnType("decimal(10,2)");

            entity.Property(p => p.Ativo)
                .HasDefaultValue(true);

            entity.Property(p => p.CriadoEm)
                .HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<Contratacao>(entity =>
        {
            entity.ToTable("Contratacoes");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Valor)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(c => c.Status)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(c => c.DataContratacao)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(c => c.Cliente)
                .WithMany(c => c.Contratacoes)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Produto)
                .WithMany(p => p.Contratacoes)
                .HasForeignKey(c => c.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
