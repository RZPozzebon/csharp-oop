using Microsoft.EntityFrameworkCore;
using PetShopRods.Data.Context;
using PetShopRods.Domain.Entities;
using PetShopRods.Domain.Interfaces;

namespace PetShopRods.Data.Repositories;

/// <summary>
/// Implementação de IProdutoRepository com EF Core.
/// Só acessa dados: nenhuma regra de negócio aqui.
/// </summary>
public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDataContext _context;

    public ProdutoRepository(AppDataContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Produto>> ListarAsync()
    {
        // AsNoTracking: é só leitura, então o EF não precisa monitorar as entidades (mais rápido).
        return await _context.Produto
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }

    public Task<Produto?> ObterPorIdAsync(int id)
    {
        // Com tracking: o serviço pode alterar a entidade e o EF percebe a mudança.
        return _context.Produto.FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<bool> ExisteComNomeAsync(string nome, int? ignorarId = null)
    {
        var nomeMinusculo = nome.ToLower();

        return _context.Produto.AnyAsync(p =>
            p.Nome.ToLower() == nomeMinusculo &&
            (ignorarId == null || p.Id != ignorarId));
    }

    public async Task AdicionarAsync(Produto produto)
    {
        _context.Produto.Add(produto);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Produto produto)
    {
        _context.Produto.Update(produto);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Produto produto)
    {
        _context.Produto.Remove(produto);
        await _context.SaveChangesAsync();
    }
}
