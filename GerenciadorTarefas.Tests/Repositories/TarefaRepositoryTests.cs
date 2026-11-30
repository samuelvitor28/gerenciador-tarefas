using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;

namespace GerenciadorTarefas.Tests.Repositories;

public class TarefaRepositoryTests
{
    [Fact]
    public async Task CrudEFiltros_DevemRetornarDadosCorretos()
    {
        using var db = new SqliteTestDb();
        var usuarioRepo = new UsuarioRepository(db.Context);
        var categoriaRepo = new CategoriaRepository(db.Context);
        var tarefaRepo = new TarefaRepository(db.Context);

        var usuario = await usuarioRepo.AdicionarAsync(new Usuario { Nome = "Ana", Email = "ana@email.com", DataCriacao = DateTime.Now });
        var categoria = await categoriaRepo.AdicionarAsync(new Categoria { Nome = "Estudos", Descricao = "PUC" });

        var hoje = DateTime.Today;

        var atrasada = await tarefaRepo.AdicionarAsync(new Tarefa
        {
            Titulo = "Entrega Trabalho 1",
            Descricao = "Relatório antigo",
            DataCriacao = hoje.AddDays(-10),
            DataVencimento = hoje.AddDays(-2),
            Status = StatusTarefa.Pendente,
            Prioridade = PrioridadeTarefa.Alta,
            UsuarioId = usuario.Id,
            CategoriaId = categoria.Id
        });

        var emAndamento = await tarefaRepo.AdicionarAsync(new Tarefa
        {
            Titulo = "Implementar Testes",
            Descricao = "Cobrir 70 por cento",
            DataCriacao = hoje.AddDays(-1),
            DataVencimento = hoje.AddDays(3),
            Status = StatusTarefa.EmAndamento,
            Prioridade = PrioridadeTarefa.Urgente,
            UsuarioId = usuario.Id,
            CategoriaId = categoria.Id
        });

        var concluida = await tarefaRepo.AdicionarAsync(new Tarefa
        {
            Titulo = "Configurar Ambiente",
            Descricao = "Instalar SDK",
            DataCriacao = hoje.AddDays(-5),
            DataVencimento = hoje.AddDays(-1),
            Status = StatusTarefa.Concluida,
            Prioridade = PrioridadeTarefa.Baixa,
            UsuarioId = usuario.Id,
            CategoriaId = categoria.Id
        });

        Assert.Equal(3, (await tarefaRepo.ObterTodasAsync()).Count());

        var obtida = await tarefaRepo.ObterPorIdAsync(atrasada.Id);
        Assert.NotNull(obtida);
        Assert.NotNull(obtida.Usuario);
        Assert.NotNull(obtida.Categoria);

        Assert.Single(await tarefaRepo.ObterPorStatusAsync(StatusTarefa.EmAndamento));
        Assert.Single(await tarefaRepo.ObterPorPrioridadeAsync(PrioridadeTarefa.Urgente));
        Assert.Equal(3, (await tarefaRepo.ObterPorCategoriaAsync(categoria.Id)).Count());
        Assert.Equal(3, (await tarefaRepo.ObterPorUsuarioAsync(usuario.Id)).Count());
        Assert.Single(await tarefaRepo.BuscarPorTituloAsync("testes"));

        var listaAtrasadas = (await tarefaRepo.ObterAtrasadasAsync(hoje)).ToList();
        Assert.Single(listaAtrasadas);
        Assert.Equal(atrasada.Id, listaAtrasadas[0].Id);

        obtida.Titulo = "Entrega Trabalho 1 Atualizada";
        await tarefaRepo.AtualizarAsync(obtida);
        Assert.Equal("Entrega Trabalho 1 Atualizada", (await tarefaRepo.ObterPorIdAsync(atrasada.Id))?.Titulo);

        await tarefaRepo.RemoverAsync(obtida);
        Assert.Equal(2, (await tarefaRepo.ObterTodasAsync()).Count());
        Assert.NotNull(emAndamento);
        Assert.NotNull(concluida);
    }
}
