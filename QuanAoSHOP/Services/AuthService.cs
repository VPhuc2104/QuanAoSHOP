using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using QuanAoSHOP.Data;
using QuanAoSHOP.Models;

namespace QuanAoSHOP.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;

        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        public User Authenticate(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return null;
            var hash = ComputeHash(password, user.Salt);
            if (user.PasswordHash == hash) return user;
            return null;
        }

        public User Register(string username, string password, string role = "Staff")
        {
            if (_db.Users.Any(u => u.Username == username)) return null;
            var salt = GenerateSalt();
            var user = new User
            {
                Username = username,
                Salt = salt,
                PasswordHash = ComputeHash(password, salt),
                Role = role
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public bool ChangePassword(int userId, string newPassword)
        {
            var user = _db.Users.Find(userId);
            if (user == null) return false;
            var salt = GenerateSalt();
            user.Salt = salt;
            user.PasswordHash = ComputeHash(newPassword, salt);
            _db.SaveChanges();
            return true;
        }

        private string ComputeHash(string input, string salt)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input + salt);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private string GenerateSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }
    }
}
