using APIProject.Models.APIProject.Models;

namespace APIProject.Interface
{
    public interface IIndustryAPI<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(string id);

        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(string id);

        Task<IEnumerable<T>> SearchByNameAsync(string name);
    }
    public interface IUser
    {
        Task<User> GetByUsernameAsync(string username);
    }
}

