namespace APIProject.DTOs
{
    public class FindDetailsDto
    {
        public class CompanyIdNameDto
        {
            public string? CompanyId { get; set; }
            public string? Name { get; set; }
        }

        public class IndustryIdNameDto
        {
            public string? IndustryId { get; set; } 
            public string? Name { get; set; }
        }

    }
}
