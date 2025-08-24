using System.ComponentModel.DataAnnotations;

namespace APIProject.DTOs
{
    public class CompanyDto
    {
        public string Name { get; set; } = string.Empty;

        public string? RegistrationNumber { get; set; }

        public string? Headquarters { get; set; }

        public int FoundedYear { get; set; }

        public decimal? Revenue { get; set; }
    }
}
