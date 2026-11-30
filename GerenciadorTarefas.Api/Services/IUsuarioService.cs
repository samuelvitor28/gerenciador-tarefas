using GerenciadorTarefas.Api.DTOs.Usuarios;

namespace GerenciadorTarefas.Api.Services;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioResponseDto>> ListarTodosAsync();
    Task<UsuarioResponseDto> ObterPorIdAsync(int id);
    Task<UsuarioResponseDto> CriarAsync(CriarUsuarioDto dto);
    Task<UsuarioResponseDto> AtualizarAsync(int id, AtualizarUsuarioDto dto);
    Task ExcluirAsync(int id);
}
