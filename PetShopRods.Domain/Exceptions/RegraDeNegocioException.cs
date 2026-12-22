namespace PetShopRods.Domain.Exceptions;

/// <summary>
/// Lançada pelos serviços quando uma regra de negócio é violada
/// (ex.: nome duplicado, valor inválido). A mensagem é segura para mostrar ao usuário.
/// </summary>
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem) { }
}
