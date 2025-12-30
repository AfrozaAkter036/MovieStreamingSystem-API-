using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MovieStreamingSystem.DTOs
{
    public class MovieDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsHit { get; set; }

        [Range(1, 1000000000)]
        public decimal Budget { get; set; }

        public string Poster { get; set; }

        public int GenreId { get; set; }
        public string GenreName { get; set; }

        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
    }
}
