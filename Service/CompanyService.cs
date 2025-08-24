using APIProject.Interface;
using APIProject.Models;

namespace APIProject.Service
{
    public class CompanyService
    {
        private readonly IIndustryAPI<Company> _companyRepo;
        private readonly IOperation<Company> _companyOperation;

        public CompanyService(IIndustryAPI<Company> repo, IOperation<Company> operation)
        {
            _companyRepo = repo;
            _companyOperation = operation;
        }

        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _companyRepo.GetAllAsync();
        }

        public async Task<Company> GetByIdAsync(string id)
        {
            return await _companyRepo.GetByIdAsync(id);
        }

        public async Task<Company> AddAsync(Company company)
        {
            return await _companyRepo.AddAsync(company);
        }

        public async Task<Company> UpdateAsync(Company company)
        {
            return await _companyRepo.UpdateAsync(company);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _companyRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<Company>> SearchByNameAsync(string name)
        {
            return await _companyRepo.SearchByNameAsync(name);
        }
        public async Task<int> CountAsync()
        {
            return await _companyOperation.CountAsync();
        }
    }
}

