using System.ComponentModel.DataAnnotations;

namespace Decisions.MeetingTaskApi.Dtos.Tasks;

public class TaskCreateRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    [Required]
    public required DateOnly DueDate { get; init; }

    [Required]
    public required Guid MeetingId { get; init; }

    public Domain.TaskStatus Status { get; init; } = Domain.TaskStatus.Todo;
}