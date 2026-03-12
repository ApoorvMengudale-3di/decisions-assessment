namespace Decisions.MeetingTaskApi.Dtos.Tasks;

public class TaskResponse
{
    public required Guid Id { get; init; }
    public required Guid MeetingId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required DateOnly DueDate { get; init; }
    public required Domain.TaskStatus Status { get; init; }
}