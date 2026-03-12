using Decisions.MeetingTaskApi.Domain;

namespace Decisions.MeetingTaskApi.Repositories;

public interface ITaskRepository
{
    TaskItem? Get(Guid id);
    IReadOnlyList<TaskItem> ListByMeetingId(Guid meetingId);
    IReadOnlyList<TaskItem> ListAll();
    void Add(TaskItem task);
    void Update(TaskItem task);
    bool Delete(Guid id);
    int DeleteByMeetingId(Guid meetingId);
}