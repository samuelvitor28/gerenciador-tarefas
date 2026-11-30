using GerenciadorTarefas.Api.DTOs.Categorias;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services;
using GerenciadorTarefas.Api.Services.Exceptions;
using Moq;

namespace GerenciadorTarefas.Tests.Services;

public class CategoriaServiceTests
{
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly CategoriaService _service;

    public CategoriaServiceTests()
    {
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();
        _service = new CategoriaService(_categoriaRepositoryMock.Object);
    }

    [Fact]
    public async Task ListarTodasAsync_DeveRetornarCategoriasMapeadas()
    {
        var categorias = new List<Categoria>
        {
            new() { Id = 1, Nome = "Trabalho", Descricao = "Demandas do trabalho" },
            new() { Id = 2, Nome = "Estudos", Descricao = "Faculdade" }
        };
        _categoriaRepositoryMock.Setup(r => r.ObterTodasAsync()).ReturnsAsync(categorias);

        var resultado = (await _service.ListarTodasAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Trabalho", resultado[0].Nome);
        Assert.Equal("Faculdade", resultado[1].Descricao);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task ObterPorIdAsync_ComIdInvalido_DeveLancarValidacaoException(int id)
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.ObterPorIdAsync(id));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoNaoEncontrada_DeveLancarNaoEncontradoException()
    {
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Categoria?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ObterPorIdAsync(99));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoEncontrada_DeveRetornarDto()
    {
        var categoria = new Categoria { Id = 1, Nome = "Trabalho", Descricao = "Geral" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(categoria);

        var resultado = await _service.ObterPorIdAsync(1);

        Assert.Equal(1, resultado.Id);
        Assert.Equal("Trabalho", resultado.Nome);
        Assert.Equal("Geral", resultado.Descricao);
    }

    [Fact]
    public async Task CriarAsync_ComDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    public async Task CriarAsync_ComNomeInvalido_DeveLancarValidacaoException(string nome)
    {
        var dto = new CriarCategoriaDto { Nome = nome, Descricao = "Desc" };

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dto));
    }

    [Fact]
    public async Task CriarAsync_ComNomeOuDescricaoAcimaDoLimite_DeveLancarValidacaoException()
    {
        var dto = new CriarCategoriaDto
        {
            Nome = new string('x', 81),
            Descricao = new string('y', 301)
        };

        var ex = await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dto));
        Assert.NotNull(ex.Detalhes);
        Assert.Equal(2, ex.Detalhes.Count);
    }

    [Fact]
    public async Task CriarAsync_ComNomeDuplicado_DeveLancarConflitoException()
    {
        var dto = new CriarCategoriaDto { Nome = "Trabalho", Descricao = "Desc" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorNomeAsync("Trabalho"))
            .ReturnsAsync(new Categoria { Id = 2, Nome = "Trabalho" });

        await Assert.ThrowsAsync<ConflitoException>(() => _service.CriarAsync(dto));
    }

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveLimparEspacosEPersistir()
    {
        var dto = new CriarCategoriaDto { Nome = "  Casa  ", Descricao = null! };
        _categoriaRepositoryMock.Setup(r => r.ObterPorNomeAsync("Casa")).ReturnsAsync((Categoria?)null);
        _categoriaRepositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<Categoria>()))
            .ReturnsAsync((Categoria c) =>
            {
                c.Id = 7;
                return c;
            });

        var resultado = await _service.CriarAsync(dto);

        Assert.Equal(7, resultado.Id);
        Assert.Equal("Casa", resultado.Nome);
        Assert.Equal(string.Empty, resultado.Descricao);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInvalidoOuDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(0, new AtualizarCategoriaDto()));
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(1, null!));
    }

    [Fact]
    public async Task AtualizarAsync_QuandoNaoEncontrada_DeveLancarNaoEncontradoException()
    {
        var dto = new AtualizarCategoriaDto { Nome = "Nova", Descricao = "Desc" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Categoria?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComNomeDeOutraCategoria_DeveLancarConflitoException()
    {
        var dto = new AtualizarCategoriaDto { Nome = "Estudos", Descricao = "Desc" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1))
            .ReturnsAsync(new Categoria { Id = 1, Nome = "Trabalho" });
        _categoriaRepositoryMock.Setup(r => r.ObterPorNomeAsync("Estudos"))
            .ReturnsAsync(new Categoria { Id = 2, Nome = "Estudos" });

        await Assert.ThrowsAsync<ConflitoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComDadosValidos_DeveAtualizarERetornarDto()
    {
        var categoria = new Categoria { Id = 1, Nome = "Trabalho", Descricao = "Antiga" };
        var dto = new AtualizarCategoriaDto { Nome = "  Trabalho Remoto  ", Descricao = "  Nova desc  " };

        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(categoria);
        _categoriaRepositoryMock.Setup(r => r.ObterPorNomeAsync("Trabalho Remoto")).ReturnsAsync((Categoria?)null);
        _categoriaRepositoryMock.Setup(r => r.AtualizarAsync(categoria)).Returns(Task.CompletedTask);

        var resultado = await _service.AtualizarAsync(1, dto);

        Assert.Equal("Trabalho Remoto", resultado.Nome);
        Assert.Equal("Nova desc", resultado.Descricao);
        _categoriaRepositoryMock.Verify(r => r.AtualizarAsync(categoria), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_ComIdInvalido_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.ExcluirAsync(0));
    }

    [Fact]
    public async Task ExcluirAsync_QuandoNaoEncontrada_DeveLancarNaoEncontradoException()
    {
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Categoria?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ExcluirAsync(1));
    }

    [Fact]
    public async Task ExcluirAsync_QuandoPossuiTarefas_DeveLancarConflitoException()
    {
        var categoria = new Categoria { Id = 1, Nome = "Trabalho" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(categoria);
        _categoriaRepositoryMock.Setup(r => r.PossuiTarefasAsync(1)).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflitoException>(() => _service.ExcluirAsync(1));
        _categoriaRepositoryMock.Verify(r => r.RemoverAsync(It.IsAny<Categoria>()), Times.Never);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoSemTarefas_DeveRemover()
    {
        var categoria = new Categoria { Id = 1, Nome = "Trabalho" };
        _categoriaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(categoria);
        _categoriaRepositoryMock.Setup(r => r.PossuiTarefasAsync(1)).ReturnsAsync(false);

        await _service.ExcluirAsync(1);

        _categoriaRepositoryMock.Verify(r => r.RemoverAsync(categoria), Times.Once);
    }
}
