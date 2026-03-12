using System.ComponentModel.DataAnnotations;

namespace Decisions.MeetingTaskApi.Dtos.Meetings;

public class MeetingUpdateRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    [Required]
    public required DateTimeOffset StartTime { get; init; }

    [Required]
    public required DateTimeOffset EndTime { get; init; }

    public List<string> Attendees { get; init; } = [];
}