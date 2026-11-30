using GerenciadorTarefas.Api.DTOs;
using GerenciadorTarefas.Api.Services.Exceptions;

namespace GerenciadorTarefas.Tests.Exceptions;

public class DomainExceptionsTests
{
    [Fact]
    public void ValidacaoException_DeveArmazenarMensagemEDetalhes()
    {
        var detalhes = new List<string> { "Erro 1", "Erro 2" };
        var ex = new ValidacaoException("Falha de validação", detalhes);

        Assert.Equal("Falha de validação", ex.Message);
        Assert.Equal(detalhes, ex.Detalhes);
    }

    [Fact]
    public void ValidacaoException_SemDetalhes_DeveManterDetalhesNulo()
    {
        var ex = new ValidacaoException("Erro único");

        Assert.Equal("Erro único", ex.Message);
        Assert.Null(ex.Detalhes);
    }

    [Fact]
    public void NaoEncontradoException_DeveArmazenarMensagem()
    {
        var ex = new NaoEncontradoException("Recurso não encontrado");

        Assert.Equal("Recurso não encontrado", ex.Message);
    }

    [Fact]
    public void ConflitoException_DeveArmazenarMensagem()
    {
        var ex = new ConflitoException("Conflito de regra de negócio");

        Assert.Equal("Conflito de regra de negócio", ex.Message);
    }

    [Fact]
    public void ErrorResponseDto_DeveArmazenarPropriedades()
    {
        var dto = new ErrorResponseDto
        {
            StatusCode = 400,
            Erro = "Dados inválidos",
            Mensagem = "Campo obrigatório",
            Detalhes = ["Detalhe 1"]
        };

        Assert.Equal(400, dto.StatusCode);
        Assert.Equal("Dados inválidos", dto.Erro);
        Assert.Equal("Campo obrigatório", dto.Mensagem);
        Assert.Single(dto.Detalhes!);
    }
}
