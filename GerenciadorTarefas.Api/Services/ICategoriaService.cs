using GerenciadorTarefas.Api.DTOs.Categorias;

namespace GerenciadorTarefas.Api.Services;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> ListarTodasAsync();
    Task<CategoriaResponseDto> ObterPorIdAsync(int id);
    Task<CategoriaResponseDto> CriarAsync(CriarCategoriaDto dto);
    Task<CategoriaResponseDto> AtualizarAsync(int id, AtualizarCategoriaDto dto);
    Task ExcluirAsync(int id);
}
