using Microsoft.EntityFrameworkCore;
using MediaShelfApp.Models;

namespace MediaShelfApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<MediaEntry> Entries => Set<MediaEntry>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Shelf>().HasData(
            new Shelf { Id = 1, Name = "Dark Fantasy & Manga" },
            new Shelf { Id = 2, Name = "Classic Games" },
            new Shelf { Id = 3, Name = "RPG & Horror Games" },
            new Shelf { Id = 4, Name = "Sci-Fi & Cyberpunk Manga" },
            new Shelf { Id = 5, Name = "Speculative & Philosophy Books" },
            new Shelf { Id = 6, Name = "Graphic Novels & Art Books" }
        );

        mb.Entity<MediaEntry>().HasData(
            new MediaEntry { Id = 1, Title = "Berserk", Year = 1989, Status = "Reading", Rating = 5, ShelfId = 1 },
            new MediaEntry { Id = 2, Title = "Blame!", Year = 1998, Status = "Completed", Rating = 5, ShelfId = 1 },
            new MediaEntry { Id = 3, Title = "Silent Hill 2", Year = 2001, Status = "Completed", Rating = 5, ShelfId = 2 }
        );
    }
}