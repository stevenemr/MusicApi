using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Models;
using MusicApi.Data;

namespace MusicApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ArtistController : ControllerBase
{
    private readonly AppDbContext _db; // Private values have a `_` before them

    public ArtistController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Artist>>> GetAll() =>
        await _db.Artists.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Artist>> Get(int id)
    {
        var artist = await _db.Artists.FindAsync(id);

        if (artist is null) return NotFound();

        return artist;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Artist artist)
    {
        _db.Artists.Add(artist);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = artist.Id }, artist);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Artist artist)
    {
        if (id != artist.Id) return BadRequest();

        var existing = await _db.Artists.FindAsync(id);
        if (existing is null) return NotFound();

        _db.Entry(existing).CurrentValues.SetValues(artist);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var artist = await _db.Artists.FindAsync(id);
        if (artist is null) return NotFound();

        _db.Artists.Remove(artist);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}