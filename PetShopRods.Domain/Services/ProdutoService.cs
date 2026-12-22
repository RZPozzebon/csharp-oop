using PetShopRods.Domain.Entities;
using PetShopRods.Domain.Exceptions;
using PetShopRods.Domain.Interfaces;

namespace PetShopRods.Domain.Services;

/// <summary>
/// Regras de negócio de Produto. Não sabe nada de HTTP, telas nem EF Core.
/// </summary>
public class ProdutoService : IProdutoService
{
    private const int NomeTamanhoMinimo = 3;
    private const int NomeTamanhoMaximo = 30;
    private const decimal ValorMaximo = 99_999_999.99m; // limite da coluna numeric(10,2)

    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Produto>> ListarAsync() => _repository.ListarAsync();

    public Task<Produto?> ObterPorIdAsync(int id) => _repository.ObterPorIdAsync(id);

    public async Task<Produto> CriarAsync(Produto produto)
    {
        produto.Nome = produto.Nome.Trim();
        await ValidarAsync(produto);

        await _repository.AdicionarAsync(produto);
        return produto;
    }

    public async Task<Produto> AtualizarAsync(Produto dados)
    {
        var produto = await _repository.ObterPorIdAsync(dados.Id)
            ?? throw new RegraDeNegocioException("Produto não encontrado.");

        dados.Nome = dados.Nome.Trim();
        await ValidarAsync(dados);

        // Copia só o que o usuário pode alterar. Id e CriadoEm permanecem como estão.
        produto.Nome = dados.Nome;
        produto.Valor = dados.Valor;
        produto.Ativo = dados.Ativo;
        produto.AtualizadoEm = DateTime.UtcNow;

        await _repository.AtualizarAsync(produto);
        return produto;
    }

    public async Task ExcluirAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id);
        if (produto is null)
            return; // já não existe: o resultado esperado (produto removido) já foi alcançado

        await _repository.RemoverAsync(produto);
    }

    private async Task ValidarAsync(Produto produto)
    {
        if (string.IsNullOrWhiteSpace(produto.Nome))
            throw new RegraDeNegocioException("O nome é obrigatório.");

        if (produto.Nome.Length < NomeTamanhoMinimo || produto.Nome.Length > NomeTamanhoMaximo)
            throw new RegraDeNegocioException($"O nome deve ter entre {NomeTamanhoMinimo} e {NomeTamanhoMaximo} caracteres.");

        if (produto.Valor <= 0)
            throw new RegraDeNegocioException("O valor deve ser maior que zero.");

        if (produto.Valor > ValorMaximo)
            throw new RegraDeNegocioException("O valor informado é maior que o máximo permitido.");

        // Na criação o Id é 0, então não há nada a ignorar na comparação.
        int? ignorarId = produto.Id == 0 ? null : produto.Id;
        if (await _repository.ExisteComNomeAsync(produto.Nome, ignorarId))
            throw new RegraDeNegocioException("Já existe um produto com este nome.");
    }
}
