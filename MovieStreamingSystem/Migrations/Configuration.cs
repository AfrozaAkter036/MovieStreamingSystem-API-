namespace MovieStreamingSystem.Migrations
{
    using MovieStreamingSystem.Models;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<MovieStreamingSystem.Models.MovieDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(MovieStreamingSystem.Models.MovieDbContext db)
        {
            var genres = new List<Genre>
{
    new Genre { Name = "Action" },
    new Genre { Name = "Drama" },
    new Genre { Name = "Comedy" },
    new Genre { Name = "Horror" }
};
            genres.ForEach(g => db.Genres.Add(g));
            db.SaveChanges();

            // Seed Movies
            var inception = new Movie
            {
                Title = "Inception",
                ReleaseDate = new DateTime(2010, 07, 16),
                IsHit = true,
                Budget = 160000000.00M,
                Poster = "inception.jpg",
                GenreId = genres[0].GenreId, // Action
                Comments = new List<Comment>
    {
        new Comment { UserName = "Alice", Text = "Mind-blowing visuals!" },
        new Comment { UserName = "Bob", Text = "One of the best sci-fi movies ever." }
    }
            };

            var joker = new Movie
            {
                Title = "Joker",
                ReleaseDate = new DateTime(2019, 10, 04),
                IsHit = true,
                Budget = 55000000.00M,
                Poster = "joker.jpg",
                GenreId = genres[1].GenreId, // Drama
                Comments = new List<Comment>
    {
        new Comment { UserName = "Charlie", Text = "Amazing performance by Joaquin Phoenix." },
        new Comment { UserName = "Diana", Text = "Dark but very powerful." }
    }
            };

            db.Movies.Add(inception);
            db.Movies.Add(joker);
            db.SaveChanges();
        }
    }
}
