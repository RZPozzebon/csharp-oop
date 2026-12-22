using PetShopRods.Domain.Entities;
using PetShopRods.ViewModels;

namespace PetShopRods.Mappers;

/// <summary>
/// Converte entre a entidade (Domain) e os ViewModels (Web). Feito à mão de propósito:
/// é simples de ler e de depurar. Bibliotecas como AutoMapper só valem a pena em projetos grandes.
/// </summary>
public static class ProdutoMapper
{
    public static ProdutoViewModel ToViewModel(this Produto produto) => new()
    {
        Id = produto.Id,
        Nome = produto.Nome,
        Valor = produto.Valor,
        Ativo = produto.Ativo,
        CriadoEm = produto.CriadoEm,
        AtualizadoEm = produto.AtualizadoEm
    };

    public static ProdutoFormViewModel ToFormViewModel(this Produto produto) => new()
    {
        Id = produto.Id,
        Nome = produto.Nome,
        Valor = produto.Valor,
        Ativo = produto.Ativo
    };

    public static Produto ToEntity(this ProdutoFormViewModel form) => new()
    {
        Id = form.Id,
        Nome = form.Nome,
        Valor = form.Valor ?? 0,
        Ativo = form.Ativo
    };
}
