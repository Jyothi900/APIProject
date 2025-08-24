using APIProject.Data;
using APIProject.Interface;
using APIProject.Models;
using APIProject.Models.APIProject.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIProject.Repository
{
    public class UserRepository : IIndustryAPI<User>, IUser,IOperation<User>
    {
        private readonly IndustryContext _context;

        public UserRepository(IndustryContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                                 .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> AddAsync(User entity)
        {
            var lastUser = await _context.Users
                .OrderByDescending(u => u.UserId)
                .FirstOrDefaultAsync();

            string newId = lastUser == null
                ? "USE001"
                : "USE" + (int.Parse(lastUser.UserId.Substring(3)) + 1).ToString("D3");

            var user = new User
            {
                UserId = newId,
                Username = entity.Username,
                Email = entity.Email,
                Password = entity.Password,
                Role = entity.Role,
                IsActive = entity.IsActive
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User entity)
        {
            _context.Users.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<User>> SearchByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<User>();

            var users = await _context.Users
                .Where(u => u.Username.Contains(name))
                .ToListAsync();

            if (users == null || users.Count == 0)
            {
                return new List<User>();
            }

            return users;
        }
        public async Task<int> CountAsync()
        {
            return await _context.Companies.CountAsync();
        }
    }
}

