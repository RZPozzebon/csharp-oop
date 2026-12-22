using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetShopRods.Domain.Entities;

namespace PetShopRods.Data.Mapping;

/// <summary>
/// Como a entidade Produto vira tabela. Aqui ficam os detalhes de banco
/// para que a entidade (no Domain) continue limpa.
/// É descoberta automaticamente pelo ApplyConfigurationsFromAssembly do AppDataContext.
/// </summary>
public class ProdutoMapping : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Valor)
            .HasPrecision(10, 2);
    }
}
