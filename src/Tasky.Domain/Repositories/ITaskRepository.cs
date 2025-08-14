using Tasky.Domain.Entities;

namespace Tasky.Domain.Repositories;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem entity, CancellationToken ct = default);
    Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task UpdateAsync(TaskItem entity, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}