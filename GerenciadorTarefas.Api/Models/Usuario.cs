namespace GerenciadorTarefas.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }

    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
