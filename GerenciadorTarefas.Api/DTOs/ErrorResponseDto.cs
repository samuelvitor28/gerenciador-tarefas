namespace GerenciadorTarefas.Api.DTOs;

public class ErrorResponseDto
{
    public int StatusCode { get; set; }
    public string Erro { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public List<string>? Detalhes { get; set; }
}
