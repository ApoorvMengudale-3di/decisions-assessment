using Decisions.MeetingTaskApi.Domain;
using Decisions.MeetingTaskApi.Dtos.Meetings;
using Decisions.MeetingTaskApi.Dtos.Tasks;

namespace Decisions.MeetingTaskApi.Services;

internal static class Mapping
{
    public static MeetingResponse ToResponse(this Meeting meeting) =>
        new()
        {
            Id = meeting.Id,
            Title = meeting.Title,
            Description = meeting.Description,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime,
            Attendees = meeting.Attendees.AsReadOnly()
        };

    public static TaskResponse ToResponse(this TaskItem task) =>
        new()
        {
            Id = task.Id,
            MeetingId = task.MeetingId,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status
        };
}