using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;

namespace backend.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<PagedResult<ItemDTO>> SearchItemsAsync(ItemQueryParams query)
        {
            var result = await _itemRepository.SearchAsync(query);
            var dtoItems = result.Items.Select(MapToDTO).ToList();
            return new PagedResult<ItemDTO>(dtoItems, result.TotalCount, result.Page, result.PageSize);
        }

        public async Task<ItemDTO?> GetItemByIdAsync(int id)
        {
            var item = await _itemRepository.GetByIdAsync(id);
            if (item == null) return null;
            return MapToDTO(item);
        }

        private static ItemDTO MapToDTO(Item i) => new ItemDTO
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            CoverImageUrl = i.CoverImageUrl,
            Language = i.Language,
            ShelfLocation = i.ShelfLocation,
            Genre = i.Genre,
            TotalCopies = i.TotalCopies,
            AvailableCopies = i.AvailableCopies,
            ItemType = i.GetType().Name
        };
    }
}