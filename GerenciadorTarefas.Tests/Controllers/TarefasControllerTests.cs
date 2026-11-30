using GerenciadorTarefas.Api.Controllers;
using GerenciadorTarefas.Api.DTOs.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GerenciadorTarefas.Tests.Controllers;

public class TarefasControllerTests
{
    private readonly Mock<ITarefaService> _serviceMock;
    private readonly TarefasController _controller;

    public TarefasControllerTests()
    {
        _serviceMock = new Mock<ITarefaService>();
        _controller = new TarefasController(_serviceMock.Object);
    }

    private static TarefaResponseDto CriarDto(int id = 1) => new()
    {
        Id = id,
        Titulo = "Tarefa Teste",
        Descricao = "Descrição da tarefa",
        Status = StatusTarefa.Pendente,
        Prioridade = PrioridadeTarefa.Media,
        UsuarioId = 1,
        CategoriaId = 1
    };

    [Fact]
    public async Task ListarTodas_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.ListarTodasAsync()).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.ListarTodas();

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarOk()
    {
        var dto = CriarDto();
        _serviceMock.Setup(s => s.ObterPorIdAsync(1)).ReturnsAsync(dto);

        var resultado = await _controller.ObterPorId(1);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task Criar_DeveRetornarCreatedAtAction()
    {
        var entrada = new CriarTarefaDto { Titulo = "Nova", Descricao = "Desc nova", UsuarioId = 1, CategoriaId = 1 };
        var criado = CriarDto(5);
        _serviceMock.Setup(s => s.CriarAsync(entrada)).ReturnsAsync(criado);

        var resultado = await _controller.Criar(entrada);

        var created = Assert.IsType<CreatedAtActionResult>(resultado.Result);
        Assert.Equal(nameof(TarefasController.ObterPorId), created.ActionName);
        Assert.Equal(5, created.RouteValues?["id"]);
        Assert.Equal(criado, created.Value);
    }

    [Fact]
    public async Task Atualizar_DeveRetornarOk()
    {
        var entrada = new AtualizarTarefaDto { Titulo = "Atualizada", Descricao = "Desc", UsuarioId = 1, CategoriaId = 1 };
        var atualizado = CriarDto();
        _serviceMock.Setup(s => s.AtualizarAsync(1, entrada)).ReturnsAsync(atualizado);

        var resultado = await _controller.Atualizar(1, entrada);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(atualizado, ok.Value);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNoContent()
    {
        _serviceMock.Setup(s => s.ExcluirAsync(1)).Returns(Task.CompletedTask);

        var resultado = await _controller.Excluir(1);

        Assert.IsType<NoContentResult>(resultado);
    }

    [Fact]
    public async Task AlterarStatus_DeveRetornarOk()
    {
        var entrada = new AlterarStatusTarefaDto { Status = StatusTarefa.EmAndamento };
        var atualizado = CriarDto();
        _serviceMock.Setup(s => s.AlterarStatusAsync(1, entrada)).ReturnsAsync(atualizado);

        var resultado = await _controller.AlterarStatus(1, entrada);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(atualizado, ok.Value);
    }

    [Fact]
    public async Task AlterarPrioridade_DeveRetornarOk()
    {
        var entrada = new AlterarPrioridadeTarefaDto { Prioridade = PrioridadeTarefa.Alta };
        var atualizado = CriarDto();
        _serviceMock.Setup(s => s.AlterarPrioridadeAsync(1, entrada)).ReturnsAsync(atualizado);

        var resultado = await _controller.AlterarPrioridade(1, entrada);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(atualizado, ok.Value);
    }

    [Fact]
    public async Task FiltrarPorStatus_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.FiltrarPorStatusAsync(StatusTarefa.Pendente)).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.FiltrarPorStatus(StatusTarefa.Pendente);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task FiltrarPorPrioridade_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.FiltrarPorPrioridadeAsync(PrioridadeTarefa.Alta)).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.FiltrarPorPrioridade(PrioridadeTarefa.Alta);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task FiltrarPorCategoria_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.FiltrarPorCategoriaAsync(1)).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.FiltrarPorCategoria(1);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task FiltrarPorUsuario_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.FiltrarPorUsuarioAsync(1)).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.FiltrarPorUsuario(1);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task BuscarPorTitulo_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.BuscarPorTituloAsync("Teste")).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.BuscarPorTitulo("Teste");

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task ListarAtrasadas_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.ListarAtrasadasAsync()).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.ListarAtrasadas();

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }

    [Fact]
    public async Task ListarConcluidas_DeveRetornarOk()
    {
        _serviceMock.Setup(s => s.ListarConcluidasAsync()).ReturnsAsync([CriarDto()]);

        var resultado = await _controller.ListarConcluidas();

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<TarefaResponseDto>>(ok.Value));
    }
}
