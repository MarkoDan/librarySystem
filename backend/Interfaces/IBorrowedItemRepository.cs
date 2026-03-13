using backend.Models;

namespace backend.Interfaces
{
    public interface IBorrowedItemRepository : IRepository<BorrowedItem, int>
    {
        Task<int> CountActiveLoansAsync(string userId);
        Task<IEnumerable<BorrowedItem>> GetUserLoansAsync(string userId);
        Task<IEnumerable<BorrowedItem>> GetOverdueLoansAsync();
        Task<BorrowedItem?> GetActiveLoanByUserAndItemAsync(string userId, int itemId);
        Task<IEnumerable<BorrowedItem>> GetUsersBorrowedItemsByItemTypeAsync(string userId, string itemType);

    }
}
