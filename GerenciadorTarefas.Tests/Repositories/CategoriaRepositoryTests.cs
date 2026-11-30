using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;

namespace GerenciadorTarefas.Tests.Repositories;

public class CategoriaRepositoryTests
{
    [Fact]
    public async Task CrudEBuscas_DeveExecutarTodasOperacoesComSucesso()
    {
        using var db = new SqliteTestDb();
        var repo = new CategoriaRepository(db.Context);

        var c1 = await repo.AdicionarAsync(new Categoria { Nome = "Trabalho", Descricao = "Escritório" });
        var c2 = await repo.AdicionarAsync(new Categoria { Nome = "Casa", Descricao = "Doméstico" });

        var todas = (await repo.ObterTodasAsync()).ToList();
        Assert.Equal(2, todas.Count);
        Assert.Equal("Casa", todas[0].Nome); // ordenado por Nome

        var porId = await repo.ObterPorIdAsync(c1.Id);
        Assert.NotNull(porId);
        Assert.Equal("Trabalho", porId.Nome);

        var porNome = await repo.ObterPorNomeAsync("  casa  ");
        Assert.NotNull(porNome);
        Assert.Equal(c2.Id, porNome.Id);

        Assert.False(await repo.PossuiTarefasAsync(c1.Id));

        porId.Descricao = "Atualizada";
        await repo.AtualizarAsync(porId);
        Assert.Equal("Atualizada", (await repo.ObterPorIdAsync(c1.Id))?.Descricao);

        await repo.RemoverAsync(porId);
        Assert.Null(await repo.ObterPorIdAsync(c1.Id));
    }

    [Fact]
    public async Task PossuiTarefasAsync_QuandoCategoriaTemTarefa_DeveRetornarTrue()
    {
        using var db = new SqliteTestDb();
        var usuarioRepo = new UsuarioRepository(db.Context);
        var categoriaRepo = new CategoriaRepository(db.Context);
        var tarefaRepo = new TarefaRepository(db.Context);

        var usuario = await usuarioRepo.AdicionarAsync(new Usuario { Nome = "Ana", Email = "ana@email.com", DataCriacao = DateTime.Now });
        var categoria = await categoriaRepo.AdicionarAsync(new Categoria { Nome = "Estudos", Descricao = "PUC" });
        await tarefaRepo.AdicionarAsync(new Tarefa
        {
            Titulo = "Estudar",
            Descricao = "Revisar conteúdo",
            DataCriacao = DateTime.Now,
            DataVencimento = DateTime.Today.AddDays(2),
            Status = StatusTarefa.Pendente,
            Prioridade = PrioridadeTarefa.Alta,
            UsuarioId = usuario.Id,
            CategoriaId = categoria.Id
        });

        Assert.True(await categoriaRepo.PossuiTarefasAsync(categoria.Id));
    }
}
