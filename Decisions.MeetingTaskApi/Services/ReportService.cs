using Decisions.MeetingTaskApi.Dtos.Reports;
using Decisions.MeetingTaskApi.Infrastructure;
using Decisions.MeetingTaskApi.Repositories;

namespace Decisions.MeetingTaskApi.Services;

public sealed class ReportService(IMeetingRepository meetingRepository, ITaskRepository taskRepository) : IReportService
{
    private readonly IMeetingRepository _meetingRepository = meetingRepository;
    private readonly ITaskRepository _taskRepository = taskRepository;

    public ReportSummaryResponse GenerateSummary(
        DateOnly startDate,
        DateOnly endDate,
        string? attendeeContains = null,
        Domain.TaskStatus? taskStatus = null)
    {
        if (endDate < startDate)
        {
            throw ApiException.BadRequest("Report endDate must be on/after startDate.");
        }

        var normalizedAttendee = string.IsNullOrWhiteSpace(attendeeContains)
            ? null
            : attendeeContains.Trim();

        var meetings = _meetingRepository.List()
            .Where(m =>
            {
                var start = DateOnly.FromDateTime(m.StartTime.UtcDateTime);
                var end = DateOnly.FromDateTime(m.EndTime.UtcDateTime);
                var overlaps = start <= endDate && end >= startDate;

                if (!overlaps)
                {
                    return false;
                }

                if (normalizedAttendee is null)
                {
                    return true;
                }

                return m.Attendees.Any(a => a.Contains(normalizedAttendee, StringComparison.OrdinalIgnoreCase));
            })
            .ToArray();

        var allTasks = _taskRepository.ListAll();

        var meetingWithTasks = meetings
            .Select(m =>
            {
                var tasks = allTasks
                    .Where(t =>
                        t.MeetingId == m.Id &&
                        t.DueDate >= startDate &&
                        t.DueDate <= endDate &&
                        (taskStatus is null || t.Status == taskStatus))
                    .Select(t => t.ToResponse())
                    .ToArray();

                return new ReportSummaryResponse.MeetingWithTasks
                {
                    Meeting = m.ToResponse(),
                    Tasks = tasks
                };
            })
            .ToArray();

        var taskCount = meetingWithTasks.Sum(x => x.Tasks.Count);

        return new ReportSummaryResponse
        {
            StartDate = startDate,
            EndDate = endDate,
            MeetingCount = meetings.Length,
            TaskCount = taskCount,
            Meetings = meetingWithTasks
        };
    }
}

