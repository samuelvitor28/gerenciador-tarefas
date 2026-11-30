using GerenciadorTarefas.Api.Controllers;
using GerenciadorTarefas.Api.DTOs.Categorias;
using GerenciadorTarefas.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GerenciadorTarefas.Tests.Controllers;

public class CategoriasControllerTests
{
    private readonly Mock<ICategoriaService> _serviceMock;
    private readonly CategoriasController _controller;

    public CategoriasControllerTests()
    {
        _serviceMock = new Mock<ICategoriaService>();
        _controller = new CategoriasController(_serviceMock.Object);
    }

    [Fact]
    public async Task ListarTodas_DeveRetornarOkComCategorias()
    {
        var lista = new List<CategoriaResponseDto> { new() { Id = 1, Nome = "Trabalho", Descricao = "Geral" } };
        _serviceMock.Setup(s => s.ListarTodasAsync()).ReturnsAsync(lista);

        var resultado = await _controller.ListarTodas();

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        var retorno = Assert.IsAssignableFrom<IEnumerable<CategoriaResponseDto>>(okResult.Value);
        Assert.Single(retorno);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarOkComCategoria()
    {
        var dto = new CategoriaResponseDto { Id = 1, Nome = "Trabalho" };
        _serviceMock.Setup(s => s.ObterPorIdAsync(1)).ReturnsAsync(dto);

        var resultado = await _controller.ObterPorId(1);

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(dto, okResult.Value);
    }

    [Fact]
    public async Task Criar_DeveRetornarCreatedAtAction()
    {
        var entrada = new CriarCategoriaDto { Nome = "Estudos", Descricao = "PUC" };
        var criado = new CategoriaResponseDto { Id = 3, Nome = "Estudos", Descricao = "PUC" };
        _serviceMock.Setup(s => s.CriarAsync(entrada)).ReturnsAsync(criado);

        var resultado = await _controller.Criar(entrada);

        var created = Assert.IsType<CreatedAtActionResult>(resultado.Result);
        Assert.Equal(nameof(CategoriasController.ObterPorId), created.ActionName);
        Assert.Equal(3, created.RouteValues?["id"]);
        Assert.Equal(criado, created.Value);
    }

    [Fact]
    public async Task Atualizar_DeveRetornarOkComCategoriaAtualizada()
    {
        var entrada = new AtualizarCategoriaDto { Nome = "Estudos", Descricao = "Atualizada" };
        var atualizado = new CategoriaResponseDto { Id = 3, Nome = "Estudos", Descricao = "Atualizada" };
        _serviceMock.Setup(s => s.AtualizarAsync(3, entrada)).ReturnsAsync(atualizado);

        var resultado = await _controller.Atualizar(3, entrada);

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(atualizado, okResult.Value);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNoContent()
    {
        _serviceMock.Setup(s => s.ExcluirAsync(3)).Returns(Task.CompletedTask);

        var resultado = await _controller.Excluir(3);

        Assert.IsType<NoContentResult>(resultado);
        _serviceMock.Verify(s => s.ExcluirAsync(3), Times.Once);
    }
}
