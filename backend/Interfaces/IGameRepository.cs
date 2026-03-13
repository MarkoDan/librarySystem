using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IGameRepository : IRepository<Game, int>
    {
        Task<PagedResult<Game>> SearchAsync(GameQueryParams query);
    }
}
