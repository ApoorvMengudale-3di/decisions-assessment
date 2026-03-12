namespace Decisions.MeetingTaskApi.Dtos.Meetings;

public class MeetingResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required DateTimeOffset StartTime { get; init; }
    public required DateTimeOffset EndTime { get; init; }
    public required IReadOnlyList<string> Attendees { get; init; }
}