using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using APIProject.Data;

namespace APIProject.Repository
{
    public class CompanyRepository : IIndustryAPI<Company>,IOperation<Company>
    {
        private readonly IndustryContext _context;

        public CompanyRepository(IndustryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _context.Companies.ToListAsync();
        }

        public async Task<Company?> GetByIdAsync(string id)
        {
            return await _context.Companies.FindAsync(id);
        }

        public async Task<Company> AddAsync(Company entity)
        {
            var lastCompany = await _context.Companies
                .OrderByDescending(c => c.CompanyId)
                .FirstOrDefaultAsync();

            string newId = lastCompany == null
                ? "COM001"
                : "COM" + (int.Parse(lastCompany.CompanyId.Substring(3)) + 1).ToString("D3");

            var company = new Company
            {
                CompanyId = newId,
                Name = entity.Name,
                RegistrationNumber = entity.RegistrationNumber,
                Headquarters = entity.Headquarters,
                FoundedYear = entity.FoundedYear,
                Revenue = entity.Revenue
            };

            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company> UpdateAsync(Company entity)
        {
            _context.Companies.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return false;

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Company>> SearchByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Company>();

            var companies = await _context.Companies
                .Where(c => c.Name.Contains(name))   
                .Include(c => c.CompanyIndustries!)  
                    .ThenInclude(ci => ci.Industry)  
                .ToListAsync();

            if (companies == null || companies.Count == 0)
            {
                return new List<Company>(); 
            }

            return companies;
        }
        public async Task<int> CountAsync()
        {
            return await _context.Companies.CountAsync();
        }

    }
}
