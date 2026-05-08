using System.ComponentModel.DataAnnotations;

namespace QuanAoSHOP.Models
{
    // Simple POCO for user. Data annotations removed to avoid extra assembly refs.
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        // Salt for password hashing (base64)
        public string Salt { get; set; }
        public string Role { get; set; } // Admin hoặc Staff
    }
}
