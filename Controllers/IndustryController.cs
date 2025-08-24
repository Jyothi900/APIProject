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
    public class IndustryController : ControllerBase
    {
        private readonly IndustryService _industryService;

        public IndustryController(IndustryService industryService)
        {
            _industryService = industryService;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<Industry>>> GetIndustries()
        {
            var industries = await _industryService.GetAllAsync();
            return Ok(industries);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<Industry>> GetIndustry(string id)
        {
            var industry = await _industryService.GetByIdAsync(id);
            if (industry == null) return NotFound();
            return Ok(industry);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateIndustry([FromBody] IndustryDto dto)
        {
            var industry = new Industry
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt
            };

            var newIndustry = await _industryService.AddAsync(industry); 
            return Ok(newIndustry); 
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateIndustry(string id, [FromBody] IndustryDto dto)
        {
            var industry = await _industryService.GetByIdAsync(id);
            if (industry == null) return NotFound();

            industry.Name = dto.Name;
            industry.Description = dto.Description;
            industry.CreatedAt = dto.CreatedAt;
            industry.UpdatedAt = dto.UpdatedAt;

            await _industryService.UpdateAsync(industry);
            return NoContent();
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteIndustry(string id)
        {
            var industry = await _industryService.GetByIdAsync(id);
            if (industry == null) return NotFound();

            await _industryService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("search")]
        [Authorize(Roles = "Admin,User,Manager")]
        public async Task<ActionResult<IEnumerable<IndustryDto>>> SearchByName([FromQuery] string name)
        {
            var industries = await _industryService.SearchByNameAsync(name);

            if (!industries.Any())
                return NotFound(new { Message = "No industries found with the given name." });

            var dtos = industries.Select(i => new IndustryDto
            {
                Name = i.Name,
                Description = i.Description,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            });

            return Ok(dtos);
        }
        [HttpGet("count")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<int>> GetIndustryCount()
        {
            var count = await _industryService.CountAsync();
            return Ok(count);
        }
    }
}
