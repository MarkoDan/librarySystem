using backend.DTOs;
using backend.Models;

namespace backend.Interfaces
{
    public interface ILibraryService
    {
        // Borrow
        Task<bool> BorrowItemAsync(string userId, BorrowRequestDTO request);
        Task<bool> ReturnItemAsync(int borrowId);
        Task<bool> ReportLostOrDamagedAsync(int borrowId, LoanStatus status);

        // Loans
        Task<IEnumerable<BorrowedItemDTO>> GetUserLoansAsync(string userId);
        Task<IEnumerable<BorrowedItemDTO>> GetOverdueLoansAsync();

        // Wishlist
        Task<bool> AddToWishlistAsync(string userId, WishlistCreateDTO request);
        Task<bool> RemoveFromWishlistAsync(string userId, int itemId);
        Task<IEnumerable<WishlistItemDTO>> GetUserWishlistAsync(string userId);
    }
}