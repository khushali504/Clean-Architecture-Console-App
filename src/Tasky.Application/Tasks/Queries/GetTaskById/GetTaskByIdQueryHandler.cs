using MediatR;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskItem?>
{
    private readonly ITaskRepository _repo;
    public GetTaskByIdQueryHandler(ITaskRepository repo) => _repo = repo;

    public Task<TaskItem?> Handle(GetTaskByIdQuery request, CancellationToken ct)
        => _repo.GetByIdAsync(request.Id, ct);
}