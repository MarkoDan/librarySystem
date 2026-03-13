using System.ComponentModel.DataAnnotations;

namespace backend.DTOs
{
    // 1. Used for returning User data (Response)
    public class UserProfileDTO
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Gender {  get; set; }
        public string Address {  get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public int MemberScore { get; set; }
        public int Age { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? LibraryCardNumber { get; set; }
        public int ActiveLoans { get; set; }
        public int BorrowLimit { get; set; }
    }

    // 2. Base for User inputs (Shared fields)
    public abstract class UserBaseDTO
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        public string? Gender { get; set; }

        [Required, MaxLength(255)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }
    }

    // 3. Used for Registration (Creation)
    public class UserRegisterDTO : UserBaseDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; } // add this
    }

    // 4. Used for Profile Updates
    public class UserUpdateDTO
    {
        public string? FullName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    // 5. Used for Admin Updates (Score and Limits)
    public class AdminUserUpdateDTO : UserUpdateDTO
    {
        public int? MemberScore { get; set; }
        public int? BorrowLimit { get; set; }
        public string? LibraryCardNumber { get; set; }
    }

    // 6. Used for changing password while logged in
    public class ChangePasswordDTO
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;

        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class ForgotPasswordDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    // 7. Used for "Reset Password" scenarios
    public class ResetPasswordDTO
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty; // Sent via email

        [Required, MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }

    //login
    public class LoginDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    //JWT
    public class AuthResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    public class RefreshTokenDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}