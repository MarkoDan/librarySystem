using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<Game>>> GetGames([FromQuery] GameQueryParams query)
        {
            var result = await _gameService.SearchGamesAsync(query);
            var dtoResult = new PagedResult<GameDTO>(
                result.Items.Select(MapToDTO).ToList(),
                result.TotalCount, result.Page, result.PageSize);
            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GameDTO>> GetGameById(int id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            if (game == null) return NotFound();
            return Ok(MapToDTO(game));
        }

        [HttpPost]
        public async Task<ActionResult<GameDTO>> AddGame([FromBody] GameCreateDTO game)
        {
            var addedGame = await _gameService.AddGameAsync(game);
            return CreatedAtAction(nameof(GetGameById), new { id = addedGame.Id }, MapToDTO(addedGame));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateGame(int id, [FromBody] GameUpdateDTO game)
        {
            var success = await _gameService.UpdateGameAsync(id, game);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            var success = await _gameService.DeleteGameAsync(id);
            return success ? NoContent() : NotFound();
        }

        private static GameDTO MapToDTO(Game b) => new GameDTO
        {
            //From Item
            Id = b.Id,
            Title = b.Title,
            Description = b.Description,
            CoverImageUrl = b.CoverImageUrl,
            Language = b.Language,
            TotalCopies = b.TotalCopies,
            ShelfLocation = b.ShelfLocation,
            Genre = b.Genre,
            AvailableCopies = b.AvailableCopies,
            ItemType = b.GetType().Name,

            //From Game
            Platform = b.Platform,
            Developer = b.Developer,
            AgeRating= b.AgeRating,
            MinPlayers= b.MinPlayers,
            MaxPlayers= b.MaxPlayers,
            ReleaseYear = b.ReleaseYear,
        };
    }
}
