using APIProject.Interface;
using APIProject.Models;
using APIProject.Models.APIProject.Models;

namespace APIProject.Service
{
    public class UserService
    {
        private readonly IIndustryAPI<User> _userRepo;
        private readonly IOperation<User> _userOperation;

        public UserService(IIndustryAPI<User> repo,IOperation<User> operation)
        {
            _userRepo = repo;
            _userOperation = operation;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _userRepo.GetAllAsync();
        }

        public async Task<User> GetByIdAsync(string id)
        {
            return await _userRepo.GetByIdAsync(id);
        }

        public async Task<User> AddAsync(User user)
        {
            return await _userRepo.AddAsync(user);
        }

        public async Task<User> UpdateAsync(User user)
        {
            return await _userRepo.UpdateAsync(user);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _userRepo.DeleteAsync(id);
        }
        public async Task<IEnumerable<User>> SearchByNameAsync(string name)
        {
            return await _userRepo.SearchByNameAsync(name);
        }
        public async Task<int> CountAsync()
        {
            return await _userOperation.CountAsync();
        }
    }
}
