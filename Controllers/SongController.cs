using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Models;
using MusicApi.Data;

namespace MusicApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SongController : ControllerBase
{
    private readonly AppDbContext _db; // Private values have a `_` before them

    public SongController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Song>>> GetAll() =>
        await _db.Songs.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Song>> Get(int id)
    {
        var song = await _db.Songs.FindAsync(id);

        if (song is null) return NotFound();

        return song;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Song song)
    {
        _db.Songs.Add(song);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = song.Id }, song);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Song song)
    {
        if (id != song.Id) return BadRequest();

        var existing = await _db.Songs.FindAsync(id);
        if (existing is null) return NotFound();

        _db.Entry(existing).CurrentValues.SetValues(song);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _db.Songs.FindAsync(id);
        if (song is null) return NotFound();

        _db.Songs.Remove(song);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}