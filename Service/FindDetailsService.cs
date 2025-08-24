using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using Microsoft.EntityFrameworkCore;
using static APIProject.DTOs.FindDetailsDto;
namespace APIProject.Service
{
    public class FindDetailsService: IFindDetails
    {
        private readonly IndustryContext _context;

        public FindDetailsService(IndustryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Company>> SearchCompaniesByIndustryAsync(string industryId)
        {
            return await _context.Companies
                .Where(c => c.CompanyIndustries.Any(ci => ci.IndustryId == industryId))
                .ToListAsync();
        }
       

        public async Task<IEnumerable<Industry>> SearchIndustriesByCompanyAsync(string companyId)
        {
            return await _context.Industries
                .Where(i => i.CompanyIndustries.Any(ci => ci.CompanyId == companyId))
                .ToListAsync();
        }

        public async Task<IEnumerable<Company>> SearchCompaniesByFoundedYearAsync(int year)
        {
            return await _context.Companies
                .Where(c => c.FoundedYear == year)
                .ToListAsync();
        }

        public async Task<IEnumerable<Company>> SearchCompaniesByHeadquartersAsync(string headquarters)
        {
            return await _context.Companies
                .Where(c => c.Headquarters.ToLower().Contains(headquarters.ToLower()))
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> SearchEmployeesBySalaryRangeAsync(decimal minimum, decimal maximum)
        {
            return await _context.Employees
                .Where(e => e.Salary >= minimum && e.Salary <= maximum)
                .ToListAsync();
        }
        public async Task<IEnumerable<CompanyIdNameDto>> SearchCompaniesByIndustryNameAsync(string industryName)
        {
            return await _context.Companies
                .Where(c => c.CompanyIndustries.Any(ci => ci.Industry.Name.ToLower() == industryName.ToLower()))
                .Select(c => new CompanyIdNameDto
                {
                    CompanyId = c.CompanyId,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<IndustryIdNameDto>> SearchIndustryByCompanyNameAsync(string companyName)
        {
            return await _context.Industries
                .Where(i => i.CompanyIndustries.Any(ci => ci.Company.Name.ToLower() == companyName.ToLower()))
                .Select(i => new IndustryIdNameDto
                {
                    IndustryId = i.IndustryId, 
                    Name = i.Name
                })
                .ToListAsync();
        }
        // Sort employees by salary (ascending or descending)
        public async Task<IEnumerable<Employee>> SortEmployeesBySalaryAsync(bool descending = false)
        {
            if (descending)
            {
                return await _context.Employees
                    .OrderByDescending(e => e.Salary)
                    .ToListAsync();
            }
            else
            {
                return await _context.Employees
                    .OrderBy(e => e.Salary)
                    .ToListAsync();
            }
        }

        // Sort companies by revenue (ascending or descending)
        public async Task<IEnumerable<Company>> SortCompaniesByRevenueAsync(bool descending = false)
        {
            if (descending)
            {
                return await _context.Companies
                    .OrderByDescending(c => c.Revenue)
                    .ToListAsync();
            }
            else
            {
                return await _context.Companies
                    .OrderBy(c => c.Revenue)
                    .ToListAsync();
            }
        }



    }
}
