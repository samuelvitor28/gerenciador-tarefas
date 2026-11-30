using System.Text.RegularExpressions;
using GerenciadorTarefas.Api.DTOs.Usuarios;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Repositories;
using GerenciadorTarefas.Api.Services.Exceptions;

namespace GerenciadorTarefas.Api.Services;

public class UsuarioService : IUsuarioService
{
    private const int TamanhoMinimoNome = 3;
    private const int TamanhoMaximoNome = 100;
    private const int TamanhoMaximoEmail = 150;

    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<IEnumerable<UsuarioResponseDto>> ListarTodosAsync()
    {
        var usuarios = await _usuarioRepository.ObterTodosAsync();
        return usuarios.Select(MapearParaDto);
    }

    public async Task<UsuarioResponseDto> ObterPorIdAsync(int id)
    {
        ValidarId(id);

        var usuario = await _usuarioRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Usuário com ID {id} não encontrado.");

        return MapearParaDto(usuario);
    }

    public async Task<UsuarioResponseDto> CriarAsync(CriarUsuarioDto dto)
    {
        if (dto is null)
            throw new ValidacaoException("Os dados do usuário são obrigatórios.");

        ValidarDadosUsuario(dto.Nome, dto.Email);

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var usuarioExistente = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);
        if (usuarioExistente is not null)
            throw new ConflitoException("Já existe um usuário cadastrado com o e-mail informado.");

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = emailNormalizado,
            DataCriacao = DateTime.Now
        };

        var usuarioCriado = await _usuarioRepository.AdicionarAsync(usuario);
        return MapearParaDto(usuarioCriado);
    }

    public async Task<UsuarioResponseDto> AtualizarAsync(int id, AtualizarUsuarioDto dto)
    {
        ValidarId(id);

        if (dto is null)
            throw new ValidacaoException("Os dados do usuário são obrigatórios.");

        ValidarDadosUsuario(dto.Nome, dto.Email);

        var usuario = await _usuarioRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Usuário com ID {id} não encontrado.");

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var usuarioComMesmoEmail = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);
        if (usuarioComMesmoEmail is not null && usuarioComMesmoEmail.Id != id)
            throw new ConflitoException("Já existe outro usuário cadastrado com o e-mail informado.");

        usuario.Nome = dto.Nome.Trim();
        usuario.Email = emailNormalizado;

        await _usuarioRepository.AtualizarAsync(usuario);
        return MapearParaDto(usuario);
    }

    public async Task ExcluirAsync(int id)
    {
        ValidarId(id);

        var usuario = await _usuarioRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Usuário com ID {id} não encontrado.");

        var possuiTarefas = await _usuarioRepository.PossuiTarefasAsync(id);
        if (possuiTarefas)
            throw new ConflitoException("Não é possível excluir o usuário pois existem tarefas associadas a ele.");

        await _usuarioRepository.RemoverAsync(usuario);
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ValidacaoException("O ID do usuário deve ser maior que zero.");
    }

    private static void ValidarDadosUsuario(string? nome, string? email)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(nome))
        {
            erros.Add("O nome do usuário é obrigatório.");
        }
        else
        {
            var nomeLimpo = nome.Trim();
            if (nomeLimpo.Length < TamanhoMinimoNome || nomeLimpo.Length > TamanhoMaximoNome)
                erros.Add($"O nome do usuário deve ter entre {TamanhoMinimoNome} e {TamanhoMaximoNome} caracteres.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            erros.Add("O e-mail do usuário é obrigatório.");
        }
        else
        {
            var emailLimpo = email.Trim();
            if (emailLimpo.Length > TamanhoMaximoEmail)
                erros.Add($"O e-mail do usuário deve ter no máximo {TamanhoMaximoEmail} caracteres.");
            else if (!EmailRegex.IsMatch(emailLimpo))
                erros.Add("O e-mail informado possui formato inválido.");
        }

        if (erros.Count > 0)
            throw new ValidacaoException(erros[0], erros);
    }

    private static UsuarioResponseDto MapearParaDto(Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            DataCriacao = usuario.DataCriacao
        };
    }
}
