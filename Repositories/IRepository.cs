using System.Collections.Generic;
using System.Threading.Tasks;
using StudentCourseTracker.Models;

namespace StudentCourseTracker.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAllAsync(string uid);
        Task<T> GetByIdAsync(string uid, string id); 

        Task<bool> AddAsync(string uid, T entity);
        Task<bool> UpdateAsync(string uid, T entity);
        Task<bool> DeleteAsync(string uid, string id);
    }
}
