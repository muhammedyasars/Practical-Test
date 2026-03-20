using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Interfaces;

namespace TaskManagementSystem.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserContext _userContext;

    public TaskService(ITaskRepository taskRepository, IUserContext userContext)
    {
        _taskRepository = taskRepository;
        _userContext = userContext;
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false,
            OwnerUserId = _userContext.UserId
        };

        await _taskRepository.AddAsync(task);

        return MapToDto(task);
    }

    public async Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) throw new KeyNotFoundException("Task not found");

        if (task.OwnerUserId != _userContext.UserId)
            throw new UnauthorizedAccessException("Only the owner can update this task");

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;

        await _taskRepository.UpdateAsync(task);

        return MapToDto(task);
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        IEnumerable<TaskItem> tasks;

        if (_userContext.IsAdmin)
        {
            tasks = await _taskRepository.GetAllAsync();
        }
        else
        {
            tasks = await _taskRepository.GetByUserIdAsync(_userContext.UserId);
        }

        return tasks.Select(MapToDto);
    }

    public async Task MarkAsCompletedAsync(int id)
    {
        if (!_userContext.IsAdmin)
            throw new UnauthorizedAccessException("Only admins can mark tasks as completed");

        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) throw new KeyNotFoundException("Task not found");

        task.IsCompleted = true;
        await _taskRepository.UpdateAsync(task);
    }

    private static TaskDto MapToDto(TaskItem task) => new TaskDto
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        IsCompleted = task.IsCompleted,
        CreatedAt = task.CreatedAt,
        DueDate = task.DueDate,
        OwnerUserId = task.OwnerUserId
    };
}
