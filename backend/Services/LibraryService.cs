using backend.DTOs;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly IBorrowedItemRepository _borrowedItemRepository;
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IItemRepository _itemRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public LibraryService(
            IBorrowedItemRepository borrowedItemRepository,
            IWishlistRepository wishlistRepository,
            IItemRepository itemRepository,
            UserManager<ApplicationUser> userManager)
        {
            _borrowedItemRepository = borrowedItemRepository;
            _wishlistRepository = wishlistRepository;
            _itemRepository = itemRepository;
            _userManager = userManager;
        }

        // ==================== BORROW ====================

        public async Task<bool> BorrowItemAsync(string userId, BorrowRequestDTO request)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new ArgumentException("User not found");

            var item = await _itemRepository.GetByIdAsync(request.ItemId)
                ?? throw new ArgumentException("Item not found");

            // Check item availability
            if (item.AvailableCopies <= 0)
                throw new ArgumentException("No copies available");

            // Check if user already has this item borrowed
            var existingLoan = await _borrowedItemRepository.GetActiveLoanByUserAndItemAsync(userId, request.ItemId);
            if (existingLoan != null)
                throw new ArgumentException("You already have this item borrowed");

            // Check user borrow limit
            var activeLoans = await _borrowedItemRepository.CountActiveLoansAsync(userId);
            if (activeLoans >= user.BorrowLimit)
                throw new ArgumentException($"You have reached your borrow limit of {user.BorrowLimit}");

            // Check member score — block borrowing if score is too low
            if (user.MemberScore < 20)
                throw new ArgumentException("Your member score is too low to borrow items");

            // Create loan record
            var loan = new BorrowedItem
            {
                UserId = userId,
                ItemId = request.ItemId,
                BorrowedDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                Status = LoanStatus.Active
            };

            item.AvailableCopies--;

            await _borrowedItemRepository.AddAsync(loan);
            return await _borrowedItemRepository.SaveChangesAsync();
        }

        // ==================== RETURN ====================

        public async Task<bool> ReturnItemAsync(int borrowId)
        {
            var loan = await _borrowedItemRepository.GetByIdAsync(borrowId)
                ?? throw new ArgumentException("Loan record not found");

            if (loan.IsReturned)
                throw new ArgumentException("This item has already been returned");

            var item = await _itemRepository.GetByIdAsync(loan.ItemId);
            var user = await _userManager.FindByIdAsync(loan.UserId);

            // Update loan
            loan.ReturnedDate = DateTime.UtcNow;

            if (loan.ReturnedDate <= loan.DueDate)
            {
                loan.Status = LoanStatus.Returned;

                // Reward on time return
                if (user != null)
                {
                    user.MemberScore = Math.Min(100, user.MemberScore + 5);
                    await _userManager.UpdateAsync(user);
                }
            }
            else
            {
                loan.Status = LoanStatus.Overdue;

                // Deduct score for late return
                if (user != null)
                {
                    int daysLate = (loan.ReturnedDate.Value - loan.DueDate).Days;
                    user.DeductScore(LoanStatus.Overdue, daysLate);
                    await _userManager.UpdateAsync(user);
                }
            }

            // Increment available copies
            if (item != null)
            {
                item.AvailableCopies++;
                await _itemRepository.SaveChangesAsync();
            }

            _borrowedItemRepository.Update(loan);
            return await _borrowedItemRepository.SaveChangesAsync();
        }

        // ==================== REPORT LOST/DAMAGED ====================

        public async Task<bool> ReportLostOrDamagedAsync(int borrowId, LoanStatus status)
        {
            if (status != LoanStatus.Lost && status != LoanStatus.Damaged)
                throw new ArgumentException("Status must be Lost or Damaged");

            var loan = await _borrowedItemRepository.GetByIdAsync(borrowId)
                ?? throw new ArgumentException("Loan record not found");

            if (loan.IsReturned)
                throw new ArgumentException("This loan is already closed");

            var user = await _userManager.FindByIdAsync(loan.UserId);

            loan.Status = status;
            loan.ReturnedDate = DateTime.UtcNow;

            if (user != null)
            {
                user.DeductScore(status);
                await _userManager.UpdateAsync(user);
            }

            // Don't increment AvailableCopies since item is lost/damaged
            _borrowedItemRepository.Update(loan);
            return await _borrowedItemRepository.SaveChangesAsync();
        }

        // ==================== LOANS ====================

        public async Task<IEnumerable<BorrowedItemDTO>> GetUserLoansAsync(string userId)
        {
            var loans = await _borrowedItemRepository.GetUserLoansAsync(userId);
            return loans.Select(MapToDTO);
        }

        public async Task<IEnumerable<BorrowedItemDTO>> GetOverdueLoansAsync()
        {
            var loans = await _borrowedItemRepository.GetOverdueLoansAsync();
            return loans.Select(MapToDTO);
        }

        // ==================== WISHLIST ====================

        public async Task<bool> AddToWishlistAsync(string userId, WishlistCreateDTO request)
        {
            var item = await _itemRepository.GetByIdAsync(request.ItemId)
                ?? throw new ArgumentException("Item not found");

            var alreadyInWishlist = await _wishlistRepository.IsItemInWishlistAsync(userId, request.ItemId);
            if (alreadyInWishlist)
                throw new ArgumentException("Item is already in your wishlist");

            var wishlistItem = new WishlistItem
            {
                UserId = userId,
                ItemId = request.ItemId,
                Notes = request.Notes,
                AddedDate = DateTime.UtcNow
            };

            await _wishlistRepository.AddAsync(wishlistItem);
            return await _wishlistRepository.SaveChangesAsync();
        }

        public async Task<bool> RemoveFromWishlistAsync(string userId, int itemId)
        {
            var wishlistItem = await _wishlistRepository.GetWishlistItemByUserAndItemAsync(userId, itemId)
                ?? throw new ArgumentException("Item not found in wishlist");

            _wishlistRepository.Delete(wishlistItem);
            return await _wishlistRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<WishlistItemDTO>> GetUserWishlistAsync(string userId)
        {
            var wishlist = await _wishlistRepository.GetUserWishlistAsync(userId);
            return wishlist.Select(MapWishlistToDTO);
        }

        // ==================== MAPPERS ====================

        private static BorrowedItemDTO MapToDTO(BorrowedItem b) => new BorrowedItemDTO
        {
            Id = b.Id,
            ItemId = b.ItemId,
            ItemTitle = b.Item?.Title ?? string.Empty,
            ItemType = b.Item?.GetType().Name ?? string.Empty,
            CoverImageUrl = b.Item?.CoverImageUrl,
            BorrowedDate = b.BorrowedDate,
            DueDate = b.DueDate,
            ReturnedDate = b.ReturnedDate,
            Status = b.Status.ToString(),
            Notes = b.Notes
        };

        private static WishlistItemDTO MapWishlistToDTO(WishlistItem w) => new WishlistItemDTO
        {
            Id = w.Id,
            ItemId = w.ItemId,
            ItemTitle = w.Item?.Title ?? string.Empty,
            ItemType = w.Item?.GetType().Name ?? string.Empty,
            CoverImageUrl = w.Item?.CoverImageUrl,
            AddedDate = w.AddedDate,
            Notes = w.Notes
        };
    }
}