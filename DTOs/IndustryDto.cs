using System.ComponentModel.DataAnnotations;

namespace APIProject.DTOs
{
    public class IndustryDto
    {
        public string Name { get; set; } = string.Empty;

     
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
    }
}
