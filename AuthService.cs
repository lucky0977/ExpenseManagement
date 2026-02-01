using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Domain.Entities;
using ExpenseManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagement.Infrastructure.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            ApplicationDbContext context,
            IEmailService emailService,
            JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _emailService = emailService;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        // ✅ REGISTER
        public async Task RegisterAsync(string email, string password)
        {
            var exists = await _context.Users.AnyAsync(x => x.Email == email);
            if (exists)
                throw new Exception("User already exists");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User(email, passwordHash);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        // ✅ LOGIN
        public async Task<string> LoginAsync(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                throw new Exception("Invalid credentials");
            }

            return _jwtTokenGenerator.GenerateToken(user);
        }

        // 🔐 FORGOT PASSWORD
        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            // Security: do not reveal user existence
            if (user == null)
                return;

            var token = Guid.NewGuid().ToString();

            user.SetPasswordResetToken(token, DateTime.UtcNow.AddMinutes(30));

            await _context.SaveChangesAsync();

            await _emailService.SendPasswordResetEmail(user.Email, token);
        }

        // 🔐 RESET PASSWORD
        public async Task ResetPasswordAsync(string token, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x =>
                x.PasswordResetToken == token &&
                x.PasswordResetTokenExpiry > DateTime.UtcNow);

            if (user == null)
                throw new Exception("Invalid or expired token");

            var hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.ResetPassword(hash);

            await _context.SaveChangesAsync();
        }
    }
}
