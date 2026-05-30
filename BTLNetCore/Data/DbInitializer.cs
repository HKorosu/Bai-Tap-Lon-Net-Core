using BTLNetCore.Models;

namespace BTLNetCore.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        // Ensure database created (migrations preferred)
        context.Database.EnsureCreated();

        if (context.Singers.Any() || context.Composers.Any() || context.Songs.Any())
        {
            return; // already seeded
        }

        var singers = new List<Singer>
        {
            new Singer { Name = "Singer A", Biography = "<p>Bio A</p>", ImageUrl = "" },
            new Singer { Name = "Singer B", Biography = "<p>Bio B</p>", ImageUrl = "" },
            new Singer { Name = "Singer C", Biography = "<p>Bio C</p>", ImageUrl = "" },
            new Singer { Name = "Singer D", Biography = "<p>Bio D</p>", ImageUrl = "" },
            new Singer { Name = "Singer E", Biography = "<p>Bio E</p>", ImageUrl = "" }
        };
        context.Singers.AddRange(singers);
        context.SaveChanges();

        var composers = new List<Composer>
        {
            new Composer { Name = "Composer A", Biography = "<p>Bio A</p>", ImageUrl = "" },
            new Composer { Name = "Composer B", Biography = "<p>Bio B</p>", ImageUrl = "" },
            new Composer { Name = "Composer C", Biography = "<p>Bio C</p>", ImageUrl = "" },
            new Composer { Name = "Composer D", Biography = "<p>Bio D</p>", ImageUrl = "" },
            new Composer { Name = "Composer E", Biography = "<p>Bio E</p>", ImageUrl = "" }
        };
        context.Composers.AddRange(composers);
        context.SaveChanges();

        var rnd = new Random();
        var songs = new List<Song>();
        for (int i = 1; i <= 50; i++)
        {
            var s = new Song
            {
                Title = $"Song {i}",
                Lyrics = $"<p>Lyrics of song {i}...</p>",
                ThumbnailURL = "",
                MP3Link = "",
                ReleaseDate = DateTime.UtcNow.AddDays(-i),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                SingerId = singers[rnd.Next(singers.Count)].Id,
                ComposerId = composers[rnd.Next(composers.Count)].Id,
                Status = 1
            };
            songs.Add(s);
        }
        context.Songs.AddRange(songs);
        context.SaveChanges();
    }
}