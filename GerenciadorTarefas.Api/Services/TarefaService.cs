using GerenciadorTarefas.Api.DTOs.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services.Exceptions;

namespace GerenciadorTarefas.Api.Services;

public class TarefaService : ITarefaService
{
    private const int TamanhoMinimoTitulo = 3;
    private const int TamanhoMaximoTitulo = 150;
    private const int TamanhoMinimoDescricao = 5;
    private const int TamanhoMaximoDescricao = 500;

    private static readonly Dictionary<StatusTarefa, StatusTarefa[]> TransicoesPermitidas = new()
    {
        [StatusTarefa.Pendente] = [StatusTarefa.EmAndamento, StatusTarefa.Cancelada],
        [StatusTarefa.EmAndamento] = [StatusTarefa.Pendente, StatusTarefa.Concluida, StatusTarefa.Cancelada],
        [StatusTarefa.Concluida] = [],
        [StatusTarefa.Cancelada] = []
    };

    private readonly ITarefaRepository _tarefaRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public TarefaService(
        ITarefaRepository tarefaRepository,
        IUsuarioRepository usuarioRepository,
        ICategoriaRepository categoriaRepository)
    {
        _tarefaRepository = tarefaRepository;
        _usuarioRepository = usuarioRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<TarefaResponseDto>> ListarTodasAsync()
    {
        var tarefas = await _tarefaRepository.ObterTodasAsync();
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<TarefaResponseDto> ObterPorIdAsync(int id)
    {
        ValidarId(id, "tarefa");

        var tarefa = await _tarefaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Tarefa com ID {id} não encontrada.");

        return MapearParaDto(tarefa);
    }

    public async Task<TarefaResponseDto> CriarAsync(CriarTarefaDto dto)
    {
        if (dto is null)
            throw new ValidacaoException("Os dados da tarefa são obrigatórios.");

        ValidarDadosComuns(dto.Titulo, dto.Descricao, dto.Prioridade, dto.UsuarioId, dto.CategoriaId);
        ValidarDataVencimentoCadastro(dto.DataVencimento);

        var usuario = await _usuarioRepository.ObterPorIdAsync(dto.UsuarioId)
            ?? throw new NaoEncontradoException($"Usuário com ID {dto.UsuarioId} não encontrado.");

        var categoria = await _categoriaRepository.ObterPorIdAsync(dto.CategoriaId)
            ?? throw new NaoEncontradoException($"Categoria com ID {dto.CategoriaId} não encontrada.");

        var tarefa = new Tarefa
        {
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao.Trim(),
            DataCriacao = DateTime.Now,
            DataVencimento = dto.DataVencimento,
            Status = StatusTarefa.Pendente,
            Prioridade = dto.Prioridade,
            UsuarioId = dto.UsuarioId,
            CategoriaId = dto.CategoriaId
        };

        var tarefaCriada = await _tarefaRepository.AdicionarAsync(tarefa);
        return MapearParaDto(tarefaCriada, usuario.Nome, categoria.Nome);
    }

    public async Task<TarefaResponseDto> AtualizarAsync(int id, AtualizarTarefaDto dto)
    {
        ValidarId(id, "tarefa");

        if (dto is null)
            throw new ValidacaoException("Os dados da tarefa são obrigatórios.");

        ValidarDadosComuns(dto.Titulo, dto.Descricao, dto.Prioridade, dto.UsuarioId, dto.CategoriaId);

        var tarefa = await _tarefaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Tarefa com ID {id} não encontrada.");

        if (tarefa.Status is StatusTarefa.Concluida or StatusTarefa.Cancelada)
            throw new ConflitoException("Não é possível atualizar uma tarefa que já foi concluída ou cancelada.");

        ValidarDataVencimentoAtualizacao(dto.DataVencimento, tarefa.DataCriacao);

        var usuario = await _usuarioRepository.ObterPorIdAsync(dto.UsuarioId)
            ?? throw new NaoEncontradoException($"Usuário com ID {dto.UsuarioId} não encontrado.");

        var categoria = await _categoriaRepository.ObterPorIdAsync(dto.CategoriaId)
            ?? throw new NaoEncontradoException($"Categoria com ID {dto.CategoriaId} não encontrada.");

        tarefa.Titulo = dto.Titulo.Trim();
        tarefa.Descricao = dto.Descricao.Trim();
        tarefa.DataVencimento = dto.DataVencimento;
        tarefa.Prioridade = dto.Prioridade;
        tarefa.UsuarioId = dto.UsuarioId;
        tarefa.CategoriaId = dto.CategoriaId;

        await _tarefaRepository.AtualizarAsync(tarefa);
        return MapearParaDto(tarefa, usuario.Nome, categoria.Nome);
    }

    public async Task ExcluirAsync(int id)
    {
        ValidarId(id, "tarefa");

        var tarefa = await _tarefaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Tarefa com ID {id} não encontrada.");

        await _tarefaRepository.RemoverAsync(tarefa);
    }

    public async Task<TarefaResponseDto> AlterarStatusAsync(int id, AlterarStatusTarefaDto dto)
    {
        ValidarId(id, "tarefa");

        if (dto is null)
            throw new ValidacaoException("O novo status da tarefa é obrigatório.");

        ValidarStatus(dto.Status);

        var tarefa = await _tarefaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Tarefa com ID {id} não encontrada.");

        if (tarefa.Status == dto.Status)
            throw new ConflitoException($"A tarefa já se encontra no status '{dto.Status}'.");

        if (!TransicaoStatusPermitida(tarefa.Status, dto.Status))
            throw new ConflitoException(
                $"Transição de status não permitida: não é possível alterar de '{tarefa.Status}' para '{dto.Status}'.");

        tarefa.Status = dto.Status;
        await _tarefaRepository.AtualizarAsync(tarefa);

        return MapearParaDto(tarefa);
    }

    public async Task<TarefaResponseDto> AlterarPrioridadeAsync(int id, AlterarPrioridadeTarefaDto dto)
    {
        ValidarId(id, "tarefa");

        if (dto is null)
            throw new ValidacaoException("A nova prioridade da tarefa é obrigatória.");

        ValidarPrioridade(dto.Prioridade);

        var tarefa = await _tarefaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Tarefa com ID {id} não encontrada.");

        if (tarefa.Status is StatusTarefa.Concluida or StatusTarefa.Cancelada)
            throw new ConflitoException("Não é possível alterar a prioridade de uma tarefa concluída ou cancelada.");

        tarefa.Prioridade = dto.Prioridade;
        await _tarefaRepository.AtualizarAsync(tarefa);

        return MapearParaDto(tarefa);
    }

    public async Task<IEnumerable<TarefaResponseDto>> FiltrarPorStatusAsync(StatusTarefa status)
    {
        ValidarStatus(status);

        var tarefas = await _tarefaRepository.ObterPorStatusAsync(status);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<IEnumerable<TarefaResponseDto>> FiltrarPorPrioridadeAsync(PrioridadeTarefa prioridade)
    {
        ValidarPrioridade(prioridade);

        var tarefas = await _tarefaRepository.ObterPorPrioridadeAsync(prioridade);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<IEnumerable<TarefaResponseDto>> FiltrarPorCategoriaAsync(int categoriaId)
    {
        ValidarId(categoriaId, "categoria");

        var categoria = await _categoriaRepository.ObterPorIdAsync(categoriaId);
        if (categoria is null)
            throw new NaoEncontradoException($"Categoria com ID {categoriaId} não encontrada.");

        var tarefas = await _tarefaRepository.ObterPorCategoriaAsync(categoriaId);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<IEnumerable<TarefaResponseDto>> FiltrarPorUsuarioAsync(int usuarioId)
    {
        ValidarId(usuarioId, "usuário");

        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
        if (usuario is null)
            throw new NaoEncontradoException($"Usuário com ID {usuarioId} não encontrado.");

        var tarefas = await _tarefaRepository.ObterPorUsuarioAsync(usuarioId);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<IEnumerable<TarefaResponseDto>> BuscarPorTituloAsync(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ValidacaoException("Informe um termo de busca para o título da tarefa.");

        var tarefas = await _tarefaRepository.BuscarPorTituloAsync(titulo);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public async Task<IEnumerable<TarefaResponseDto>> ListarAtrasadasAsync()
    {
        var dataAtual = DateTime.Today;
        var tarefas = await _tarefaRepository.ObterAtrasadasAsync(dataAtual);

        return tarefas
            .Where(t => EstaAtrasada(t, dataAtual))
            .Select(t => MapearParaDto(t, dataReferencia: dataAtual));
    }

    public async Task<IEnumerable<TarefaResponseDto>> ListarConcluidasAsync()
    {
        var tarefas = await _tarefaRepository.ObterPorStatusAsync(StatusTarefa.Concluida);
        return tarefas.Select(t => MapearParaDto(t));
    }

    public static bool EstaAtrasada(Tarefa tarefa, DateTime? dataReferencia = null)
    {
        if (tarefa.Status is StatusTarefa.Concluida or StatusTarefa.Cancelada)
            return false;

        var hoje = (dataReferencia ?? DateTime.Today).Date;
        return tarefa.DataVencimento.Date < hoje;
    }

    public static bool TransicaoStatusPermitida(StatusTarefa statusAtual, StatusTarefa novoStatus)
    {
        return TransicoesPermitidas.TryGetValue(statusAtual, out var permitidos)
            && permitidos.Contains(novoStatus);
    }

    private static void ValidarId(int id, string entidade)
    {
        if (id <= 0)
            throw new ValidacaoException($"O ID de {entidade} deve ser maior que zero.");
    }

    private static void ValidarStatus(StatusTarefa status)
    {
        if (!Enum.IsDefined(typeof(StatusTarefa), status))
            throw new ValidacaoException("O status informado é inválido.");
    }

    private static void ValidarPrioridade(PrioridadeTarefa prioridade)
    {
        if (!Enum.IsDefined(typeof(PrioridadeTarefa), prioridade))
            throw new ValidacaoException("A prioridade informada é inválida.");
    }

    private static void ValidarDadosComuns(
        string? titulo,
        string? descricao,
        PrioridadeTarefa prioridade,
        int usuarioId,
        int categoriaId)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(titulo))
        {
            erros.Add("O título da tarefa é obrigatório.");
        }
        else
        {
            var tituloLimpo = titulo.Trim();
            if (tituloLimpo.Length < TamanhoMinimoTitulo || tituloLimpo.Length > TamanhoMaximoTitulo)
                erros.Add($"O título da tarefa deve ter entre {TamanhoMinimoTitulo} e {TamanhoMaximoTitulo} caracteres.");
        }

        if (string.IsNullOrWhiteSpace(descricao))
        {
            erros.Add("A descrição da tarefa é obrigatória.");
        }
        else
        {
            var descricaoLimpa = descricao.Trim();
            if (descricaoLimpa.Length < TamanhoMinimoDescricao || descricaoLimpa.Length > TamanhoMaximoDescricao)
                erros.Add($"A descrição da tarefa deve ter entre {TamanhoMinimoDescricao} e {TamanhoMaximoDescricao} caracteres.");
        }

        if (!Enum.IsDefined(typeof(PrioridadeTarefa), prioridade))
            erros.Add("A prioridade informada é inválida.");

        if (usuarioId <= 0)
            erros.Add("O ID do usuário deve ser maior que zero.");

        if (categoriaId <= 0)
            erros.Add("O ID da categoria deve ser maior que zero.");

        if (erros.Count > 0)
            throw new ValidacaoException(erros[0], erros);
    }

    private static void ValidarDataVencimentoCadastro(DateTime dataVencimento)
    {
        if (dataVencimento == default)
            throw new ValidacaoException("A data de vencimento é obrigatória.");

        if (dataVencimento.Date < DateTime.Today)
            throw new ValidacaoException("A data de vencimento não pode ser anterior à data atual.");
    }

    private static void ValidarDataVencimentoAtualizacao(DateTime dataVencimento, DateTime dataCriacao)
    {
        if (dataVencimento == default)
            throw new ValidacaoException("A data de vencimento é obrigatória.");

        if (dataVencimento.Date < dataCriacao.Date)
            throw new ValidacaoException("A data de vencimento não pode ser anterior à data de criação da tarefa.");
    }

    private static TarefaResponseDto MapearParaDto(
        Tarefa tarefa,
        string? nomeUsuario = null,
        string? nomeCategoria = null,
        DateTime? dataReferencia = null)
    {
        return new TarefaResponseDto
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            DataCriacao = tarefa.DataCriacao,
            DataVencimento = tarefa.DataVencimento,
            Status = tarefa.Status,
            Prioridade = tarefa.Prioridade,
            EstaAtrasada = EstaAtrasada(tarefa, dataReferencia),
            UsuarioId = tarefa.UsuarioId,
            NomeUsuario = nomeUsuario ?? tarefa.Usuario?.Nome ?? string.Empty,
            CategoriaId = tarefa.CategoriaId,
            NomeCategoria = nomeCategoria ?? tarefa.Categoria?.Nome ?? string.Empty
        };
    }
}
