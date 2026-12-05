using MusicApi.Models;

namespace MusicApi.Serivces;

public static class ArtistService
{
    static List<Artist> Artists { get; }
    
    static int nextId = 3;

    static ArtistService()
    {
        Artists = new List<Artist>
        {
            new Artist { Id = 1, Firstname = "Michael", Lastname = "Jackson", DateOfBirth = "1958-08-29" },
            new Artist { Id = 2, Firstname = "Taylor", Lastname = "Swift", DateOfBirth = "1989-09-13" }
        };
    }

    public static List<Artist> GetAll() => Artists;

    public static Artist? Get(int id) => Artists.FirstOrDefault(artist => artist.Id == id);

    public static void Add(Artist artist)
    {
        artist.Id = nextId++;
        Artists.Add(artist);
    }

    public static void Delete(int id)
    {
        var artist = Get(id);

        if(artist is null) return;

        Artists.Remove(artist);
    }

    public static void Update(Artist artist)
    {
        var index = Artists.FindIndex(a => a.Id == artist.Id);

        if(index == -1) return;

        Artists[index] = artist;
    }
}