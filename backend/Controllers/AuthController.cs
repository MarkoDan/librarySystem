using backend.DTOs;
using backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDTO>> Register([FromBody] UserRegisterDTO registerDTO)
        {
            var result = await _authService.RegisterAsync(registerDTO);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> Login([FromBody] LoginDTO loginDTO)
        {
            var result = await _authService.LoginAsync(loginDTO);
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDTO>> Refresh([FromBody] RefreshTokenDTO refreshTokenDTO)
        {
            var result = await _authService.RefreshTokenAsync(refreshTokenDTO);
            return Ok(result);
        }

        [HttpGet("confirm-email")]
        public async Task<ActionResult<ApiResponseDTO>> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var success = await _authService.ConfirmEmailAsync(userId, token);
            if (!success) return BadRequest(new ApiResponseDTO { Success = false, Message = "Email confirmation failed" });
            return Ok(new ApiResponseDTO { Success = true, Message = "Email confirmed successfully" });
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<ApiResponseDTO>> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            await _authService.ForgotPasswordAsync(dto.Email);
            return Ok(new ApiResponseDTO { Success = true, Message = "If that email exists, a reset link has been sent" });
        }

        [HttpGet("reset-password")]
        public IActionResult ResetPasswordRedirect([FromQuery] string email, [FromQuery] string token)
        {
            // Redirect to frontend page with email and token as query params
            // For now just return the values so you can copy them for testing
            return Ok(new { email, token });
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<ApiResponseDTO>> ResetPassword([FromBody] ResetPasswordDTO resetPasswordDTO)
        {
            var success = await _authService.ResetPasswordAsync(resetPasswordDTO);
            if (!success) return BadRequest(new ApiResponseDTO { Success = false, Message = "Password reset failed" });
            return Ok(new ApiResponseDTO { Success = true, Message = "Password reset successfully" });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ApiResponseDTO>> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            await _authService.LogoutAsync(userId);
            return Ok(new ApiResponseDTO { Success = true, Message = "Logged out successfully" });
        }
    }
}