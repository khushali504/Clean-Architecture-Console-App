using MediatR;

namespace Tasky.Application.Tasks.Commands.CompleteTask;

public record CompleteTaskCommand(Guid Id) : IRequest<bool>;