using EmployeeTaskAPI.DTOs;
using EmployeeTaskAPI.Models;
using EmployeeTaskAPI.Repositories.Interfaces;
using EmployeeTaskAPI.Services.Interfaces;

namespace EmployeeTaskAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> CreateTaskAsync(TaskCreateDto dto, int userId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await _taskRepository.CreateAsync(task);
        }

        public async Task<TaskItem> UpdateTaskAsync(int taskId, TaskUpdateDto dto, int userId, string role)
        {
            var task = await _taskRepository.GetByIdAsync(taskId)
                ?? throw new KeyNotFoundException($"Task with ID {taskId} not found.");

            // Employees can only update their own tasks
            if (role != "Admin" && task.UserId != userId)
                throw new UnauthorizedAccessException("You are not authorized to update this task.");

            if (dto.Title is not null) task.Title = dto.Title;
            if (dto.Description is not null) task.Description = dto.Description;
            if (dto.Status is not null) task.Status = dto.Status;

            return await _taskRepository.UpdateAsync(task);
        }

        public async Task DeleteTaskAsync(int taskId, int userId, string role)
        {
            var task = await _taskRepository.GetByIdAsync(taskId)
                ?? throw new KeyNotFoundException($"Task with ID {taskId} not found.");

            if (role != "Admin" && task.UserId != userId)
                throw new UnauthorizedAccessException("You are not authorized to delete this task.");

            await _taskRepository.DeleteAsync(task);
        }

        public async Task<IEnumerable<TaskItem>> GetMyTasksAsync(int userId, string? status)
        {
            return await _taskRepository.GetByUserIdAsync(userId, status);
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(string? status)
        {
            return await _taskRepository.GetAllAsync(status);
        }
    }
}
