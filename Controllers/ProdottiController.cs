using MiaApi.DTOs;
using MiaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProdottiController : ControllerBase
{
    private readonly IProdottoService _prodottoService;

    public ProdottiController(IProdottoService prodottoService)
    {
        _prodottoService = prodottoService;
    }

    // GET api/prodotti
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ProdottoDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1)
            return BadRequest("page e pageSize devono essere maggiori di zero.");

        return await _prodottoService.GetAllAsync(page, pageSize);
    }

    // GET api/prodotti/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ProdottoDto>> GetById(int id)
    {
        return await _prodottoService.GetByIdAsync(id);
    }

    // POST api/prodotti
    [HttpPost]
    public async Task<ActionResult<ProdottoDto>> Create(CreaProdottoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
            var risposta = await _prodottoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = risposta.Id }, risposta);
    }

    // PUT api/prodotti/1
    [HttpPut("{id}")]
    public async Task<ActionResult<ProdottoDto>> Update(int id, AggiornaProdottoDto aggiornato)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
            var risposta = await _prodottoService.UpdateAsync(id, aggiornato);
            return Ok(risposta);
    }

    // DELETE api/prodotti/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _prodottoService.DeleteAsync(id);
        return NoContent();
    }
}