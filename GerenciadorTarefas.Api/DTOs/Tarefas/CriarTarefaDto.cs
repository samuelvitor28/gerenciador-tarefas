using GerenciadorTarefas.Api.Enums;

namespace GerenciadorTarefas.Api.DTOs.Tarefas;

public class CriarTarefaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public PrioridadeTarefa Prioridade { get; set; } = PrioridadeTarefa.Media;
    public int UsuarioId { get; set; }
    public int CategoriaId { get; set; }
}
