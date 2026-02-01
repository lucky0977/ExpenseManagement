using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Application.DTOs.Auth;

using Microsoft.AspNetCore.Mvc;

namespace ExpenseManagement.API.Controllers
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

        // ✅ REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            await _authService.RegisterAsync(
                request.Email,
                request.Password);

            return Ok(new { message = "User registered successfully" });
        }

        // ✅ LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var token = await _authService.LoginAsync(
                request.Email,
                request.Password);

            return Ok(new { token });
        }

        // ✅ FORGOT PASSWORD
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromQuery] string email)
        {
            await _authService.ForgotPasswordAsync(email);
            return Ok(new { message = "Password reset email sent" });
        }

        // ✅ RESET PASSWORD
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromQuery] string token,
            [FromQuery] string newPassword)
        {
            await _authService.ResetPasswordAsync(token, newPassword);
            return Ok(new { message = "Password reset successful" });
        }
    }
}
