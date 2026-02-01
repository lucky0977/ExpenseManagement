namespace ExpenseManagement.Domain.Entities
{
    public class User
    {
        // EF Core requirement
        private User() { }

        public User(string email, string passwordHash)
        {
            Email = email;
            PasswordHash = passwordHash;
            Role = "User";
            CreatedAt = DateTime.UtcNow;
        }

        public Guid Id { get; private set; }

        public string Email { get; private set; } = default!;
        public string PasswordHash { get; private set; } = default!;

        public string Role { get; private set; } = "User";

        public DateTime CreatedAt { get; private set; }

        public string? PasswordResetToken { get; private set; }
        public DateTime? PasswordResetTokenExpiry { get; private set; }

        // 🔐 Domain behavior methods

        public void SetPasswordResetToken(string token, DateTime expiry)
        {
            PasswordResetToken = token;
            PasswordResetTokenExpiry = expiry;
        }

        public void ResetPassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
            PasswordResetToken = null;
            PasswordResetTokenExpiry = null;
        }
    }
}
