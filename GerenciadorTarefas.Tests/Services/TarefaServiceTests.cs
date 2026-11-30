using GerenciadorTarefas.Api.DTOs.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services;
using GerenciadorTarefas.Api.Services.Exceptions;
using Moq;

namespace GerenciadorTarefas.Tests.Services;

public class TarefaServiceTests
{
    private readonly Mock<ITarefaRepository> _tarefaRepoMock;
    private readonly Mock<IUsuarioRepository> _usuarioRepoMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly TarefaService _service;

    public TarefaServiceTests()
    {
        _tarefaRepoMock = new Mock<ITarefaRepository>();
        _usuarioRepoMock = new Mock<IUsuarioRepository>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _service = new TarefaService(
            _tarefaRepoMock.Object,
            _usuarioRepoMock.Object,
            _categoriaRepoMock.Object);
    }

    private static Tarefa CriarTarefaModelo(
        int id = 1,
        StatusTarefa status = StatusTarefa.Pendente,
        PrioridadeTarefa prioridade = PrioridadeTarefa.Media,
        DateTime? dataVencimento = null,
        DateTime? dataCriacao = null)
    {
        return new Tarefa
        {
            Id = id,
            Titulo = "Estudar xUnit",
            Descricao = "Escrever testes unitários completos",
            DataCriacao = dataCriacao ?? DateTime.Today.AddDays(-2),
            DataVencimento = dataVencimento ?? DateTime.Today.AddDays(3),
            Status = status,
            Prioridade = prioridade,
            UsuarioId = 1,
            Usuario = new Usuario { Id = 1, Nome = "Ana" },
            CategoriaId = 1,
            Categoria = new Categoria { Id = 1, Nome = "Estudos" }
        };
    }

    [Fact]
    public async Task ListarTodasAsync_DeveRetornarTarefasMapeadas()
    {
        _tarefaRepoMock.Setup(r => r.ObterTodasAsync()).ReturnsAsync([CriarTarefaModelo()]);

        var resultado = (await _service.ListarTodasAsync()).ToList();

        Assert.Single(resultado);
        Assert.Equal("Estudar xUnit", resultado[0].Titulo);
        Assert.Equal("Ana", resultado[0].NomeUsuario);
        Assert.Equal("Estudos", resultado[0].NomeCategoria);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdInvalido_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.ObterPorIdAsync(0));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoNaoEncontrada_DeveLancarNaoEncontradoException()
    {
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(5)).ReturnsAsync((Tarefa?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ObterPorIdAsync(5));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoEncontrada_DeveRetornarDto()
    {
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(CriarTarefaModelo());

        var resultado = await _service.ObterPorIdAsync(1);

        Assert.Equal(1, resultado.Id);
        Assert.False(resultado.EstaAtrasada);
    }

    [Fact]
    public async Task CriarAsync_ComDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(null!));
    }

    [Fact]
    public async Task CriarAsync_ComDadosComunsInvalidos_DeveAcumularErrosDeValidacao()
    {
        var dto = new CriarTarefaDto
        {
            Titulo = "ab",
            Descricao = "cur",
            Prioridade = (PrioridadeTarefa)99,
            UsuarioId = 0,
            CategoriaId = -1,
            DataVencimento = DateTime.Today.AddDays(1)
        };

        var ex = await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dto));
        Assert.NotNull(ex.Detalhes);
        Assert.Equal(5, ex.Detalhes.Count);
    }

    [Fact]
    public async Task CriarAsync_ComTituloOuDescricaoVaziosOuDataInvalida_DeveLancarValidacaoException()
    {
        var dtoCamposVazios = new CriarTarefaDto
        {
            Titulo = "",
            Descricao = "",
            Prioridade = PrioridadeTarefa.Baixa,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = DateTime.Today
        };
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dtoCamposVazios));

        var dtoDataDefault = new CriarTarefaDto
        {
            Titulo = "Tarefa válida",
            Descricao = "Descrição válida",
            Prioridade = PrioridadeTarefa.Baixa,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = default
        };
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dtoDataDefault));

        var dtoDataPassada = new CriarTarefaDto
        {
            Titulo = "Tarefa válida",
            Descricao = "Descrição válida",
            Prioridade = PrioridadeTarefa.Baixa,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = DateTime.Today.AddDays(-1)
        };
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dtoDataPassada));
    }

    [Fact]
    public async Task CriarAsync_QuandoUsuarioOuCategoriaNaoExiste_DeveLancarNaoEncontradoException()
    {
        var dto = new CriarTarefaDto
        {
            Titulo = "Tarefa válida",
            Descricao = "Descrição válida",
            Prioridade = PrioridadeTarefa.Alta,
            UsuarioId = 1,
            CategoriaId = 2,
            DataVencimento = DateTime.Today.AddDays(1)
        };

        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Usuario?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.CriarAsync(dto));

        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(new Usuario { Id = 1, Nome = "Ana" });
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync((Categoria?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.CriarAsync(dto));
    }

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveCriarComStatusPendente()
    {
        var dto = new CriarTarefaDto
        {
            Titulo = "  Implementar testes  ",
            Descricao = "  Cobrir todos os serviços  ",
            Prioridade = PrioridadeTarefa.Urgente,
            UsuarioId = 1,
            CategoriaId = 2,
            DataVencimento = DateTime.Today.AddDays(2)
        };

        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(new Usuario { Id = 1, Nome = "Ana" });
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync(new Categoria { Id = 2, Nome = "Dev" });
        _tarefaRepoMock.Setup(r => r.AdicionarAsync(It.IsAny<Tarefa>()))
            .ReturnsAsync((Tarefa t) =>
            {
                t.Id = 42;
                return t;
            });

        var resultado = await _service.CriarAsync(dto);

        Assert.Equal(42, resultado.Id);
        Assert.Equal(StatusTarefa.Pendente, resultado.Status);
        Assert.Equal("Implementar testes", resultado.Titulo);
        Assert.Equal("Ana", resultado.NomeUsuario);
        Assert.Equal("Dev", resultado.NomeCategoria);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInvalidoOuDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(0, new AtualizarTarefaDto()));
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(1, null!));
    }

    [Fact]
    public async Task AtualizarAsync_QuandoTarefaNaoExiste_DeveLancarNaoEncontradoException()
    {
        var dto = new AtualizarTarefaDto
        {
            Titulo = "Novo título",
            Descricao = "Nova descrição",
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = DateTime.Today.AddDays(1)
        };
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Tarefa?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Theory]
    [InlineData(StatusTarefa.Concluida)]
    [InlineData(StatusTarefa.Cancelada)]
    public async Task AtualizarAsync_QuandoTarefaFinalizada_DeveLancarConflitoException(StatusTarefa status)
    {
        var dto = new AtualizarTarefaDto
        {
            Titulo = "Novo título",
            Descricao = "Nova descrição",
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = DateTime.Today.AddDays(1)
        };
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(CriarTarefaModelo(status: status));

        await Assert.ThrowsAsync<ConflitoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComDataVencimentoInvalida_DeveLancarValidacaoException()
    {
        var tarefa = CriarTarefaModelo(dataCriacao: new DateTime(2026, 5, 10));
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefa);

        var dtoDefault = new AtualizarTarefaDto
        {
            Titulo = "Novo título",
            Descricao = "Nova descrição",
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = default
        };
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(1, dtoDefault));

        var dtoAnteriorCriacao = new AtualizarTarefaDto
        {
            Titulo = "Novo título",
            Descricao = "Nova descrição",
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = 1,
            CategoriaId = 1,
            DataVencimento = new DateTime(2026, 5, 9)
        };
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(1, dtoAnteriorCriacao));
    }

    [Fact]
    public async Task AtualizarAsync_QuandoUsuarioOuCategoriaNaoExistem_DeveLancarNaoEncontradoException()
    {
        var tarefa = CriarTarefaModelo(dataCriacao: DateTime.Today.AddDays(-5));
        var dto = new AtualizarTarefaDto
        {
            Titulo = "Novo título",
            Descricao = "Nova descrição",
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = 10,
            CategoriaId = 20,
            DataVencimento = DateTime.Today.AddDays(1)
        };
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefa);

        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(10)).ReturnsAsync((Usuario?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(1, dto));

        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(10)).ReturnsAsync(new Usuario { Id = 10, Nome = "João" });
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(20)).ReturnsAsync((Categoria?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComDadosValidos_DeveAtualizarERetornarDto()
    {
        var tarefa = CriarTarefaModelo(dataCriacao: DateTime.Today.AddDays(-5));
        var dto = new AtualizarTarefaDto
        {
            Titulo = "  Título Atualizado  ",
            Descricao = "  Descrição Atualizada  ",
            Prioridade = PrioridadeTarefa.Alta,
            UsuarioId = 2,
            CategoriaId = 3,
            DataVencimento = DateTime.Today.AddDays(5)
        };

        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefa);
        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync(new Usuario { Id = 2, Nome = "Maria" });
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(3)).ReturnsAsync(new Categoria { Id = 3, Nome = "Casa" });

        var resultado = await _service.AtualizarAsync(1, dto);

        Assert.Equal("Título Atualizado", resultado.Titulo);
        Assert.Equal("Maria", resultado.NomeUsuario);
        Assert.Equal("Casa", resultado.NomeCategoria);
        _tarefaRepoMock.Verify(r => r.AtualizarAsync(tarefa), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoEncontrada_DeveRemover()
    {
        var tarefa = CriarTarefaModelo();
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefa);

        await _service.ExcluirAsync(1);

        _tarefaRepoMock.Verify(r => r.RemoverAsync(tarefa), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoNaoEncontrada_DeveLancarNaoEncontradoException()
    {
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Tarefa?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ExcluirAsync(1));
    }

    [Fact]
    public async Task AlterarStatusAsync_ComEntradaInvalidaOuNaoEncontrada_DeveLancarExcecao()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AlterarStatusAsync(1, null!));
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AlterarStatusAsync(1, new AlterarStatusTarefaDto { Status = (StatusTarefa)99 }));

        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Tarefa?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            _service.AlterarStatusAsync(1, new AlterarStatusTarefaDto { Status = StatusTarefa.EmAndamento }));
    }

    [Fact]
    public async Task AlterarStatusAsync_ComMesmoStatusOuTransicaoInvalida_DeveLancarConflitoException()
    {
        var tarefaPendente = CriarTarefaModelo(status: StatusTarefa.Pendente);
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefaPendente);

        await Assert.ThrowsAsync<ConflitoException>(() =>
            _service.AlterarStatusAsync(1, new AlterarStatusTarefaDto { Status = StatusTarefa.Pendente }));

        await Assert.ThrowsAsync<ConflitoException>(() =>
            _service.AlterarStatusAsync(1, new AlterarStatusTarefaDto { Status = StatusTarefa.Concluida }));
    }

    [Theory]
    [InlineData(StatusTarefa.Pendente, StatusTarefa.EmAndamento, true)]
    [InlineData(StatusTarefa.Pendente, StatusTarefa.Cancelada, true)]
    [InlineData(StatusTarefa.Pendente, StatusTarefa.Concluida, false)]
    [InlineData(StatusTarefa.EmAndamento, StatusTarefa.Pendente, true)]
    [InlineData(StatusTarefa.EmAndamento, StatusTarefa.Concluida, true)]
    [InlineData(StatusTarefa.EmAndamento, StatusTarefa.Cancelada, true)]
    [InlineData(StatusTarefa.Concluida, StatusTarefa.EmAndamento, false)]
    [InlineData(StatusTarefa.Cancelada, StatusTarefa.Pendente, false)]
    public void TransicaoStatusPermitida_DeveValidarRegrasDeTransicao(
        StatusTarefa atual, StatusTarefa novo, bool esperado)
    {
        Assert.Equal(esperado, TarefaService.TransicaoStatusPermitida(atual, novo));
    }

    [Fact]
    public async Task AlterarStatusAsync_ComTransicaoValida_DeveAtualizarStatus()
    {
        var tarefa = CriarTarefaModelo(status: StatusTarefa.Pendente);
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(tarefa);

        var resultado = await _service.AlterarStatusAsync(1, new AlterarStatusTarefaDto { Status = StatusTarefa.EmAndamento });

        Assert.Equal(StatusTarefa.EmAndamento, resultado.Status);
        _tarefaRepoMock.Verify(r => r.AtualizarAsync(tarefa), Times.Once);
    }

    [Fact]
    public async Task AlterarPrioridadeAsync_ValidacoesEFluxoPrincipal()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AlterarPrioridadeAsync(1, null!));
        await Assert.ThrowsAsync<ValidacaoException>(() =>
            _service.AlterarPrioridadeAsync(1, new AlterarPrioridadeTarefaDto { Prioridade = (PrioridadeTarefa)99 }));

        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Tarefa?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            _service.AlterarPrioridadeAsync(99, new AlterarPrioridadeTarefaDto { Prioridade = PrioridadeTarefa.Alta }));

        var concluida = CriarTarefaModelo(status: StatusTarefa.Concluida);
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync(concluida);
        await Assert.ThrowsAsync<ConflitoException>(() =>
            _service.AlterarPrioridadeAsync(2, new AlterarPrioridadeTarefaDto { Prioridade = PrioridadeTarefa.Alta }));

        var pendente = CriarTarefaModelo(status: StatusTarefa.Pendente);
        _tarefaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(pendente);
        var resultado = await _service.AlterarPrioridadeAsync(1, new AlterarPrioridadeTarefaDto { Prioridade = PrioridadeTarefa.Urgente });

        Assert.Equal(PrioridadeTarefa.Urgente, resultado.Prioridade);
    }

    [Fact]
    public async Task FiltrosEBuscas_DevemRetornarResultadosOuLancarExcecoesQuandoNecessario()
    {
        var tarefa = CriarTarefaModelo();

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.FiltrarPorStatusAsync((StatusTarefa)99));
        _tarefaRepoMock.Setup(r => r.ObterPorStatusAsync(StatusTarefa.Pendente)).ReturnsAsync([tarefa]);
        Assert.Single(await _service.FiltrarPorStatusAsync(StatusTarefa.Pendente));

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.FiltrarPorPrioridadeAsync((PrioridadeTarefa)99));
        _tarefaRepoMock.Setup(r => r.ObterPorPrioridadeAsync(PrioridadeTarefa.Media)).ReturnsAsync([tarefa]);
        Assert.Single(await _service.FiltrarPorPrioridadeAsync(PrioridadeTarefa.Media));

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.FiltrarPorCategoriaAsync(0));
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Categoria?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.FiltrarPorCategoriaAsync(1));
        _categoriaRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(new Categoria { Id = 1, Nome = "Estudos" });
        _tarefaRepoMock.Setup(r => r.ObterPorCategoriaAsync(1)).ReturnsAsync([tarefa]);
        Assert.Single(await _service.FiltrarPorCategoriaAsync(1));

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.FiltrarPorUsuarioAsync(0));
        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Usuario?)null);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.FiltrarPorUsuarioAsync(1));
        _usuarioRepoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(new Usuario { Id = 1, Nome = "Ana" });
        _tarefaRepoMock.Setup(r => r.ObterPorUsuarioAsync(1)).ReturnsAsync([tarefa]);
        Assert.Single(await _service.FiltrarPorUsuarioAsync(1));

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.BuscarPorTituloAsync("   "));
        _tarefaRepoMock.Setup(r => r.BuscarPorTituloAsync("xUnit")).ReturnsAsync([tarefa]);
        Assert.Single(await _service.BuscarPorTituloAsync("xUnit"));
    }

    [Fact]
    public async Task ListarAtrasadasEConcluidas_DevemFiltrarEMapearCorretamente()
    {
        var atrasada = CriarTarefaModelo(id: 1, status: StatusTarefa.Pendente, dataVencimento: DateTime.Today.AddDays(-1));
        var concluida = CriarTarefaModelo(id: 2, status: StatusTarefa.Concluida, dataVencimento: DateTime.Today.AddDays(-2));

        _tarefaRepoMock.Setup(r => r.ObterAtrasadasAsync(DateTime.Today)).ReturnsAsync([atrasada, concluida]);
        var listaAtrasadas = (await _service.ListarAtrasadasAsync()).ToList();

        Assert.Single(listaAtrasadas);
        Assert.Equal(1, listaAtrasadas[0].Id);
        Assert.True(listaAtrasadas[0].EstaAtrasada);

        _tarefaRepoMock.Setup(r => r.ObterPorStatusAsync(StatusTarefa.Concluida)).ReturnsAsync([concluida]);
        var listaConcluidas = (await _service.ListarConcluidasAsync()).ToList();

        Assert.Single(listaConcluidas);
        Assert.Equal(2, listaConcluidas[0].Id);
        Assert.False(listaConcluidas[0].EstaAtrasada);
    }

    [Theory]
    [InlineData(StatusTarefa.Pendente, -1, true)]
    [InlineData(StatusTarefa.EmAndamento, -2, true)]
    [InlineData(StatusTarefa.Pendente, 0, false)]
    [InlineData(StatusTarefa.Concluida, -5, false)]
    [InlineData(StatusTarefa.Cancelada, -5, false)]
    public void EstaAtrasada_DeveCalcularCorretamente(StatusTarefa status, int diasOffset, bool esperado)
    {
        var referencia = new DateTime(2026, 6, 15);
        var tarefa = CriarTarefaModelo(status: status, dataVencimento: referencia.AddDays(diasOffset));

        Assert.Equal(esperado, TarefaService.EstaAtrasada(tarefa, referencia));
    }
}
