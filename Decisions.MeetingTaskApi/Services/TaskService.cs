using Decisions.MeetingTaskApi.Domain;
using Decisions.MeetingTaskApi.Dtos.Common;
using Decisions.MeetingTaskApi.Dtos.Tasks;
using Decisions.MeetingTaskApi.Infrastructure;
using Decisions.MeetingTaskApi.Repositories;

namespace Decisions.MeetingTaskApi.Services;

public sealed class TaskService(IMeetingRepository meetingRepository, ITaskRepository taskRepository) : ITaskService
{
    private const int MaxPageSize = 200;

    private readonly IMeetingRepository _meetingRepository = meetingRepository;
    private readonly ITaskRepository _taskRepository = taskRepository;

    public Guid Create(TaskCreateRequest request)
    {
        if (!_meetingRepository.Exists(request.MeetingId))
        {
            throw ApiException.BadRequest($"Meeting '{request.MeetingId}' does not exist.");
        }

        var task = new TaskItem
        {
            MeetingId = request.MeetingId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            DueDate = request.DueDate,
            Status = request.Status
        };

        _taskRepository.Add(task);
        return task.Id;
    }

    public void Delete(Guid id)
    {
        if (!_taskRepository.Delete(id))
        {
            throw ApiException.NotFound($"Task '{id}' was not found.");
        }
    }

    public TaskResponse Get(Guid id)
    {
        var task = _taskRepository.Get(id);
        return task is null ? throw ApiException.NotFound($"Task '{id}' was not found.") : task.ToResponse();
    }

    public PagedResponse<TaskResponse> ListByMeetingId(Guid meetingId, int page, int pageSize)
    {
        if (!_meetingRepository.Exists(meetingId))
        {
            throw ApiException.NotFound($"Meeting '{meetingId}' was not found.");
        }

        var (Page, PageSize) = NormalizePaging(page, pageSize);
        var all = _taskRepository.ListByMeetingId(meetingId);
        var items = all
            .Skip((Page - 1) * PageSize)
            .Take(PageSize)
            .Select(t => t.ToResponse())
            .ToArray();

        return new PagedResponse<TaskResponse>
        {
            Items = items,
            Page = Page,
            PageSize = PageSize,
            TotalCount = all.Count
        };
    }

    public void Update(Guid id, TaskUpdateRequest request)
    {
        var task = _taskRepository.Get(id) ?? throw ApiException.NotFound($"Task '{id}' was not found.");
        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.DueDate = request.DueDate;
        task.Status = request.Status;

        _taskRepository.Update(task);
    }

    private static (int Page, int PageSize) NormalizePaging(int page, int pageSize)
    {
        var p = page <= 0 ? 1 : page;
        var ps = pageSize <= 0 ? 50 : pageSize;
        ps = Math.Min(ps, MaxPageSize);
        return (p, ps);
    }
}