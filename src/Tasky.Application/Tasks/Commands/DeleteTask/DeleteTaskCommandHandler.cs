    using MediatR;
using Tasky.Domain.Repositories;

namespace Tasky.Application.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly ITaskRepository _repo;
    public DeleteTaskCommandHandler(ITaskRepository repo) => _repo = repo;

    public Task<bool> Handle(DeleteTaskCommand request, CancellationToken ct)
        => _repo.DeleteAsync(request.Id, ct);
}