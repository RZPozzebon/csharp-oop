using Microsoft.EntityFrameworkCore;
using PetShopRods.Domain.Entities;

namespace PetShopRods.Data.Context;

public class AppDataContext : DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Carrega as classes *Mapping (ex.: ProdutoMapping) deste projeto
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDataContext).Assembly);

        modelBuilder.Entity<Servico>().Property(s => s.Valor).HasPrecision(10, 2);
        modelBuilder.Entity<Funcionario>().Property(f => f.Salario).HasPrecision(10, 2);
        modelBuilder.Entity<Pessoa>().HasIndex(p => p.Cpf).IsUnique();
    }
    public DbSet<Pessoa> Pessoa { get; set; }
    public DbSet<Cliente> Cliente { get; set; }
    public DbSet<Funcionario> Funcionario { get; set; }
    public DbSet<FormaPagamento> FormaPagamento { get; set; }
    public DbSet<Pet> Pet { get; set; }
    public DbSet<Produto> Produto { get; set; }
    public DbSet<Servico> Servico { get; set; }
}
