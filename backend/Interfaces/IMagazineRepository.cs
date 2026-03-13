using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IMagazineRepository : IRepository<Magazine, int>
    {
        Task<PagedResult<Magazine>> SearchAsync(MagazineQueryParams query);
    }
}
