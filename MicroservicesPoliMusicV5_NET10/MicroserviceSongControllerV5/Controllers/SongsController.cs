using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST del microservicio de canciones: /api/Songs
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SongsController(ISongService songService) : ControllerBase
{
    // El servicio llega por constructor gracias a AddScoped<ISongService, SongService>()

    // GET api/Songs -> 200 con la lista de canciones
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetAll() =>
        Ok(await songService.GetAllAsync());

    // GET api/Songs/5 -> 200 o 404
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        var song = await songService.GetByIdAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    // POST api/Songs -> 201 Created (las validaciones de [ApiController] devuelven 400 automáticamente)
    [HttpPost]
    public async Task<ActionResult<Song>> Create(Song song)
    {
        var created = await songService.CreateAsync(song);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/Songs/5 -> 204 o 404
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Song song) =>
        await songService.UpdateAsync(id, song) ? NoContent() : NotFound();

    // DELETE api/Songs/5 -> 204 o 404
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await songService.DeleteAsync(id) ? NoContent() : NotFound();
}
