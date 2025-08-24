using APIProject.Data; // your DbContext
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIProject.Repository
{
    public class IndustryRepository : IIndustryAPI<Industry>,IOperation<Industry>
    {
        private readonly IndustryContext _context;

        public IndustryRepository(IndustryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Industry>> GetAllAsync()
        {
            return await _context.Industries.ToListAsync();
        }

        public async Task<Industry?> GetByIdAsync(string id)
        {
            return await _context.Industries.FindAsync(id);
        }

        public async Task<Industry> AddAsync(Industry industry)
        {
           
            var lastIndustry = await _context.Industries
                .OrderByDescending(i => i.IndustryId)
                .FirstOrDefaultAsync();

            string newId = lastIndustry == null
                ? "IND001"
                : "IND" + (int.Parse(lastIndustry.IndustryId.Substring(3)) + 1).ToString("D3");

            industry.IndustryId = newId;

            await _context.Industries.AddAsync(industry);
            await _context.SaveChangesAsync();
            return industry;
        }

        public async Task<Industry> UpdateAsync(Industry industry)
        {
            _context.Industries.Update(industry);
            await _context.SaveChangesAsync();
            return industry;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var industry = await _context.Industries.FindAsync(id);
            if (industry == null) return false;

            _context.Industries.Remove(industry);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Industry>> SearchByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Industry>();

            var industries = await _context.Industries
                .Where(i => i.Name.Contains(name))
                .Include(i => i.CompanyIndustries)   
                    .ThenInclude(ci => ci.Company)   
                .ToListAsync();

            if (industries == null || industries.Count == 0)
                return new List<Industry>();

            return industries;
        }
        public async Task<int> CountAsync()
        {
            return await _context.Industries.CountAsync();
        }
    }
}

