using backend.DTOs;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryService _libraryService;

        public LibraryController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }

        // ==================== BORROW ====================

        [HttpPost("borrow")]
        public async Task<ActionResult<ApiResponseDTO>> BorrowItem([FromBody] BorrowRequestDTO request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _libraryService.BorrowItemAsync(userId, request);
            return Ok(new ApiResponseDTO { Success = true, Message = "Item borrowed successfully" });
        }

        [HttpPost("return/{borrowId:int}")]
        public async Task<ActionResult<ApiResponseDTO>> ReturnItem(int borrowId)
        {
            await _libraryService.ReturnItemAsync(borrowId);
            return Ok(new ApiResponseDTO { Success = true, Message = "Item returned successfully" });
        }

        [HttpPost("report/{borrowId:int}")]
        public async Task<ActionResult<ApiResponseDTO>> ReportLostOrDamaged(int borrowId, [FromQuery] LoanStatus status)
        {
            await _libraryService.ReportLostOrDamagedAsync(borrowId, status);
            return Ok(new ApiResponseDTO { Success = true, Message = $"Item reported as {status} successfully" });
        }

        // ==================== LOANS ====================

        [HttpGet("loans")]
        public async Task<ActionResult<IEnumerable<BorrowedItemDTO>>> GetMyLoans()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var loans = await _libraryService.GetUserLoansAsync(userId);
            return Ok(loans);
        }

        [HttpGet("loans/overdue")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<BorrowedItemDTO>>> GetOverdueLoans()
        {
            var loans = await _libraryService.GetOverdueLoansAsync();
            return Ok(loans);
        }

        [HttpGet("loans/user/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<BorrowedItemDTO>>> GetUserLoans(string userId)
        {
            var loans = await _libraryService.GetUserLoansAsync(userId);
            return Ok(loans);
        }

        // ==================== WISHLIST ====================

        [HttpGet("wishlist")]
        public async Task<ActionResult<IEnumerable<WishlistItemDTO>>> GetMyWishlist()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var wishlist = await _libraryService.GetUserWishlistAsync(userId);
            return Ok(wishlist);
        }

        [HttpPost("wishlist")]
        public async Task<ActionResult<ApiResponseDTO>> AddToWishlist([FromBody] WishlistCreateDTO request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _libraryService.AddToWishlistAsync(userId, request);
            return Ok(new ApiResponseDTO { Success = true, Message = "Item added to wishlist" });
        }

        [HttpDelete("wishlist/{itemId:int}")]
        public async Task<ActionResult<ApiResponseDTO>> RemoveFromWishlist(int itemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _libraryService.RemoveFromWishlistAsync(userId, itemId);
            return Ok(new ApiResponseDTO { Success = true, Message = "Item removed from wishlist" });
        }
    }
}