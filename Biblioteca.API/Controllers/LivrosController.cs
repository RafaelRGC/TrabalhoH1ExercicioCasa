using Biblioteca.Application.DTOs;
using Biblioteca.Application.Exceptions;
using Biblioteca.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers;

[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public sealed class LivrosController(ILivroService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<LivroResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<LivroResponseDto>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<LivroResponseDto> ObterPorId(int id)
    {
        try { return Ok(service.ObterPorId(id)); }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivroResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<LivroResponseDto> Cadastrar([FromBody] LivroRequestDto request)
    {
        try
        {
            var criado = service.Cadastrar(request);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (ConflictException ex) { return Conflict(new { mensagem = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, [FromBody] LivroRequestDto request)
    {
        try
        {
            service.Atualizar(id, request);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        catch (ConflictException ex) { return Conflict(new { mensagem = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        try
        {
            service.Excluir(id);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
    }
}
