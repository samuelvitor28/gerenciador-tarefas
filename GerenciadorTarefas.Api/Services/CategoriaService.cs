using GerenciadorTarefas.Api.DTOs.Categorias;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services.Exceptions;

namespace GerenciadorTarefas.Api.Services;

public class CategoriaService : ICategoriaService
{
    private const int TamanhoMinimoNome = 2;
    private const int TamanhoMaximoNome = 80;
    private const int TamanhoMaximoDescricao = 300;

    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> ListarTodasAsync()
    {
        var categorias = await _categoriaRepository.ObterTodasAsync();
        return categorias.Select(MapearParaDto);
    }

    public async Task<CategoriaResponseDto> ObterPorIdAsync(int id)
    {
        ValidarId(id);

        var categoria = await _categoriaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Categoria com ID {id} não encontrada.");

        return MapearParaDto(categoria);
    }

    public async Task<CategoriaResponseDto> CriarAsync(CriarCategoriaDto dto)
    {
        if (dto is null)
            throw new ValidacaoException("Os dados da categoria são obrigatórios.");

        ValidarDadosCategoria(dto.Nome, dto.Descricao);

        var nomeLimpo = dto.Nome.Trim();
        var categoriaExistente = await _categoriaRepository.ObterPorNomeAsync(nomeLimpo);
        if (categoriaExistente is not null)
            throw new ConflitoException("Já existe uma categoria cadastrada com o nome informado.");

        var categoria = new Categoria
        {
            Nome = nomeLimpo,
            Descricao = (dto.Descricao ?? string.Empty).Trim()
        };

        var categoriaCriada = await _categoriaRepository.AdicionarAsync(categoria);
        return MapearParaDto(categoriaCriada);
    }

    public async Task<CategoriaResponseDto> AtualizarAsync(int id, AtualizarCategoriaDto dto)
    {
        ValidarId(id);

        if (dto is null)
            throw new ValidacaoException("Os dados da categoria são obrigatórios.");

        ValidarDadosCategoria(dto.Nome, dto.Descricao);

        var categoria = await _categoriaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Categoria com ID {id} não encontrada.");

        var nomeLimpo = dto.Nome.Trim();
        var categoriaComMesmoNome = await _categoriaRepository.ObterPorNomeAsync(nomeLimpo);
        if (categoriaComMesmoNome is not null && categoriaComMesmoNome.Id != id)
            throw new ConflitoException("Já existe outra categoria cadastrada com o nome informado.");

        categoria.Nome = nomeLimpo;
        categoria.Descricao = (dto.Descricao ?? string.Empty).Trim();

        await _categoriaRepository.AtualizarAsync(categoria);
        return MapearParaDto(categoria);
    }

    public async Task ExcluirAsync(int id)
    {
        ValidarId(id);

        var categoria = await _categoriaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Categoria com ID {id} não encontrada.");

        var possuiTarefas = await _categoriaRepository.PossuiTarefasAsync(id);
        if (possuiTarefas)
            throw new ConflitoException("Não é possível excluir a categoria pois existem tarefas vinculadas a ela.");

        await _categoriaRepository.RemoverAsync(categoria);
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ValidacaoException("O ID da categoria deve ser maior que zero.");
    }

    private static void ValidarDadosCategoria(string? nome, string? descricao)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(nome))
        {
            erros.Add("O nome da categoria é obrigatório.");
        }
        else
        {
            var nomeLimpo = nome.Trim();
            if (nomeLimpo.Length < TamanhoMinimoNome || nomeLimpo.Length > TamanhoMaximoNome)
                erros.Add($"O nome da categoria deve ter entre {TamanhoMinimoNome} e {TamanhoMaximoNome} caracteres.");
        }

        if (!string.IsNullOrEmpty(descricao) && descricao.Trim().Length > TamanhoMaximoDescricao)
            erros.Add($"A descrição da categoria deve ter no máximo {TamanhoMaximoDescricao} caracteres.");

        if (erros.Count > 0)
            throw new ValidacaoException(erros[0], erros);
    }

    private static CategoriaResponseDto MapearParaDto(Categoria categoria)
    {
        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao
        };
    }
}
