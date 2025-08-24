using System.ComponentModel.DataAnnotations;

namespace APIProject.Models
{
    public class Employee
    {
        [Key]
        public string EmployeeId { get; set; }

        [Required, MaxLength(50)]
        public string EmpName { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? Email { get; set; }
        public decimal Salary { get; set; }

        // Foreign Key 
        public string CompanyId { get; set; }

        // Navigation
        public Company Company { get; set; } = null!;
    }
}
