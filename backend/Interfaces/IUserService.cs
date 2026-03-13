using backend.DTOs;

namespace backend.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDTO?> GetUserByIdAsync(string id);
        Task<IEnumerable<UserProfileDTO>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(string id, UserUpdateDTO updateDTO);
        Task<bool> AdminUpdateUserAsync(string id, AdminUserUpdateDTO updateDTO);
        Task<bool> DeleteUserAsync(string id);
        Task<bool> ChangePasswordAsync(string id, ChangePasswordDTO changePasswordDTO);
    }
}