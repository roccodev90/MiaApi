using MiaApi.DTOs;
using MiaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategorieController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategorieController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    // GET api/prodotti
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> GetAll()
    {
        return await _categoriaService.GetAllAsync();
    }

    // GET api/prodotti/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var prodotto = await _categoriaService.GetByIdAsync(id);
        if (prodotto is null)
            return NotFound();
        return prodotto;
    }

    // POST api/categorie
    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Create(CreaCategoriaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var risposta = await _categoriaService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = risposta.Id }, risposta);
    }

    // DELETE api/categoria/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _categoriaService.DeleteAsync(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            if (ex.Message == "nessuna categoria è stata trovata")
                return NotFound();
            return BadRequest(ex.Message);
        }
    }
}