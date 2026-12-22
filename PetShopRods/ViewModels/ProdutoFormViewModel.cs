using System.ComponentModel.DataAnnotations;

namespace PetShopRods.ViewModels;

/// <summary>
/// Modelo de ESCRITA: só tem os campos que o usuário pode preencher.
/// Campos de controle (CriadoEm, AtualizadoEm) não existem aqui, então ninguém consegue
/// enviá-los pelo formulário. As validações abaixo dão resposta rápida na tela;
/// a validação que vale de verdade (inclusive nome duplicado) está no ProdutoService.
/// </summary>
public class ProdutoFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // decimal? para o [Required] poder mostrar a nossa mensagem quando o campo vier vazio.
    [Display(Name = "Valor (R$)")]
    [Required(ErrorMessage = "Informe o valor.")]
    [Range(0.01, 99999999.99, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal? Valor { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;
}
