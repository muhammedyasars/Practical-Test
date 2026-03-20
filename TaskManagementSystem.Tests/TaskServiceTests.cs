using Moq;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Application.Services;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Interfaces;
using Xunit;

namespace TaskManagementSystem.Tests;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repositoryMock;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repositoryMock = new Mock<ITaskRepository>();
        _userContextMock = new Mock<IUserContext>();
        _service = new TaskService(_repositoryMock.Object, _userContextMock.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_ShouldReturnTaskDto_WithCorrectOwnerId()
    {
        // Arrange
        var userId = "user-123";
        _userContextMock.Setup(x => x.UserId).Returns(userId);
        
        var dto = new CreateTaskDto 
        { 
            Title = "Test Task", 
            Description = "Test Description" 
        };

        // Act
        var result = await _service.CreateTaskAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(userId, result.OwnerUserId);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task MarkAsCompletedAsync_ShouldThrowUnauthorized_WhenUserIsNotAdmin()
    {
        // Arrange
        _userContextMock.Setup(x => x.IsAdmin).Returns(false);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.MarkAsCompletedAsync(1));
    }
}
