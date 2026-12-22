using System.Globalization;

namespace PetShopRods.ViewModels;

/// <summary>
/// Modelo de LEITURA: usado para exibir produtos (lista, detalhes, confirmação de exclusão).
/// Já traz os textos formatados para a tela.
/// </summary>
public class ProdutoViewModel
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }

    public string ValorFormatado => Valor.ToString("C", PtBr);
    public string Situacao => Ativo ? "Ativo" : "Inativo";
    public string CriadoEmFormatado => CriadoEm.ToLocalTime().ToString("dd/MM/yyyy HH:mm", PtBr);
    public string AtualizadoEmFormatado => AtualizadoEm?.ToLocalTime().ToString("dd/MM/yyyy HH:mm", PtBr) ?? "-";
}
