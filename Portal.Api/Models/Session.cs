using System;
using System.ComponentModel.DataAnnotations;

namespace PortalSystem.Models
{
    public class Session
    {
        [Key] 
        public int Id { get; set; }

        public string? UserId { get; set; }  
        public string? Role { get; set; }     
        public string? Token { get; set; }    // JWT token for login
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime Expiry { get; set; } = DateTime.UtcNow.AddHours(4);
    }
}
