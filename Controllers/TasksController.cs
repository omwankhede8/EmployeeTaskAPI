using System.Security.Claims;
using EmployeeTaskAPI.DTOs;
using EmployeeTaskAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTaskAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")
                ?? throw new UnauthorizedAccessException("User ID claim not found."));

        private string GetUserRole() =>
            User.FindFirstValue(ClaimTypes.Role)
                ?? throw new UnauthorizedAccessException("User role claim not found.");

        /// <summary>
        /// Create a new task for the logged-in user.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTask([FromBody] TaskCreateDto dto)
        {
            var userId = GetUserId();
            var task = await _taskService.CreateTaskAsync(dto, userId);

            return StatusCode(201, new
            {
                Message = "Task created successfully.",
                Task = new
                {
                    task.Id,
                    task.Title,
                    task.Description,
                    task.Status,
                    task.UserId,
                    task.CreatedAt
                }
            });
        }

        /// <summary>
        /// Get all tasks of the logged-in user. Optionally filter by status.
        /// </summary>
        [HttpGet("my-tasks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTasks([FromQuery] string? status = null)
        {
            var userId = GetUserId();
            var tasks = await _taskService.GetMyTasksAsync(userId, status);

            var result = tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.UserId,
                t.CreatedAt
            });

            return Ok(result);
        }

        /// <summary>
        /// Get all tasks. (Admin only) Optionally filter by status.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAllTasks([FromQuery] string? status = null)
        {
            var tasks = await _taskService.GetAllTasksAsync(status);

            var result = tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.UserId,
                AssignedTo = t.User?.Name,
                t.CreatedAt
            });

            return Ok(result);
        }

        /// <summary>
        /// Update a task by ID. Admins can update any task; employees can only update their own.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskUpdateDto dto)
        {
            var userId = GetUserId();
            var role = GetUserRole();

            var task = await _taskService.UpdateTaskAsync(id, dto, userId, role);

            return Ok(new
            {
                Message = "Task updated successfully.",
                Task = new
                {
                    task.Id,
                    task.Title,
                    task.Description,
                    task.Status,
                    task.UserId,
                    task.CreatedAt
                }
            });
        }

        /// <summary>
        /// Delete a task by ID. Admins can delete any task; employees can only delete their own.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = GetUserId();
            var role = GetUserRole();

            await _taskService.DeleteTaskAsync(id, userId, role);
            return Ok(new { Message = $"Task with ID {id} has been deleted successfully." });
        }
    }
}
