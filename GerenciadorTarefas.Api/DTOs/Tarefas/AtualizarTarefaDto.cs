using GerenciadorTarefas.Api.Enums;

namespace GerenciadorTarefas.Api.DTOs.Tarefas;

public class AtualizarTarefaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public int UsuarioId { get; set; }
    public int CategoriaId { get; set; }
}
