using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController(IJogoService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<Jogo>> GetAll() => Ok(service.GetAll());

    [HttpGet("ativos")]
    public ActionResult<IReadOnlyList<Jogo>> GetAtivos() => Ok(service.GetAtivos());

    [HttpGet("genero/{genero}")]
    public ActionResult<IReadOnlyList<Jogo>> GetByGenero(string genero) => Ok(service.GetByGenero(genero));

    [HttpGet("{id:int}")]
    public ActionResult<Jogo> GetById(int id) => service.GetById(id) is { } jogo ? Ok(jogo) : NotFound();

    [HttpPost]
    public ActionResult<Jogo> Add([FromBody] Jogo jogo)
    {
        try
        {
            jogo.Id = service.Add(jogo);
            return CreatedAtAction(nameof(GetById), new { id = jogo.Id }, jogo);
        }
        catch (InvalidOperationException ex) { return Conflict(new { mensagem = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Jogo jogo)
    {
        try { return service.Update(id, jogo) ? NoContent() : NotFound(); }
        catch (InvalidOperationException ex) { return Conflict(new { mensagem = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
}
