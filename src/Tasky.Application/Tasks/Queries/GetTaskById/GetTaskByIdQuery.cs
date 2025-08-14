using MediatR;
using Tasky.Domain.Entities;

namespace Tasky.Application.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskItem?>;