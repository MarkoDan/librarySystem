using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IItemRepository : IRepository<Item, int>
    {
        Task<PagedResult<Item>> SearchAsync(ItemQueryParams query);
    }
}