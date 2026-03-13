using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;

namespace backend.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public async Task<PagedResult<Game>> SearchGamesAsync(GameQueryParams query)
        {
            return await _gameRepository.SearchAsync(query);
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await _gameRepository.GetByIdAsync(id);
        }

        public async Task<Game> AddGameAsync(GameCreateDTO gameDTO)
        {
            if (string.IsNullOrWhiteSpace(gameDTO.Title))
                throw new ArgumentException("Game must have a title");

            if (string.IsNullOrWhiteSpace(gameDTO.Platform))
                throw new ArgumentException("Game must have a platform");

            if (gameDTO.MinPlayers.HasValue && gameDTO.MaxPlayers.HasValue && gameDTO.MaxPlayers < gameDTO.MinPlayers)
                throw new ArgumentException("MaxPlayers cannot be less than MinPlayers");


            var game = new Game
            {
                //From Item
                Title = gameDTO.Title,
                Description = gameDTO.Description,
                Genre = gameDTO.Genre,
                CoverImageUrl = gameDTO.CoverImageUrl,
                Language = gameDTO.Language ?? "English",
                ShelfLocation = gameDTO.ShelfLocation,
                TotalCopies = gameDTO.TotalCopies,
                AvailableCopies = gameDTO.TotalCopies, // initially all copies are available

                //From Game
                Platform = gameDTO.Platform,
                Developer = gameDTO.Developer,
                MinPlayers = gameDTO.MinPlayers,
                MaxPlayers = gameDTO.MaxPlayers,
                ReleaseYear = gameDTO.ReleaseYear,
                AgeRating = gameDTO.AgeRating,
            };

            await _gameRepository.AddAsync(game);
            await _gameRepository.SaveChangesAsync();
            return game;
        }
        public async Task<bool> UpdateGameAsync(int id, GameUpdateDTO updatedGame)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if (game == null) return false;

            int effectiveMin = updatedGame.MinPlayers ?? game.MinPlayers ?? 1;
            int effectiveMax = updatedGame.MaxPlayers ?? game.MaxPlayers ?? int.MaxValue;

            if (effectiveMax < effectiveMin)
                throw new ArgumentException("MaxPlayers cannot be less than MinPlayers");

            // Only update if value was provided
            if (updatedGame.Title != null) game.Title = updatedGame.Title;
            if (updatedGame.Description != null) game.Description = updatedGame.Description;   
            if (updatedGame.Genre != null) game.Genre = updatedGame.Genre;
            if (updatedGame.CoverImageUrl != null) game.CoverImageUrl = updatedGame.CoverImageUrl;
            if (updatedGame.Language != null) game.Language = updatedGame.Language;
            if (updatedGame.ShelfLocation != null) game.ShelfLocation = updatedGame.ShelfLocation;
            if (updatedGame.AvailableCopies != null) game.AvailableCopies = updatedGame.AvailableCopies.Value;
            if (updatedGame.TotalCopies != null)
            {
                int newTotal = updatedGame.TotalCopies.Value;
                int borrowedCopies = game.TotalCopies - game.AvailableCopies;

                if (newTotal < borrowedCopies)
                    throw new ArgumentException($"Cannot reduce total copies below the number of currently borrowed copies ({borrowedCopies})");

                int difference = newTotal - game.TotalCopies;
                game.TotalCopies = newTotal;
                game.AvailableCopies = Math.Clamp(game.AvailableCopies + difference, 0, newTotal);

            }

            if (updatedGame.Developer != null) game.Developer = updatedGame.Developer;
            if (updatedGame.Platform != null) game.Platform = updatedGame.Platform;
            if (updatedGame.ReleaseYear != null) game.ReleaseYear = updatedGame.ReleaseYear;
            if (updatedGame.AgeRating != null) game.AgeRating = updatedGame.AgeRating;
            if (updatedGame.MinPlayers != null) game.MinPlayers = updatedGame.MinPlayers;
            if (updatedGame.MaxPlayers != null) game.MaxPlayers = updatedGame.MaxPlayers;

            _gameRepository.Update(game);
            return await _gameRepository.SaveChangesAsync();

        }

        public async Task<bool> DeleteGameAsync(int id)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if (game == null) return false;

            _gameRepository.Delete(game);
            return await _gameRepository.SaveChangesAsync();
        }

    }
}
