using TaskManagementSystem.Application.DTOs;

namespace TaskManagementSystem.Application.Interfaces;

public interface ITaskService
{
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
    Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto);
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    Task MarkAsCompletedAsync(int id);
}

public interface IUserContext
{
    string UserId { get; }
    string Role { get; }
    bool IsAdmin => Role == "Admin";
}
