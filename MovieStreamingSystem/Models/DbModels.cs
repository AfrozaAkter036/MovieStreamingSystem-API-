using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MovieStreamingSystem.Models
{
    public class Genre  // Master table for dropdown
    {
        public int GenreId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }

    public class Movie
    {
        public int MovieId { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }             // Text

        [Required, Column(TypeName = "date")]
        public DateTime ReleaseDate { get; set; }     // Date

        [Required, Column(TypeName = "Money")]
        public decimal Budget { get; set; }           // Number

        public bool IsHit { get; set; }               // Boolean
        public string Poster { get; set; }            // Image (filename)

        [ForeignKey("Genre")]
        public int GenreId { get; set; }              // Relation data (dropdown)
        public Genre Genre { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>(); // Details table
    }

    public class Comment
    {
        public int CommentId { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; }          // Text
        [Required, StringLength(300)]
        public string Text { get; set; }              // Text

        [ForeignKey("Movie")]
        public int MovieId { get; set; }              // Relation to Movie
        public Movie Movie { get; set; }
    }

    public class MovieDbContext : DbContext
    {
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Comment> Comments { get; set; }
    }
}