using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IItemService
    {
        Task<PagedResult<ItemDTO>> SearchItemsAsync(ItemQueryParams query);
        Task<ItemDTO?> GetItemByIdAsync(int id);
    }
}