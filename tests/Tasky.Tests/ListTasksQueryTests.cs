using FluentAssertions;
using Moq;
using Tasky.Application.Tasks.Queries.ListTasks;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Tests;

public class ListTasksQueryTests
{
    [Fact]
    public async Task Returns_All_Tasks()
    {
        var tasks = new List<TaskItem> { new() { Description = "A" }, new() { Description = "B" } };
        var repo = new Mock<ITaskRepository>();
        repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tasks);

        var handler = new ListTasksQueryHandler(repo.Object);
        var result = await handler.Handle(new ListTasksQuery(), default);

        result.Should().HaveCount(2);
    }
}