using backend.Datas;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly AppDbContext _context;
        public WishlistRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId) =>
            await _context.WishlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Item)
                .OrderByDescending(w => w.AddedDate)
                .ToListAsync();

        public async Task<WishlistItem?> GetWishlistItemByUserAndItemAsync(string userId, int itemId) =>
            await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ItemId == itemId);

        public async Task<bool> IsItemInWishlistAsync(string userId, int itemId) =>
            await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ItemId == itemId);

        public async Task<IEnumerable<WishlistItem>> GetAllAsync() =>
            await _context.WishlistItems
                .Include(w => w.Item)
                .Include(w => w.User)
                .ToListAsync();

        public async Task<WishlistItem?> GetByIdAsync(int id) =>
            await _context.WishlistItems
                .Include(w => w.Item)
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.Id == id);

        public async Task AddAsync(WishlistItem wishlistItem) =>
            await _context.WishlistItems.AddAsync(wishlistItem);

        public void Update(WishlistItem wishlistItem) =>
            _context.WishlistItems.Update(wishlistItem);

        public void Delete(WishlistItem wishlistItem) =>
            _context.WishlistItems.Remove(wishlistItem);

        public async Task<bool> SaveChangesAsync() =>
            await _context.SaveChangesAsync() > 0;
    }
}