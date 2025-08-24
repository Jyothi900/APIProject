using APIProject.Models;
using static APIProject.DTOs.FindDetailsDto;

namespace APIProject.Interface
{
    public interface IFindDetails
    {
        Task<IEnumerable<Company>> SearchCompaniesByIndustryAsync(string industryId);

        Task<IEnumerable<CompanyIdNameDto>> SearchCompaniesByIndustryNameAsync(string industryName);
        Task<IEnumerable<IndustryIdNameDto>> SearchIndustryByCompanyNameAsync(string companyName);

        Task<IEnumerable<Industry>> SearchIndustriesByCompanyAsync(string companyId);

        Task<IEnumerable<Company>> SearchCompaniesByFoundedYearAsync(int year);
        Task<IEnumerable<Company>> SearchCompaniesByHeadquartersAsync(string headquarters);
        Task<IEnumerable<Employee>> SearchEmployeesBySalaryRangeAsync(decimal minimum, decimal maximum);
        Task<IEnumerable<Employee>> SortEmployeesBySalaryAsync(bool descending = false);
        Task<IEnumerable<Company>> SortCompaniesByRevenueAsync(bool descending = false);
    }
}

