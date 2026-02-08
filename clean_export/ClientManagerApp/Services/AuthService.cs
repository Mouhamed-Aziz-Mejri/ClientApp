using ClientManagerApp.Data;
using ClientManagerApp.Models;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;

namespace ClientManagerApp.Services
{
    public class AuthService
    {
        private readonly MongoDbContext _context;

        public AuthService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<User?> RegisterAsync(string email, string password, string fullName)
        {
            var existingUser = await _context.Users
                .Find(u => u.Email == email.ToLower())
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                return null;
            }

            var user = new User
            {
                Email = email.ToLower(),
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.InsertOneAsync(user);
            return user;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _context.Users
                .Find(u => u.Email == email.ToLower())
                .FirstOrDefaultAsync();

            if (user == null || !VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }

            return user;
        }

        public async Task<User?> GetUserByIdAsync(string userId)
        {
            return await _context.Users
                .Find(u => u.Id == userId)
                .FirstOrDefaultAsync();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == storedHash;
        }
    }
}
