using APIProject.Models.APIProject.Models;
using System.ComponentModel.DataAnnotations;

namespace APIProject.Models
{
    public class Company
    {
        [Key]
        public string? CompanyId { get; set; }

        [Required, MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        public string? RegistrationNumber { get; set; }

        [MaxLength(20)]
        public string? Headquarters { get; set; }

        public int FoundedYear { get; set; }

        public decimal? Revenue { get; set; }

        
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

        public ICollection<CompanyIndustry> CompanyIndustries { get; set; } = new List<CompanyIndustry>();

    }
}
