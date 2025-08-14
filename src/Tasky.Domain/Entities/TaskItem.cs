namespace Tasky.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsCompleted { get; set; }
    public TaskPriority? Priority { get; set; } // null when feature is off
}