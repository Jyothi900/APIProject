using APIProject.Interface;
using APIProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static APIProject.DTOs.FindDetailsDto;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FindDetailsController : ControllerBase
    {
        private readonly IFindDetails _searchService;

        public FindDetailsController(IFindDetails searchService)
        {
            _searchService = searchService;
        }

        [HttpGet("companies/byIndustry/{industryId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesByIndustry(string industryId)
        {
            var companies = await _searchService.SearchCompaniesByIndustryAsync(industryId);
            return Ok(companies);
        }

        [HttpGet("industries/byCompany/{companyId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Industry>>> GetIndustriesByCompany(string companyId)
        {
            var industries = await _searchService.SearchIndustriesByCompanyAsync(companyId);
            return Ok(industries);
        }

        [HttpGet("companies/byFoundedYear/{year}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesByYear(int year)
        {
            var companies = await _searchService.SearchCompaniesByFoundedYearAsync(year);
            return Ok(companies);
        }

        [HttpGet("companies/byHeadquarters")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesByHeadquarters([FromQuery] string headquarters)
        {
            var companies = await _searchService.SearchCompaniesByHeadquartersAsync(headquarters);
            return Ok(companies);
        }

        [HttpGet("employees/bySalaryRange")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesBySalaryRange([FromQuery] decimal minSalary, [FromQuery] decimal maxSalary)
        {
            var employees = await _searchService.SearchEmployeesBySalaryRangeAsync(minSalary, maxSalary);
            return Ok(employees);
        }

        [HttpGet("companies/byIndustryName/{industryName}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<CompanyIdNameDto>>> GetCompaniesByIndustryName(string industryName)
        {
            var companies = await _searchService.SearchCompaniesByIndustryNameAsync(industryName);
            return Ok(companies);
        }

        [HttpGet("industries/byCompanyName/{companyName}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<IndustryIdNameDto>>> GetIndustryByCompanyName(string companyName)
        {
            var industries = await _searchService.SearchIndustryByCompanyNameAsync(companyName);
            return Ok(industries);
        }
        [HttpGet("employees/sortBySalary")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesSortedBySalary([FromQuery] bool descending = false)
        {
            var employees = await _searchService.SortEmployeesBySalaryAsync(descending);
            return Ok(employees);
        }

        [HttpGet("companies/sortByRevenue")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesSortedByRevenue([FromQuery] bool descending = false)
        {
            var companies = await _searchService.SortCompaniesByRevenueAsync(descending);
            return Ok(companies);
        }


    }
}
