using APIProject.Data;
using APIProject.DTOs;
using APIProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanyIndustryController : ControllerBase
    {
        private readonly IndustryContext _context;

        public CompanyIndustryController(IndustryContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<CompanyIndustryDto>>> GetAll()
        {
            var data = await _context.CompanyIndustries
                .Include(ci => ci.Company)
                .Include(ci => ci.Industry)
                .Select(ci => new CompanyIndustryDto
                {
                    CompanyId = ci.Company!.CompanyId,
                    IndustryId = ci.Industry!.IndustryId,
                   
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{companyId}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<CompanyIndustry>>> GetByCompany(string companyId)
        {
            var data = await _context.CompanyIndustries
                .Where(ci => ci.CompanyId == companyId)
                .Include(ci => ci.Company)
                .Include(ci => ci.Industry)
                .Select(ci => new CompanyIndustryDto
                {
                    CompanyId = ci.Company!.CompanyId,
                    
                    IndustryId = ci.Industry!.IndustryId,
                   
                })
                .ToListAsync();

            if (!data.Any()) return NotFound();

            return Ok(data);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult> Create([FromBody] CompanyIndustryDto request)
        {
            var exists = await _context.CompanyIndustries
                .AnyAsync(ci => ci.CompanyId == request.CompanyId && ci.IndustryId == request.IndustryId);

            if (exists)
                return BadRequest("This Company is already linked to this Industry.");

            var entity = new CompanyIndustry
            {
                CompanyId = request.CompanyId,
                IndustryId = request.IndustryId
            };

            _context.CompanyIndustries.Add(entity);
            await _context.SaveChangesAsync();

            return Ok("Mapping created successfully.");
        }

        [HttpPut("{companyId}/{oldIndustryId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult> Update(string companyId, string oldIndustryId, [FromBody] string newIndustryId)
        {
            var entity = await _context.CompanyIndustries
                .FirstOrDefaultAsync(ci => ci.CompanyId == companyId && ci.IndustryId == oldIndustryId);

            if (entity == null) return NotFound();

            entity.IndustryId = newIndustryId;
            await _context.SaveChangesAsync();

            return Ok("Mapping updated successfully.");
        }

        [HttpDelete("{companyId}/{industryId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult> Delete(string companyId, string industryId)
        {
            var entity = await _context.CompanyIndustries
                .FirstOrDefaultAsync(ci => ci.CompanyId == companyId && ci.IndustryId == industryId);

            if (entity == null) return NotFound();

            _context.CompanyIndustries.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok("Mapping deleted successfully.");
        }

        [HttpGet("count")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<int>> GetCount()
        {
            var count = await _context.CompanyIndustries.CountAsync();
            return Ok(count);
        }

    }
}
