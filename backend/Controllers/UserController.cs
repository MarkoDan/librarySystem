using backend.DTOs;
using backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // ==================== ADMIN ONLY ====================

        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserProfileDTO>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPut("{id}/admin-update")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDTO>> AdminUpdateUser(string id, [FromBody] AdminUserUpdateDTO updateDTO)
        {
            var success = await _userService.AdminUpdateUserAsync(id, updateDTO);
            if (!success) return NotFound(new ApiResponseDTO { Success = false, Message = "User not found" });
            return Ok(new ApiResponseDTO { Success = true, Message = "User updated successfully" });
        }

        // ==================== USER ====================

        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfileDTO>> GetUserById(string id)
        {
            // Only allow users to get their own profile unless admin
            var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && requestingUserId != id)
                return Forbid();

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDTO>> UpdateUser(string id, [FromBody] UserUpdateDTO updateDTO)
        {
            // Only allow users to update their own profile unless admin
            var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && requestingUserId != id)
                return Forbid();

            var success = await _userService.UpdateUserAsync(id, updateDTO);
            if (!success) return NotFound(new ApiResponseDTO { Success = false, Message = "User not found" });
            return Ok(new ApiResponseDTO { Success = true, Message = "User updated successfully" });
        }

        [HttpPut("{id}/change-password")]
        public async Task<ActionResult<ApiResponseDTO>> ChangePassword(string id, [FromBody] ChangePasswordDTO changePasswordDTO)
        {
            // Only allow users to change their own password
            var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (requestingUserId != id)
                return Forbid();

            var success = await _userService.ChangePasswordAsync(id, changePasswordDTO);
            if (!success) return BadRequest(new ApiResponseDTO { Success = false, Message = "Password change failed. Check your current password." });
            return Ok(new ApiResponseDTO { Success = true, Message = "Password changed successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDTO>> DeleteUser(string id)
        {
            // Only allow users to delete their own account unless admin
            var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && requestingUserId != id)
                return Forbid();

            var success = await _userService.DeleteUserAsync(id);
            if (!success) return NotFound(new ApiResponseDTO { Success = false, Message = "User not found" });
            return Ok(new ApiResponseDTO { Success = true, Message = "User deleted successfully" });
        }
    }
}