using GerenciadorTarefas.Api.Models;

namespace GerenciadorTarefas.Api.Repositories;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> ObterTodasAsync();
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<Categoria?> ObterPorNomeAsync(string nome);
    Task<bool> PossuiTarefasAsync(int categoriaId);
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task AtualizarAsync(Categoria categoria);
    Task RemoverAsync(Categoria categoria);
}
