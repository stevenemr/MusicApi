using Microsoft.EntityFrameworkCore;
using MusicApi.Models;

namespace MusicApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>().HasData(
            new Artist { Id = 1, Firstname = "Michael", Lastname = "Jackson", DateOfBirth = "1958-08-29" },
            new Artist { Id = 2, Firstname = "Taylor", Lastname = "Swift", DateOfBirth = "1989-09-13" }
        );

        modelBuilder.Entity<Song>().HasData(
            new Song { Id = 1, ArtistId = 1, Name = "Thriller", ReleaseDate = "1982-11-11" },
            new Song { Id = 2, ArtistId = 1, Name = "Man In the Mirror", ReleaseDate = "1988-01-16" },
            new Song { Id = 3, ArtistId = 2, Name = "Anti-Hero", ReleaseDate = "2022-10-21" }
        );
    }
}