using GerenciadorTarefas.Api.Data;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefas.Api.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _context;

    public TarefaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tarefa>> ObterTodasAsync()
    {
        return await ConsultaBaseSemRastreamento()
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<Tarefa?> ObterPorIdAsync(int id)
    {
        return await _context.Tarefas
            .Include(t => t.Usuario)
            .Include(t => t.Categoria)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Tarefa>> ObterPorStatusAsync(StatusTarefa status)
    {
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.Status == status)
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarefa>> ObterPorPrioridadeAsync(PrioridadeTarefa prioridade)
    {
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.Prioridade == prioridade)
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarefa>> ObterPorCategoriaAsync(int categoriaId)
    {
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.CategoriaId == categoriaId)
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarefa>> ObterPorUsuarioAsync(int usuarioId)
    {
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.UsuarioId == usuarioId)
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarefa>> BuscarPorTituloAsync(string titulo)
    {
        var termo = titulo.Trim().ToLower();
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.Titulo.ToLower().Contains(termo))
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tarefa>> ObterAtrasadasAsync(DateTime dataReferencia)
    {
        var inicioDiaReferencia = dataReferencia.Date;
        return await ConsultaBaseSemRastreamento()
            .Where(t => t.Status != StatusTarefa.Concluida
                && t.Status != StatusTarefa.Cancelada
                && t.DataVencimento < inicioDiaReferencia)
            .OrderBy(t => t.DataVencimento)
            .ToListAsync();
    }

    public async Task<Tarefa> AdicionarAsync(Tarefa tarefa)
    {
        await _context.Tarefas.AddAsync(tarefa);
        await _context.SaveChangesAsync();
        return tarefa;
    }

    public async Task AtualizarAsync(Tarefa tarefa)
    {
        _context.Tarefas.Update(tarefa);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Tarefa tarefa)
    {
        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();
    }

    private IQueryable<Tarefa> ConsultaBaseSemRastreamento()
    {
        return _context.Tarefas
            .AsNoTracking()
            .Include(t => t.Usuario)
            .Include(t => t.Categoria);
    }
}
