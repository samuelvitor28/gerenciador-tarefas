using GerenciadorTarefas.Api.Data;
using GerenciadorTarefas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefas.Api.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> ObterTodasAsync()
    {
        return await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        return await _context.Categorias
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Categoria?> ObterPorNomeAsync(string nome)
    {
        var nomeNormalizado = nome.Trim().ToLower();
        return await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Nome.ToLower() == nomeNormalizado);
    }

    public async Task<bool> PossuiTarefasAsync(int categoriaId)
    {
        return await _context.Tarefas
            .AsNoTracking()
            .AnyAsync(t => t.CategoriaId == categoriaId);
    }

    public async Task<Categoria> AdicionarAsync(Categoria categoria)
    {
        await _context.Categorias.AddAsync(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task AtualizarAsync(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}
