using Decisions.MeetingTaskApi.Dtos.Meetings;
using Decisions.MeetingTaskApi.Dtos.Tasks;
using Decisions.MeetingTaskApi.Infrastructure;
using Decisions.MeetingTaskApi.Repositories;
using Decisions.MeetingTaskApi.Services;

namespace Decisions.MeetingTaskApi.Tests;

public sealed class ServiceTests
{
    [Fact]
    public void CreateMeeting_WhenEndTimeNotAfterStartTime_ThrowsBadRequest()
    {
        var meetingRepo = new InMemoryMeetingRepository();
        var taskRepo = new InMemoryTaskRepository();
        var meetingService = new MeetingService(meetingRepo, taskRepo);

        var now = DateTimeOffset.UtcNow;
        var req = new MeetingCreateRequest
        {
            Title = "Design Sync",
            Description = "Discuss architecture",
            StartTime = now,
            EndTime = now,
            Attendees = ["a@company.com"]
        };

        var ex = Assert.Throws<ApiException>(() => meetingService.Create(req));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void CreateTask_WhenMeetingDoesNotExist_ThrowsBadRequest()
    {
        var meetingRepo = new InMemoryMeetingRepository();
        var taskRepo = new InMemoryTaskRepository();
        var taskService = new TaskService(meetingRepo, taskRepo);

        var req = new TaskCreateRequest
        {
            Title = "Write minutes",
            Description = "Summarize decisions",
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            MeetingId = Guid.NewGuid(),
            Status = Decisions.MeetingTaskApi.Domain.TaskStatus.Todo
        };

        var ex = Assert.Throws<ApiException>(() => taskService.Create(req));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void DeleteMeeting_DeletesAssociatedTasks()
    {
        var meetingRepo = new InMemoryMeetingRepository();
        var taskRepo = new InMemoryTaskRepository();
        var meetingService = new MeetingService(meetingRepo, taskRepo);
        var taskService = new TaskService(meetingRepo, taskRepo);

        var now = DateTimeOffset.UtcNow;
        var meetingId = meetingService.Create(new MeetingCreateRequest
        {
            Title = "Planning",
            StartTime = now,
            EndTime = now.AddHours(1),
            Attendees = []
        });

        var taskId = taskService.Create(new TaskCreateRequest
        {
            Title = "Create backlog",
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
            MeetingId = meetingId,
            Status = Decisions.MeetingTaskApi.Domain.TaskStatus.Todo
        });

        meetingService.Delete(meetingId);

        var ex = Assert.Throws<ApiException>(() => taskService.Get(taskId));
        Assert.Equal(404, ex.StatusCode);
    }
}