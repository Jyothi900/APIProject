using APIProject.Interface;
using APIProject.Models;

namespace APIProject.Service
{
    public class EmployeeService
    {
        private readonly IIndustryAPI<Employee> _employeeRepo;
        private readonly IOperation<Employee> _employeeOperation;

        public EmployeeService(IIndustryAPI<Employee> repo,IOperation<Employee>operation)
        {
            _employeeRepo = repo;
            _employeeOperation = operation;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _employeeRepo.GetAllAsync();
        }

        public async Task<Employee> GetByIdAsync(string id)
        {
            return await _employeeRepo.GetByIdAsync(id);
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
            return await _employeeRepo.AddAsync(employee);
        }

        public async Task<Employee> UpdateAsync(Employee employee)
        {
            return await _employeeRepo.UpdateAsync(employee);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _employeeRepo.DeleteAsync(id);
        }
        public async Task<IEnumerable<Employee>> SearchByNameAsync(string name)
        {
            return await _employeeRepo.SearchByNameAsync(name);
        }
        public async Task<int> CountAsync()
        {
            return await _employeeOperation.CountAsync();
        }

    }
}

