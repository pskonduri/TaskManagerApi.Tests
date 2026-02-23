using AutoMapper;
using Moq;
using Microsoft.Extensions.Caching.Memory;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories;
using TaskManagerApi.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock;
    private readonly IMapper _mapper;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repoMock = new Mock<ITaskRepository>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<TaskItem, TaskReadDto>();
            cfg.CreateMap<TaskCreateDto, TaskItem>();
            cfg.CreateMap<TaskUpdateDto, TaskItem>();
        });

        _mapper = config.CreateMapper();
        _service = new TaskService(_repoMock.Object, _mapper, new MemoryCache(new MemoryCacheOptions()));
    }

    [Fact]
    public void GetAll_ReturnsMappedDtos()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Test", Description = "Desc" }
        };

        _repoMock.Setup(r => r.GetAll()).Returns(tasks);

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Single(result);
        Assert.Equal("Test", result[0].Title);
    }
}

