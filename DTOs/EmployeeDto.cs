using System.ComponentModel.DataAnnotations;

namespace APIProject.DTOs
{
    public class EmployeeDto
    {
        public string EmpName { get; set; } = string.Empty; 
        public string? Email { get; set; }
        public decimal Salary { get; set; }
        public string CompanyId { get; set; }
    }
}
