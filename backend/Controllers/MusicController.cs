using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicsController : ControllerBase
    {
        private readonly IMusicService _musicService;

        public MusicsController(IMusicService musicService)
        {
            _musicService = musicService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<MusicDTO>>> GetMusics([FromQuery] MusicQueryParams query)
        {
            var result = await _musicService.SearchMusicsAsync(query);
            var dtoResult = new PagedResult<MusicDTO>(
                result.Items.Select(MapToDTO).ToList(),
                result.TotalCount, result.Page, result.PageSize);
            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MusicDTO>> GetMusicById(int id)
        {
            var music = await _musicService.GetMusicByIdAsync(id);
            if (music == null) return NotFound();
            return Ok(MapToDTO(music));
        }

        [HttpPost]
        public async Task<ActionResult<MusicDTO>> AddMusic([FromBody] MusicCreateDTO music)
        {
            var addedMusic = await _musicService.AddMusicAsync(music);
            return CreatedAtAction(nameof(GetMusicById), new { id = addedMusic.Id }, MapToDTO(addedMusic));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMusic(int id, [FromBody] MusicUpdateDTO music)
        {
            var success = await _musicService.UpdateMusicAsync(id, music);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMusic(int id)
        {
            var success = await _musicService.DeleteMusicAsync(id);
            return success ? NoContent() : NotFound();
        }

        private static MusicDTO MapToDTO(Music m) => new MusicDTO
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            CoverImageUrl = m.CoverImageUrl,
            Language = m.Language,
            ShelfLocation = m.ShelfLocation,
            Genre = m.Genre,
            TotalCopies = m.TotalCopies,
            AvailableCopies = m.AvailableCopies,
            ItemType = m.GetType().Name,
            Artist = m.Artist,
            Album = m.Album,
            ReleaseYear = m.ReleaseYear,
            TrackCount = m.TrackCount,
            Format = m.Format,
            Label = m.Label,
            DurationMinutes = m.DurationMinutes
        };
    }
}