namespace MusicApi.Models;

public class Artist
{
    public int Id { get; set; }
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
    public string? DateOfBirth { get; set; }

    public ICollection<Song>? Songs { get; set; }
}