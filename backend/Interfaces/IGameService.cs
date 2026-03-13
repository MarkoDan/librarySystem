using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IGameService
    {
        Task<PagedResult<Game>> SearchGamesAsync(GameQueryParams query);
        Task<Game?> GetGameByIdAsync(int id);
        Task<Game> AddGameAsync(GameCreateDTO gameDTO);
        Task<bool> UpdateGameAsync(int id, GameUpdateDTO gameDTO);
        Task<bool> DeleteGameAsync(int id);


    }

}
