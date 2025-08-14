using MediatR;
using Tasky.Domain.Repositories;

namespace Tasky.Application.Tasks.Commands.CompleteTask;

public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, bool>
{
    private readonly ITaskRepository _repo;
    public CompleteTaskCommandHandler(ITaskRepository repo) => _repo = repo;

    public async Task<bool> Handle(CompleteTaskCommand request, CancellationToken ct)
    {
        var item = await _repo.GetByIdAsync(request.Id, ct);
        if (item is null) return false;
        item.IsCompleted = true;
        await _repo.UpdateAsync(item, ct);
        return true;
    }
}