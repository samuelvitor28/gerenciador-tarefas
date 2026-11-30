using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;

namespace GerenciadorTarefas.Api.Repositories;

public interface ITarefaRepository
{
    Task<IEnumerable<Tarefa>> ObterTodasAsync();
    Task<Tarefa?> ObterPorIdAsync(int id);
    Task<IEnumerable<Tarefa>> ObterPorStatusAsync(StatusTarefa status);
    Task<IEnumerable<Tarefa>> ObterPorPrioridadeAsync(PrioridadeTarefa prioridade);
    Task<IEnumerable<Tarefa>> ObterPorCategoriaAsync(int categoriaId);
    Task<IEnumerable<Tarefa>> ObterPorUsuarioAsync(int usuarioId);
    Task<IEnumerable<Tarefa>> BuscarPorTituloAsync(string titulo);
    Task<IEnumerable<Tarefa>> ObterAtrasadasAsync(DateTime dataReferencia);
    Task<Tarefa> AdicionarAsync(Tarefa tarefa);
    Task AtualizarAsync(Tarefa tarefa);
    Task RemoverAsync(Tarefa tarefa);
}
