namespace APIProject.Models
{
    public class CompanyIndustry
    {
        public string? CompanyId { get; set; }
        public Company? Company { get; set; }

       
        public string? IndustryId { get; set; }
        public Industry? Industry { get; set; }

        
    }
}
