using MediatR;
using Tasky.Domain.Entities;

namespace Tasky.Application.Tasks.Queries.ListTasks;

public record ListTasksQuery() : IRequest<IReadOnlyList<TaskItem>>;