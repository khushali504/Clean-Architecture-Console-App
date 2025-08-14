using System.Collections.Concurrent;
using Tasky.Domain.Entities;
using Tasky.Domain.Repositories;

namespace Tasky.Infrastructure.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _store = new();

    public Task<TaskItem> AddAsync(TaskItem entity, CancellationToken ct = default)
    {
        _store[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_store.TryRemove(id, out _));

    public Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<TaskItem>)_store.Values.OrderBy(t => t.CreatedAtUtc).ToList());

    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _store.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task UpdateAsync(TaskItem entity, CancellationToken ct = default)
    {
        _store[entity.Id] = entity;
        return Task.CompletedTask;
    }
}