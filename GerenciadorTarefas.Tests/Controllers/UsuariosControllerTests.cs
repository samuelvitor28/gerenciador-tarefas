using GerenciadorTarefas.Api.Controllers;
using GerenciadorTarefas.Api.DTOs.Usuarios;
using GerenciadorTarefas.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GerenciadorTarefas.Tests.Controllers;

public class UsuariosControllerTests
{
    private readonly Mock<IUsuarioService> _serviceMock;
    private readonly UsuariosController _controller;

    public UsuariosControllerTests()
    {
        _serviceMock = new Mock<IUsuarioService>();
        _controller = new UsuariosController(_serviceMock.Object);
    }

    [Fact]
    public async Task ListarTodos_DeveRetornarOkComListaDeUsuarios()
    {
        var lista = new List<UsuarioResponseDto> { new() { Id = 1, Nome = "Ana", Email = "ana@email.com" } };
        _serviceMock.Setup(s => s.ListarTodosAsync()).ReturnsAsync(lista);

        var resultado = await _controller.ListarTodos();

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        var retorno = Assert.IsAssignableFrom<IEnumerable<UsuarioResponseDto>>(okResult.Value);
        Assert.Single(retorno);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarOkComUsuario()
    {
        var dto = new UsuarioResponseDto { Id = 1, Nome = "Ana", Email = "ana@email.com" };
        _serviceMock.Setup(s => s.ObterPorIdAsync(1)).ReturnsAsync(dto);

        var resultado = await _controller.ObterPorId(1);

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        var retorno = Assert.IsType<UsuarioResponseDto>(okResult.Value);
        Assert.Equal(1, retorno.Id);
    }

    [Fact]
    public async Task Criar_DeveRetornarCreatedAtActionComUsuarioCriado()
    {
        var entrada = new CriarUsuarioDto { Nome = "Ana", Email = "ana@email.com" };
        var criado = new UsuarioResponseDto { Id = 10, Nome = "Ana", Email = "ana@email.com" };
        _serviceMock.Setup(s => s.CriarAsync(entrada)).ReturnsAsync(criado);

        var resultado = await _controller.Criar(entrada);

        var created = Assert.IsType<CreatedAtActionResult>(resultado.Result);
        Assert.Equal(nameof(UsuariosController.ObterPorId), created.ActionName);
        Assert.Equal(10, created.RouteValues?["id"]);
        Assert.Equal(criado, created.Value);
    }

    [Fact]
    public async Task Atualizar_DeveRetornarOkComUsuarioAtualizado()
    {
        var entrada = new AtualizarUsuarioDto { Nome = "Ana Nova", Email = "ana@email.com" };
        var atualizado = new UsuarioResponseDto { Id = 1, Nome = "Ana Nova", Email = "ana@email.com" };
        _serviceMock.Setup(s => s.AtualizarAsync(1, entrada)).ReturnsAsync(atualizado);

        var resultado = await _controller.Atualizar(1, entrada);

        var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
        Assert.Equal(atualizado, okResult.Value);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNoContent()
    {
        _serviceMock.Setup(s => s.ExcluirAsync(1)).Returns(Task.CompletedTask);

        var resultado = await _controller.Excluir(1);

        Assert.IsType<NoContentResult>(resultado);
        _serviceMock.Verify(s => s.ExcluirAsync(1), Times.Once);
    }
}
