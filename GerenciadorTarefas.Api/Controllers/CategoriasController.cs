using GerenciadorTarefas.Api.DTOs;
using GerenciadorTarefas.Api.DTOs.Categorias;
using GerenciadorTarefas.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoriaResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> ListarTodas()
    {
        var categorias = await _categoriaService.ListarTodasAsync();
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponseDto>> ObterPorId(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        return Ok(categoria);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaResponseDto>> Criar([FromBody] CriarCategoriaDto dto)
    {
        var categoriaCriada = await _categoriaService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = categoriaCriada.Id }, categoriaCriada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaResponseDto>> Atualizar(int id, [FromBody] AtualizarCategoriaDto dto)
    {
        var categoriaAtualizada = await _categoriaService.AtualizarAsync(id, dto);
        return Ok(categoriaAtualizada);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _categoriaService.ExcluirAsync(id);
        return NoContent();
    }
}
