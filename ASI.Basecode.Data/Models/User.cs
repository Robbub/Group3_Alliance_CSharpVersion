using System;

namespace ASI.Basecode.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime AccountCreated { get; set; }
        public DateTime AccountUpdated { get; set; }
    }
}
