using EmployeeTaskAPI.Models;

namespace EmployeeTaskAPI.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId, string? status = null);
        Task<IEnumerable<TaskItem>> GetAllAsync(string? status = null);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task DeleteAsync(TaskItem task);
    }
}
