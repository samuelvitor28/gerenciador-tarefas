using GerenciadorTarefas.Api.DTOs.Tarefas;
using GerenciadorTarefas.Api.Enums;

namespace GerenciadorTarefas.Api.Services;

public interface ITarefaService
{
    Task<IEnumerable<TarefaResponseDto>> ListarTodasAsync();
    Task<TarefaResponseDto> ObterPorIdAsync(int id);
    Task<TarefaResponseDto> CriarAsync(CriarTarefaDto dto);
    Task<TarefaResponseDto> AtualizarAsync(int id, AtualizarTarefaDto dto);
    Task ExcluirAsync(int id);
    Task<TarefaResponseDto> AlterarStatusAsync(int id, AlterarStatusTarefaDto dto);
    Task<TarefaResponseDto> AlterarPrioridadeAsync(int id, AlterarPrioridadeTarefaDto dto);
    Task<IEnumerable<TarefaResponseDto>> FiltrarPorStatusAsync(StatusTarefa status);
    Task<IEnumerable<TarefaResponseDto>> FiltrarPorPrioridadeAsync(PrioridadeTarefa prioridade);
    Task<IEnumerable<TarefaResponseDto>> FiltrarPorCategoriaAsync(int categoriaId);
    Task<IEnumerable<TarefaResponseDto>> FiltrarPorUsuarioAsync(int usuarioId);
    Task<IEnumerable<TarefaResponseDto>> BuscarPorTituloAsync(string titulo);
    Task<IEnumerable<TarefaResponseDto>> ListarAtrasadasAsync();
    Task<IEnumerable<TarefaResponseDto>> ListarConcluidasAsync();
}
