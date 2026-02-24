using EmployeeTaskAPI.DTOs;
using EmployeeTaskAPI.Models;

namespace EmployeeTaskAPI.Services.Interfaces
{
    public interface ITaskService
    {
        Task<TaskItem> CreateTaskAsync(TaskCreateDto dto, int userId);
        Task<TaskItem> UpdateTaskAsync(int taskId, TaskUpdateDto dto, int userId, string role);
        Task DeleteTaskAsync(int taskId, int userId, string role);
        Task<IEnumerable<TaskItem>> GetMyTasksAsync(int userId, string? status);
        Task<IEnumerable<TaskItem>> GetAllTasksAsync(string? status);
    }
}
