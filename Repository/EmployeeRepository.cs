using APIProject.Data; 
using APIProject.Interface;
using APIProject.Models;
using APIProject.Models.APIProject.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIProject.Repository
{
    public class EmployeeRepository : IIndustryAPI<Employee>,IOperation<Employee>       
    {
        private readonly IndustryContext _context;

        public EmployeeRepository(IndustryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(string id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
           
            var lastEmployee = await _context.Employees
                .OrderByDescending(e => e.EmployeeId)
                .FirstOrDefaultAsync();

           
            string newId = lastEmployee == null
                ? "EMP001"
                : "EMP" + (int.Parse(lastEmployee.EmployeeId.Substring(3)) + 1).ToString("D3");

            employee.EmployeeId = newId;

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee> UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Employee>> SearchByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Employee>();

            var employees = await _context.Employees
                .Where(e => e.EmpName.Contains(name))  
                .Include(e => e.Company)                
                .ToListAsync();

            if (employees == null || employees.Count == 0)
            {
                return new List<Employee>(); 
            }

            return employees;
        }
        public async Task<int> CountAsync()
        {
            return await _context.Employees.CountAsync();
        }

    }
}
