using Decisions.MeetingTaskApi.Domain;
using Decisions.MeetingTaskApi.Dtos.Common;
using Decisions.MeetingTaskApi.Dtos.Meetings;
using Decisions.MeetingTaskApi.Infrastructure;
using Decisions.MeetingTaskApi.Repositories;

namespace Decisions.MeetingTaskApi.Services;

public class MeetingService(IMeetingRepository meetingRepository, ITaskRepository taskRepository) : IMeetingService
{
    private const int MaxPageSize = 200;

    private readonly IMeetingRepository _meetingRepository = meetingRepository;
    private readonly ITaskRepository _taskRepository = taskRepository;

    public Guid Create(MeetingCreateRequest request)
    {
        ValidateMeetingTimes(request.StartTime, request.EndTime);

        var meeting = new Meeting
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Attendees = NormalizeAttendees(request.Attendees)
        };

        _meetingRepository.Add(meeting);
        return meeting.Id;
    }

    public void Delete(Guid id)
    {
        if (!_meetingRepository.Delete(id))
        {
            throw ApiException.NotFound($"Meeting '{id}' was not found.");
        }

        _taskRepository.DeleteByMeetingId(id);
    }

    public MeetingResponse Get(Guid id)
    {
        var meeting = _meetingRepository.Get(id);
        return meeting is null ? throw ApiException.NotFound($"Meeting '{id}' was not found.") : meeting.ToResponse();
    }

    public PagedResponse<MeetingResponse> List(int page, int pageSize)
    {
        var (Page, PageSize) = NormalizePaging(page, pageSize);
        var all = _meetingRepository.List();
        var items = all
            .Skip((Page - 1) * PageSize)
            .Take(PageSize)
            .Select(m => m.ToResponse())
            .ToArray();

        return new PagedResponse<MeetingResponse>
        {
            Items = items,
            Page = Page,
            PageSize = PageSize,
            TotalCount = all.Count
        };
    }

    public void Update(Guid id, MeetingUpdateRequest request)
    {
        ValidateMeetingTimes(request.StartTime, request.EndTime);

        var meeting = _meetingRepository.Get(id) ?? throw ApiException.NotFound($"Meeting '{id}' was not found.");
        meeting.Title = request.Title.Trim();
        meeting.Description = request.Description?.Trim();
        meeting.StartTime = request.StartTime;
        meeting.EndTime = request.EndTime;
        meeting.Attendees = NormalizeAttendees(request.Attendees);

        _meetingRepository.Update(meeting);
    }

    private static void ValidateMeetingTimes(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            throw ApiException.BadRequest("Meeting end time must be after start time.");
        }
    }

    private static List<string> NormalizeAttendees(IEnumerable<string> attendees)
    {
        return [.. attendees
            .Select(a => (a ?? string.Empty).Trim())
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private static (int Page, int PageSize) NormalizePaging(int page, int pageSize)
    {
        var p = page <= 0 ? 1 : page;
        var ps = pageSize <= 0 ? 50 : pageSize;
        ps = Math.Min(ps, MaxPageSize);
        return (p, ps);
    }
}