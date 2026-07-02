using Microsoft.AspNetCore.Mvc;
using MoviesCrud.Api.Dtos;
using MoviesCrud.Api.Services;

namespace MoviesCrud.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DirectorsController : ControllerBase
{
    private readonly IDirectorService _directorService;

    public DirectorsController(IDirectorService directorService)
    {
        _directorService = directorService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DirectorDto>>> GetAll()
    {
        return Ok(await _directorService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DirectorDto>> GetById(int id)
    {
        var director = await _directorService.GetByIdAsync(id);
        return director is null ? NotFound() : Ok(director);
    }

    [HttpPost]
    public async Task<ActionResult<DirectorDto>> Create(DirectorInputDto input)
    {
        var created = await _directorService.CreateAsync(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DirectorDto>> Update(int id, DirectorInputDto input)
    {
        var updated = await _directorService.UpdateAsync(id, input);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _directorService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
