using PetShopRods.Domain.Entities;

namespace PetShopRods.Domain.Interfaces;

/// <summary>
/// Contrato de acesso a dados de Produto.
/// O Domain só DECLARA o que precisa; quem implementa é o projeto Data (usando EF Core).
/// </summary>
public interface IProdutoRepository
{
    Task<IReadOnlyList<Produto>> ListarAsync();
    Task<Produto?> ObterPorIdAsync(int id);

    /// <summary>Existe outro produto com este nome? (ignorarId evita comparar o produto com ele mesmo na edição)</summary>
    Task<bool> ExisteComNomeAsync(string nome, int? ignorarId = null);

    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task RemoverAsync(Produto produto);
}
