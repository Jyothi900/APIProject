using APIProject.DTOs;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly CompanyService _companyService;

        public CompanyController(CompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
        {
            return Ok(await _companyService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<Company>> GetCompany(string id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null) return NotFound();
            return Ok(company);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateCompany([FromBody] CompanyDto dto)
        {
            var company = new Company
            {
                Name = dto.Name,
                RegistrationNumber = dto.RegistrationNumber,
                Headquarters = dto.Headquarters,
                FoundedYear = dto.FoundedYear,
                Revenue = dto.Revenue
            };

            var newCompany = await _companyService.AddAsync(company); 
            return Ok(newCompany); 
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateCompany(string id, [FromBody] CompanyDto dto)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null) return NotFound();

            company.Name = dto.Name;
            company.RegistrationNumber = dto.RegistrationNumber;
            company.Headquarters = dto.Headquarters;
            company.FoundedYear = dto.FoundedYear;
            company.Revenue = dto.Revenue;

            await _companyService.UpdateAsync(company);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteCompany(string id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null) return NotFound();

            await _companyService.DeleteAsync(id);
            return NoContent();
        }
       
        [HttpGet("search")]
        [Authorize(Roles = "User,Admin,Manager")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> SearchByName(string name)
        {
            var companies = await _companyService.SearchByNameAsync(name);

            if (companies == null || !companies.Any())
                return NotFound("No companies found matching the search term.");

            var dtos = companies.Select(c => new CompanyDto
            {
                Name = c.Name,
                RegistrationNumber = c.RegistrationNumber,
                Headquarters = c.Headquarters,
                FoundedYear = c.FoundedYear,
                Revenue = c.Revenue
            });
            return Ok(dtos);
        }
        [HttpGet("count")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<int>> GetCompanyCount()
        {
            var count = await _companyService.CountAsync();
            return Ok(count);
        }

        
    }
}
