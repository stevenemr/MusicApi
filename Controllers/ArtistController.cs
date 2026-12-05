using Microsoft.AspNetCore.Mvc;
using MusicApi.Models;
using MusicApi.Serivces;

namespace MusicApi.Controllers;

[ApiController]
[Route("[controller]")] // ArtistController -> artist
public class ArtistController : ControllerBase
{
    public ArtistController()
    {}

    // GET all action
    [HttpGet] // Only reacts on HTTP GET
    public ActionResult<List<Artist>> GetAll() => ArtistService.GetAll();

    // GET by Id action
    [HttpGet("{id}")] // Only reacts on HTTP GET, with a given id of an artist
    public ActionResult<Artist> Get(int id)
    {
        var artist = ArtistService.Get(id);

        if(artist is null) return NotFound(); // Returns a 404, artist does not exist

        return artist;
    }

    // POST action
    [HttpPost]
    public IActionResult Create(Artist artist)
    {
        ArtistService.Add(artist);
        return CreatedAtAction(nameof(Get), new { id = artist.Id }, artist);
    }

    // PUT action
    [HttpPost("{id}")]
    public IActionResult Update(int id, Artist artist)
    {
        if (id != artist.Id) return BadRequest();

        var existingArtist = ArtistService.Get(id);
        if(existingArtist is null) return NotFound();

        ArtistService.Update(artist);

        return NoContent();
    }

    // DELETE action
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var artist = ArtistService.Get(id);

        if (artist is null) return NotFound();

        ArtistService.Delete(id);

        return NoContent();
    }
}