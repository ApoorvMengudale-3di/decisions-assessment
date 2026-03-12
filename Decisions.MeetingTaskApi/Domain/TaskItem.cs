namespace Decisions.MeetingTaskApi.Domain;

public class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid MeetingId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateOnly DueDate { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}