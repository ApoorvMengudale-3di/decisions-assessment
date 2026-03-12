namespace Decisions.MeetingTaskApi.Domain;

public class Meeting
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public List<string> Attendees { get; set; } = [];
}