using GerenciadorTarefas.Api.DTOs.Usuarios;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services;
using GerenciadorTarefas.Api.Services.Exceptions;
using Moq;

namespace GerenciadorTarefas.Tests.Services;

public class UsuarioServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
    private readonly UsuarioService _service;

    public UsuarioServiceTests()
    {
        _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        _service = new UsuarioService(_usuarioRepositoryMock.Object);
    }

    [Fact]
    public async Task ListarTodosAsync_DeveRetornarListaMapeadaDeUsuarios()
    {
        var data = new DateTime(2026, 1, 10);
        var usuarios = new List<Usuario>
        {
            new() { Id = 1, Nome = "Ana Silva", Email = "ana@email.com", DataCriacao = data },
            new() { Id = 2, Nome = "Bruno Costa", Email = "bruno@email.com", DataCriacao = data }
        };
        _usuarioRepositoryMock.Setup(r => r.ObterTodosAsync()).ReturnsAsync(usuarios);

        var resultado = (await _service.ListarTodosAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Ana Silva", resultado[0].Nome);
        Assert.Equal("ana@email.com", resultado[0].Email);
        Assert.Equal("Bruno Costa", resultado[1].Nome);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ObterPorIdAsync_ComIdInvalido_DeveLancarValidacaoException(int id)
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.ObterPorIdAsync(id));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoNaoEncontrado_DeveLancarNaoEncontradoException()
    {
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Usuario?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ObterPorIdAsync(99));
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoEncontrado_DeveRetornarUsuarioDto()
    {
        var usuario = new Usuario { Id = 1, Nome = "Ana Silva", Email = "ana@email.com", DataCriacao = DateTime.Today };
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(usuario);

        var resultado = await _service.ObterPorIdAsync(1);

        Assert.Equal(1, resultado.Id);
        Assert.Equal("Ana Silva", resultado.Nome);
        Assert.Equal("ana@email.com", resultado.Email);
    }

    [Fact]
    public async Task CriarAsync_ComDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(null!));
    }

    [Theory]
    [InlineData("", "ana@email.com")]
    [InlineData("Ab", "ana@email.com")]
    [InlineData("Ana Silva", "")]
    [InlineData("Ana Silva", "email-invalido")]
    public async Task CriarAsync_ComDadosInvalidos_DeveLancarValidacaoException(string nome, string email)
    {
        var dto = new CriarUsuarioDto { Nome = nome, Email = email };

        await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dto));
    }

    [Fact]
    public async Task CriarAsync_ComNomeOuEmailAcimaDoLimite_DeveLancarValidacaoException()
    {
        var dto = new CriarUsuarioDto
        {
            Nome = new string('a', 101),
            Email = new string('b', 145) + "@x.com"
        };

        var ex = await Assert.ThrowsAsync<ValidacaoException>(() => _service.CriarAsync(dto));
        Assert.NotNull(ex.Detalhes);
        Assert.Equal(2, ex.Detalhes.Count);
    }

    [Fact]
    public async Task CriarAsync_ComEmailDuplicado_DeveLancarConflitoException()
    {
        var dto = new CriarUsuarioDto { Nome = "Ana Silva", Email = "ANA@EMAIL.COM" };
        _usuarioRepositoryMock.Setup(r => r.ObterPorEmailAsync("ana@email.com"))
            .ReturnsAsync(new Usuario { Id = 5, Nome = "Outra", Email = "ana@email.com" });

        await Assert.ThrowsAsync<ConflitoException>(() => _service.CriarAsync(dto));
    }

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveNormalizarEmailEPersistir()
    {
        var dto = new CriarUsuarioDto { Nome = "  Ana Silva  ", Email = "  ANA@Email.com  " };
        _usuarioRepositoryMock.Setup(r => r.ObterPorEmailAsync("ana@email.com")).ReturnsAsync((Usuario?)null);
        _usuarioRepositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<Usuario>()))
            .ReturnsAsync((Usuario u) =>
            {
                u.Id = 10;
                return u;
            });

        var resultado = await _service.CriarAsync(dto);

        Assert.Equal(10, resultado.Id);
        Assert.Equal("Ana Silva", resultado.Nome);
        Assert.Equal("ana@email.com", resultado.Email);
        _usuarioRepositoryMock.Verify(r => r.AdicionarAsync(It.Is<Usuario>(
            u => u.Nome == "Ana Silva" && u.Email == "ana@email.com")), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInvalidoOuDtoNulo_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(0, new AtualizarUsuarioDto()));
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.AtualizarAsync(1, null!));
    }

    [Fact]
    public async Task AtualizarAsync_QuandoUsuarioNaoExiste_DeveLancarNaoEncontradoException()
    {
        var dto = new AtualizarUsuarioDto { Nome = "Ana Silva", Email = "ana@email.com" };
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Usuario?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComEmailDeOutroUsuario_DeveLancarConflitoException()
    {
        var dto = new AtualizarUsuarioDto { Nome = "Ana Silva", Email = "usado@email.com" };
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1))
            .ReturnsAsync(new Usuario { Id = 1, Nome = "Ana", Email = "ana@email.com" });
        _usuarioRepositoryMock.Setup(r => r.ObterPorEmailAsync("usado@email.com"))
            .ReturnsAsync(new Usuario { Id = 2, Nome = "Outro", Email = "usado@email.com" });

        await Assert.ThrowsAsync<ConflitoException>(() => _service.AtualizarAsync(1, dto));
    }

    [Fact]
    public async Task AtualizarAsync_ComDadosValidosEMesmoEmail_DeveAtualizarERetornarDto()
    {
        var usuario = new Usuario { Id = 1, Nome = "Ana", Email = "ana@email.com", DataCriacao = DateTime.Today };
        var dto = new AtualizarUsuarioDto { Nome = "Ana Atualizada", Email = "ANA@email.com" };

        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(usuario);
        _usuarioRepositoryMock.Setup(r => r.ObterPorEmailAsync("ana@email.com")).ReturnsAsync(usuario);
        _usuarioRepositoryMock.Setup(r => r.AtualizarAsync(usuario)).Returns(Task.CompletedTask);

        var resultado = await _service.AtualizarAsync(1, dto);

        Assert.Equal("Ana Atualizada", resultado.Nome);
        Assert.Equal("ana@email.com", resultado.Email);
        _usuarioRepositoryMock.Verify(r => r.AtualizarAsync(usuario), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_ComIdInvalido_DeveLancarValidacaoException()
    {
        await Assert.ThrowsAsync<ValidacaoException>(() => _service.ExcluirAsync(-5));
    }

    [Fact]
    public async Task ExcluirAsync_QuandoUsuarioNaoEncontrado_DeveLancarNaoEncontradoException()
    {
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync((Usuario?)null);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.ExcluirAsync(1));
    }

    [Fact]
    public async Task ExcluirAsync_QuandoUsuarioPossuiTarefas_DeveLancarConflitoException()
    {
        var usuario = new Usuario { Id = 1, Nome = "Ana", Email = "ana@email.com" };
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(usuario);
        _usuarioRepositoryMock.Setup(r => r.PossuiTarefasAsync(1)).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflitoException>(() => _service.ExcluirAsync(1));
        _usuarioRepositoryMock.Verify(r => r.RemoverAsync(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoUsuarioSemTarefas_DeveRemover()
    {
        var usuario = new Usuario { Id = 1, Nome = "Ana", Email = "ana@email.com" };
        _usuarioRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(usuario);
        _usuarioRepositoryMock.Setup(r => r.PossuiTarefasAsync(1)).ReturnsAsync(false);

        await _service.ExcluirAsync(1);

        _usuarioRepositoryMock.Verify(r => r.RemoverAsync(usuario), Times.Once);
    }
}
