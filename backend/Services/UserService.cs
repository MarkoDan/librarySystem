using backend.DTOs;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBorrowedItemRepository _borrowedItemRepository;

        public UserService(UserManager<ApplicationUser> userManager, IBorrowedItemRepository borrowedItemRepository)
        {
            _userManager = userManager;
            _borrowedItemRepository = borrowedItemRepository;
        }

        public async Task<UserProfileDTO?> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            return await MapToDTO(user);
        }

        public async Task<IEnumerable<UserProfileDTO>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var dtos = new List<UserProfileDTO>();
            foreach (var user in users)
                dtos.Add(await MapToDTO(user));
            return dtos;
        }

        public async Task<bool> UpdateUserAsync(string id, UserUpdateDTO updateDTO)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            if (updateDTO.FullName != null) user.FullName = updateDTO.FullName;
            if (updateDTO.Gender != null) user.Gender = updateDTO.Gender;
            if (updateDTO.Address != null) user.Address = updateDTO.Address;
            if (updateDTO.ProfilePictureUrl != null) user.ProfilePictureUrl = updateDTO.ProfilePictureUrl;
            if (updateDTO.DateOfBirth != null) user.DateOfBirth = updateDTO.DateOfBirth.Value;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> AdminUpdateUserAsync(string id, AdminUserUpdateDTO updateDTO)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            // Apply base user fields first
            if (updateDTO.FullName != null) user.FullName = updateDTO.FullName;
            if (updateDTO.Gender != null) user.Gender = updateDTO.Gender;
            if (updateDTO.Address != null) user.Address = updateDTO.Address;
            if (updateDTO.ProfilePictureUrl != null) user.ProfilePictureUrl = updateDTO.ProfilePictureUrl;
            if (updateDTO.DateOfBirth != null) user.DateOfBirth = updateDTO.DateOfBirth.Value;

            // Apply admin-only fields
            if (updateDTO.MemberScore != null)
            {
                if (updateDTO.MemberScore < 0 || updateDTO.MemberScore > 100)
                    throw new ArgumentException("MemberScore must be between 0 and 100");
                user.MemberScore = updateDTO.MemberScore.Value;
            }
            if (updateDTO.BorrowLimit != null)
            {
                if (updateDTO.BorrowLimit < 0 || updateDTO.BorrowLimit > 10)
                    throw new ArgumentException("BorrowLimit must be between 0 and 10");
                user.BorrowLimit = updateDTO.BorrowLimit.Value;
            }
            if (updateDTO.LibraryCardNumber != null) user.LibraryCardNumber = updateDTO.LibraryCardNumber;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> ChangePasswordAsync(string id, ChangePasswordDTO changePasswordDTO)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            // Check if new password is the same as current password
            var isSamePassword = await _userManager.CheckPasswordAsync(user, changePasswordDTO.NewPassword);
            if (isSamePassword)
                throw new ArgumentException("New password cannot be the same as your current password");

            var result = await _userManager.ChangePasswordAsync(user, changePasswordDTO.CurrentPassword, changePasswordDTO.NewPassword);
            return result.Succeeded;
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        private async Task<UserProfileDTO> MapToDTO(ApplicationUser user)
        {
            var activeLoans = await _borrowedItemRepository.GetAllAsync() //FIX THIS
                .ContinueWith(t => t.Result.Count(b => b.UserId == user.Id && b.Status == LoanStatus.Active));

            return new UserProfileDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Gender = user.Gender,
                Address = user.Address,
                ProfilePictureUrl = user.ProfilePictureUrl,
                MemberScore = user.MemberScore,
                Age = user.Age,
                DateOfBirth = user.DateOfBirth,
                LibraryCardNumber = user.LibraryCardNumber,
                BorrowLimit = user.BorrowLimit,
                ActiveLoans = activeLoans
            };
        }
    }
}