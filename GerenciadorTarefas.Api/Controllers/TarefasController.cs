using GerenciadorTarefas.Api.DTOs;
using GerenciadorTarefas.Api.DTOs.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _tarefaService;

    public TarefasController(ITarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> ListarTodas()
    {
        var tarefas = await _tarefaService.ListarTodasAsync();
        return Ok(tarefas);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponseDto>> ObterPorId(int id)
    {
        var tarefa = await _tarefaService.ObterPorIdAsync(id);
        return Ok(tarefa);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponseDto>> Criar([FromBody] CriarTarefaDto dto)
    {
        var tarefaCriada = await _tarefaService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = tarefaCriada.Id }, tarefaCriada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TarefaResponseDto>> Atualizar(int id, [FromBody] AtualizarTarefaDto dto)
    {
        var tarefaAtualizada = await _tarefaService.AtualizarAsync(id, dto);
        return Ok(tarefaAtualizada);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _tarefaService.ExcluirAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TarefaResponseDto>> AlterarStatus(int id, [FromBody] AlterarStatusTarefaDto dto)
    {
        var tarefaAtualizada = await _tarefaService.AlterarStatusAsync(id, dto);
        return Ok(tarefaAtualizada);
    }

    [HttpPatch("{id:int}/prioridade")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TarefaResponseDto>> AlterarPrioridade(int id, [FromBody] AlterarPrioridadeTarefaDto dto)
    {
        var tarefaAtualizada = await _tarefaService.AlterarPrioridadeAsync(id, dto);
        return Ok(tarefaAtualizada);
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> FiltrarPorStatus(StatusTarefa status)
    {
        var tarefas = await _tarefaService.FiltrarPorStatusAsync(status);
        return Ok(tarefas);
    }

    [HttpGet("prioridade/{prioridade}")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> FiltrarPorPrioridade(PrioridadeTarefa prioridade)
    {
        var tarefas = await _tarefaService.FiltrarPorPrioridadeAsync(prioridade);
        return Ok(tarefas);
    }

    [HttpGet("categoria/{categoriaId:int}")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> FiltrarPorCategoria(int categoriaId)
    {
        var tarefas = await _tarefaService.FiltrarPorCategoriaAsync(categoriaId);
        return Ok(tarefas);
    }

    [HttpGet("usuario/{usuarioId:int}")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> FiltrarPorUsuario(int usuarioId)
    {
        var tarefas = await _tarefaService.FiltrarPorUsuarioAsync(usuarioId);
        return Ok(tarefas);
    }

    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> BuscarPorTitulo([FromQuery] string titulo = "")
    {
        var tarefas = await _tarefaService.BuscarPorTituloAsync(titulo);
        return Ok(tarefas);
    }

    [HttpGet("atrasadas")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> ListarAtrasadas()
    {
        var tarefas = await _tarefaService.ListarAtrasadasAsync();
        return Ok(tarefas);
    }

    [HttpGet("concluidas")]
    [ProducesResponseType(typeof(IEnumerable<TarefaResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TarefaResponseDto>>> ListarConcluidas()
    {
        var tarefas = await _tarefaService.ListarConcluidasAsync();
        return Ok(tarefas);
    }
}
