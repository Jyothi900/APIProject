namespace APIProject.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    namespace APIProject.Models
    {
        public class User
        {
            [Key]
            public string? UserId { get; set; }

            [Required, MaxLength(20)]
            public string Username { get; set; } = string.Empty;

            [Required, MaxLength(20)]
            public string Email { get; set; } = string.Empty;
            [Required]
            public string Password { get; set; } = string.Empty; 
            public bool IsActive { get; set; } = true;
            public string? Role { get; set; }

        }
    }

}
