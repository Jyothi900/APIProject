using System.ComponentModel.DataAnnotations;

namespace APIProject.DTOs
{
    public class UserDto
    {
        public string Username { get; set; } = string.Empty; 
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string Role { get; set; }
    }
}
