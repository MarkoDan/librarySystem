using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IMusicRepository : IRepository<Music, int>
    {
        Task<PagedResult<Music>> SearchAsync(MusicQueryParams query);

    }
}
