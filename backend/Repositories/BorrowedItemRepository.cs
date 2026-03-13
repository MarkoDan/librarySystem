using backend.Datas;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class BorrowedItemRepository : IBorrowedItemRepository
    {
        private readonly AppDbContext _context;
        public BorrowedItemRepository(AppDbContext context) => _context = context;

        public async Task<int> CountActiveLoansAsync(string userId) =>
            await _context.BorrowedItems
                .CountAsync(b => b.UserId == userId && b.Status == LoanStatus.Active);

        public async Task<IEnumerable<BorrowedItem>> GetUserLoansAsync(string userId) =>
            await _context.BorrowedItems
                .Where(b => b.UserId == userId)
                .Include(b => b.Item)
                .OrderByDescending(b => b.BorrowedDate)
                .ToListAsync();

        public async Task<IEnumerable<BorrowedItem>> GetOverdueLoansAsync() =>
            await _context.BorrowedItems
                .Where(b => b.Status == LoanStatus.Active && b.DueDate < DateTime.UtcNow)
                .Include(b => b.Item)
                .Include(b => b.User)
                .ToListAsync();

        public async Task<BorrowedItem?> GetActiveLoanByUserAndItemAsync(string userId, int itemId) =>
            await _context.BorrowedItems
                .FirstOrDefaultAsync(b =>
                    b.UserId == userId &&
                    b.ItemId == itemId &&
                    b.Status == LoanStatus.Active);

        public async Task<IEnumerable<BorrowedItem>> GetUsersBorrowedItemsByItemTypeAsync(string userId, string itemType) =>
            await _context.BorrowedItems
                .Where(b => b.UserId == userId &&
                       EF.Property<string>(b.Item, "ItemType") == itemType)
                .Include(b => b.Item)
                .Include(b => b.User) //ADDED
                .OrderByDescending(b => b.BorrowedDate)
                .ToListAsync();

        public async Task<IEnumerable<BorrowedItem>> GetAllAsync() =>
            await _context.BorrowedItems
                .Include(b => b.Item)
                .Include(b => b.User)
                .ToListAsync();

        public async Task<BorrowedItem?> GetByIdAsync(int id) =>
            await _context.BorrowedItems
                .Include(b => b.Item)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task AddAsync(BorrowedItem borrowedItem) =>
            await _context.BorrowedItems.AddAsync(borrowedItem);

        public void Update(BorrowedItem borrowedItem) =>
            _context.BorrowedItems.Update(borrowedItem);

        public void Delete(BorrowedItem borrowedItem) =>
            _context.BorrowedItems.Remove(borrowedItem);

        public async Task<bool> SaveChangesAsync() =>
            await _context.SaveChangesAsync() > 0;
    }
}