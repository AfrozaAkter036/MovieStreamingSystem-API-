using MovieStreamingSystem.DTOs;
using MovieStreamingSystem.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;


namespace YourNamespace.Controllers
{
    public class MoviesController : ApiController
    {
        private readonly MovieDbContext db = new MovieDbContext();

        // GET: dropdown info for Movie create
        [HttpGet]
        [Route("api/movies/create-info")]
        public async Task<IHttpActionResult> GetCreateInfo()
        {
            var genres = await db.Genres
                                 .Select(g => new { g.GenreId, g.Name })
                                 .ToListAsync();
            return Ok(new { genres });
        }

        // GET: api/movies
        [HttpGet]
        [ResponseType(typeof(IEnumerable<MovieDto>))]
        [Route("api/movies")]
        public async Task<IHttpActionResult> GetMovies()
        {
            var movies = await db.Movies
                                 .Include(m => m.Comments)
                                 .Include(m => m.Genre)
                                 .ToListAsync();

            var result = movies.Select(movie => new MovieDto
            {
                MovieId = movie.MovieId,
                Title = movie.Title,
                ReleaseDate = movie.ReleaseDate,
                Budget = movie.Budget,
                IsHit = movie.IsHit,
                Poster = movie.Poster,
                GenreId = movie.GenreId,
                GenreName = movie.Genre.Name,
                Comments = movie.Comments.Select(c => new CommentDto
                {
                    CommentId = c.CommentId,
                    UserName = c.UserName,
                    Text = c.Text
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        // GET: api/movies/7
        [HttpGet]
        [Route("api/movies/{id}")]
        [ResponseType(typeof(MovieDto))]
        public async Task<IHttpActionResult> GetMovie(int id)
        {
            var movie = await db.Movies
                                .Include(m => m.Comments)
                                .Include(m => m.Genre)
                                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            var movieDto = new MovieDto
            {
                MovieId = movie.MovieId,
                Title = movie.Title,
                ReleaseDate = movie.ReleaseDate,
                Budget = movie.Budget,
                IsHit = movie.IsHit,
                Poster = movie.Poster,
                GenreId = movie.GenreId,
                GenreName = movie.Genre?.Name,
                Comments = movie.Comments?.Select(c => new CommentDto
                {
                    CommentId = c.CommentId,
                    UserName = c.UserName,
                    Text = c.Text
                }).ToList()
            };

            return Ok(movieDto);
        }

        // POST: api/movies
        [HttpPost]
        [Route("api/movies")]
        public async Task<IHttpActionResult> PostMovie([FromBody] MovieDto model)
        {
            if (model == null) return BadRequest("Model is null");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Create Movie entity
            var movie = new Movie
            {
                Title = model.Title,
                ReleaseDate = model.ReleaseDate,
                Budget = model.Budget,
                IsHit = model.IsHit,
                Poster = model.Poster,
                GenreId = model.GenreId
            };

            // Add Comments if any
            if (model.Comments != null && model.Comments.Any())
            {
                var comments = model.Comments.Select(c => new Comment
                {
                    CommentId = 0,        // reset PK
                    MovieId = 0,          // let EF set FK
                    UserName = c.UserName,
                    Text = c.Text
                }).ToList();

                movie.Comments = comments;
            }

            db.Movies.Add(movie);
            await db.SaveChangesAsync();

            // Map back to DTO for response
            var movieDto = new MovieDto
            {
                MovieId = movie.MovieId,
                Title = movie.Title,
                ReleaseDate = movie.ReleaseDate,
                Budget = movie.Budget,
                IsHit = movie.IsHit,
                Poster = movie.Poster,
                GenreId = movie.GenreId,
                GenreName = movie.Genre?.Name,
                Comments = movie.Comments?.Select(c => new CommentDto
                {
                    CommentId = c.CommentId,
                    UserName = c.UserName,
                    Text = c.Text
                }).ToList()
            };

            return Ok(movieDto);
        }


        // PUT: api/movies/5
        [HttpPut]
        [Route("api/movies/{id}")]
        public async Task<IHttpActionResult> PutMovie(int id, [FromBody] MovieDto model)
        {
            if (model == null) return BadRequest("Model is null.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingMovie = await db.Movies
                                        .Include(m => m.Comments)
                                        .FirstOrDefaultAsync(m => m.MovieId == id);

            if (existingMovie == null) return NotFound();

            // Update main movie fields
            existingMovie.Title = model.Title?.Trim();
            existingMovie.ReleaseDate = model.ReleaseDate;
            existingMovie.Budget = model.Budget;
            existingMovie.IsHit = model.IsHit;
            existingMovie.Poster = model.Poster?.Trim();
            existingMovie.GenreId = model.GenreId;

            // Update Comments
            if (model.Comments != null && model.Comments.Any())
            {
                var updatedComments = model.Comments.Select(c => new Comment
                {
                    UserName = c.UserName,
                    Text = c.Text,
                    MovieId = existingMovie.MovieId
                }).ToList();

                // Remove old comments not in updated list
                var commentsToRemove = existingMovie.Comments
                    .Where(c => !updatedComments.Any(u => u.UserName == c.UserName))
                    .ToList();
                foreach (var c in commentsToRemove)
                    db.Comments.Remove(c);

                // Add or update comments
                foreach (var c in updatedComments)
                {
                    var existingComment = existingMovie.Comments
                        .FirstOrDefault(x => x.UserName == c.UserName);
                    if (existingComment != null)
                        existingComment.Text = c.Text;
                    else
                        existingMovie.Comments.Add(c);
                }
            }
            else
            {
                existingMovie.Comments.Clear();
            }

            try
            {
                await db.SaveChangesAsync();

                // Map to DTO for response
                var movieDto = new MovieDto
                {
                    MovieId = existingMovie.MovieId,
                    Title = existingMovie.Title,
                    ReleaseDate = existingMovie.ReleaseDate,
                    Budget = existingMovie.Budget,
                    IsHit = existingMovie.IsHit,
                    Poster = existingMovie.Poster,
                    GenreId = existingMovie.GenreId,
                    GenreName = existingMovie.Genre?.Name,
                    Comments = existingMovie.Comments?.Select(c => new CommentDto
                    {
                        CommentId = c.CommentId,
                        UserName = c.UserName,
                        Text = c.Text
                    }).ToList()
                };

                return Ok(movieDto);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/movies/5
        [HttpDelete]
        [Route("api/movies/{id}")]
        public async Task<IHttpActionResult> DeleteMovie(int id)
        {
            var movie = await db.Movies
                                .Include(m => m.Comments)
                                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            try
            {
                if (movie.Comments != null && movie.Comments.Any())
                {
                    db.Comments.RemoveRange(movie.Comments);
                }

                db.Movies.Remove(movie);
                await db.SaveChangesAsync();

                return Ok($"Movie with ID {id} and its comments have been deleted successfully.");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}