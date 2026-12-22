using PetShopRods.Domain.Entities;

namespace PetShopRods.Domain.Interfaces;

/// <summary>
/// Casos de uso de Produto. É isto que o Controller conhece (nunca o repositório nem o DbContext).
/// </summary>
public interface IProdutoService
{
    Task<IReadOnlyList<Produto>> ListarAsync();
    Task<Produto?> ObterPorIdAsync(int id);
    Task<Produto> CriarAsync(Produto produto);
    Task<Produto> AtualizarAsync(Produto produto);
    Task ExcluirAsync(int id);
}
