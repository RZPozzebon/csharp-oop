using System;
using System.ComponentModel.DataAnnotations;

namespace PetShopRods.Domain.Entities;

public class Servico : EntidadeBase
{
    public string Nome { get; set; } = String.Empty;
    public decimal Valor { get; set; }
    [DataType(DataType.Time)]
    public TimeSpan? TempoServico { get; set; }
    // public int IdFormaPagamento { get; set; }
    // public FormaPagamento FormaPagamento { get; set; } = null!;
}
