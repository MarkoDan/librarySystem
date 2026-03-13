using backend.Models;

namespace backend.Interfaces
{
    public interface IWishlistRepository : IRepository<WishlistItem, int>
    {
        Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId);
        Task<WishlistItem?> GetWishlistItemByUserAndItemAsync(string userId, int itemId);
        Task<bool> IsItemInWishlistAsync(string userId, int itemId);
    }
}