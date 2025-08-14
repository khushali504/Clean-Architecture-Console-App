using MediatR;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Application.Tasks.Queries.ListTasks;

public class ListTasksQueryHandler : IRequestHandler<ListTasksQuery, IReadOnlyList<TaskItem>>
{
    private readonly ITaskRepository _repo;
    public ListTasksQueryHandler(ITaskRepository repo) => _repo = repo;

    public Task<IReadOnlyList<TaskItem>> Handle(ListTasksQuery request, CancellationToken ct)
        => _repo.GetAllAsync(ct);
}