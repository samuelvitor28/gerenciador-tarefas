namespace GerenciadorTarefas.Api.Services.Exceptions;

public class ValidacaoException : Exception
{
    public List<string>? Detalhes { get; }

    public ValidacaoException(string mensagem, List<string>? detalhes = null)
        : base(mensagem)
    {
        Detalhes = detalhes;
    }
}
