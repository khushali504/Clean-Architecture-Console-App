using MediatR;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
{
    private readonly ITaskRepository _repo;
    public CreateTaskCommandHandler(ITaskRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Description cannot be empty");

        var item = new TaskItem
        {
            Description = request.Description.Trim(),
            Priority = request.Priority
        };

        var added = await _repo.AddAsync(item, ct);
        return added.Id;
    }
}