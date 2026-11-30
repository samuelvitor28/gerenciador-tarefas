using GerenciadorTarefas.Api.Enums;

namespace GerenciadorTarefas.Api.DTOs.Tarefas;

public class TarefaResponseDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime DataVencimento { get; set; }
    public StatusTarefa Status { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public bool EstaAtrasada { get; set; }
    public int UsuarioId { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string NomeCategoria { get; set; } = string.Empty;
}
