using MediatR;
using Tasky.Domain.Entities;

namespace Tasky.Application.Tasks.Commands.CreateTask;

public record CreateTaskCommand(string Description, TaskPriority? Priority) : IRequest<Guid>;