using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmsController : ControllerBase
    {
        private readonly IFilmService _filmService;

        public FilmsController(IFilmService filmService)
        {
            _filmService = filmService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<FilmDTO>>> GetFilms([FromQuery] FilmQueryParams query)
        {
            var result = await _filmService.SearchFilmAsync(query);
            var dtoResult = new PagedResult<FilmDTO>(
                result.Items.Select(MapToDTO).ToList(),
                result.TotalCount, result.Page, result.PageSize);
            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FilmDTO>> GetFilmById(int id)
        {
            var film = await _filmService.GetFilmByIdAsync(id);
            if (film == null) return NotFound();
            return Ok(MapToDTO(film));
        }

        [HttpPost]
        public async Task<ActionResult<FilmDTO>> AddFilm([FromBody] FilmCreateDTO film)
        {
            var addedFilm = await _filmService.AddFilmAsync(film);
            return CreatedAtAction(nameof(GetFilmById), new { id = addedFilm.Id }, MapToDTO(addedFilm));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateFilm(int id, [FromBody] FilmUpdateDTO film)
        {
            var success = await _filmService.UpdateFilmAsync(id, film);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteFilm(int id)
        {
            var success = await _filmService.DeleteFilmAsync(id);
            return success ? NoContent() : NotFound();
        }

        private static FilmDTO MapToDTO(Film f) => new FilmDTO
        {
            Id = f.Id,
            Title = f.Title,
            Description = f.Description,
            CoverImageUrl = f.CoverImageUrl,
            Language = f.Language,
            ShelfLocation = f.ShelfLocation,
            Genre = f.Genre,
            TotalCopies = f.TotalCopies,
            AvailableCopies = f.AvailableCopies,
            ItemType = f.GetType().Name,
            Director = f.Director,
            Studio = f.Studio,
            ReleaseYear = f.ReleaseYear,
            DurationMinutes = f.DurationMinutes,
            AgeRating = f.AgeRating,
            Format = f.Format,
            Cast = f.Cast
        };
    }
}