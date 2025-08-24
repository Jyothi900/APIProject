using APIProject.Interface;
using APIProject.Models;

namespace APIProject.Service
{
    public class IndustryService
    {
        private readonly IIndustryAPI<Industry> _industryRepo;
        private readonly IOperation<Industry> _industryOperation;

        public IndustryService(IIndustryAPI<Industry> repo,IOperation<Industry>operation)
        {
            _industryRepo = repo;
            _industryOperation = operation;
        }

        public async Task<IEnumerable<Industry>> GetAllAsync()
        {
            return await _industryRepo.GetAllAsync();
        }

        public async Task<Industry> GetByIdAsync(string id)
        {
            return await _industryRepo.GetByIdAsync(id);
        }

        public async Task<Industry> AddAsync(Industry industry)
        {
            return await _industryRepo.AddAsync(industry);
        }

        public async Task<Industry> UpdateAsync(Industry industry)
        {
            return await _industryRepo.UpdateAsync(industry);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _industryRepo.DeleteAsync(id);
        }
        public async Task<IEnumerable<Industry>> SearchByNameAsync(string name)
        {
            return await _industryRepo.SearchByNameAsync(name);
        }
        public async Task<int> CountAsync()
        {
            return await _industryOperation.CountAsync();
        }
    }
}

