using System.ComponentModel.DataAnnotations;

namespace APIProject.Models
{
    public class Industry
    {
        [Key]
        public string? IndustryId { get; set; }

        [Required, MaxLength(15)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(25)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<CompanyIndustry> CompanyIndustries { get; set; } = new List<CompanyIndustry>();

    }
}
