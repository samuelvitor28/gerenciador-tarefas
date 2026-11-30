using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;

namespace GerenciadorTarefas.Tests.Repositories;

public class UsuarioRepositoryTests
{
    [Fact]
    public async Task CrudEBuscas_DeveExecutarTodasOperacoesComSucesso()
    {
        using var db = new SqliteTestDb();
        var repo = new UsuarioRepository(db.Context);

        var u1 = await repo.AdicionarAsync(new Usuario { Nome = "Bruno", Email = "bruno@email.com", DataCriacao = DateTime.Now });
        var u2 = await repo.AdicionarAsync(new Usuario { Nome = "Ana", Email = "ana@email.com", DataCriacao = DateTime.Now });

        var todos = (await repo.ObterTodosAsync()).ToList();
        Assert.Equal(2, todos.Count);
        Assert.Equal("Ana", todos[0].Nome); // ordenado por Nome

        var porId = await repo.ObterPorIdAsync(u1.Id);
        Assert.NotNull(porId);
        Assert.Equal("Bruno", porId.Nome);

        var porEmail = await repo.ObterPorEmailAsync("  ANA@EMAIL.COM ");
        Assert.NotNull(porEmail);
        Assert.Equal(u2.Id, porEmail.Id);

        Assert.False(await repo.PossuiTarefasAsync(u1.Id));

        porId.Nome = "Bruno Silva";
        await repo.AtualizarAsync(porId);
        Assert.Equal("Bruno Silva", (await repo.ObterPorIdAsync(u1.Id))?.Nome);

        await repo.RemoverAsync(porId);
        Assert.Null(await repo.ObterPorIdAsync(u1.Id));
    }

    [Fact]
    public async Task PossuiTarefasAsync_QuandoUsuarioTemTarefa_DeveRetornarTrue()
    {
        using var db = new SqliteTestDb();
        var usuarioRepo = new UsuarioRepository(db.Context);
        var categoriaRepo = new CategoriaRepository(db.Context);
        var tarefaRepo = new TarefaRepository(db.Context);

        var usuario = await usuarioRepo.AdicionarAsync(new Usuario { Nome = "Ana", Email = "ana@email.com", DataCriacao = DateTime.Now });
        var categoria = await categoriaRepo.AdicionarAsync(new Categoria { Nome = "Trabalho", Descricao = "Geral" });
        await tarefaRepo.AdicionarAsync(new Tarefa
        {
            Titulo = "Teste",
            Descricao = "Descricao teste",
            DataCriacao = DateTime.Now,
            DataVencimento = DateTime.Today.AddDays(1),
            Status = StatusTarefa.Pendente,
            Prioridade = PrioridadeTarefa.Media,
            UsuarioId = usuario.Id,
            CategoriaId = categoria.Id
        });

        Assert.True(await usuarioRepo.PossuiTarefasAsync(usuario.Id));
    }
}
