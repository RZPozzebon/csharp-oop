namespace PetShopRods.Domain.Entities;

/// <summary>
/// Produto vendido no pet shop.
/// A entidade guarda só os dados. Regras de negócio ficam no ProdutoService
/// e detalhes de banco (tamanho da coluna, precisão) ficam no ProdutoMapping (projeto Data).
/// </summary>
public class Produto : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}
