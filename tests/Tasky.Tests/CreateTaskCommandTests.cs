using FluentAssertions;
using Moq;
using Tasky.Application.Tasks.Commands.CreateTask;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Tests;

public class CreateTaskCommandTests
{
    [Fact]
    public async Task Creates_Task_With_Description_And_Optional_Priority()
    {
        var repo = new Mock<ITaskRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        var handler = new CreateTaskCommandHandler(repo.Object);
        var id = await handler.Handle(new CreateTaskCommand("Study CQRS", TaskPriority.High), default);

        id.Should().NotBe(Guid.Empty);
        repo.Verify(r => r.AddAsync(It.Is<TaskItem>(x => x.Description == "Study CQRS" && x.Priority == TaskPriority.High), It.IsAny<CancellationToken>()), Times.Once);
    }
}