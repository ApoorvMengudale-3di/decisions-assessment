using System.Collections.Concurrent;
using Decisions.MeetingTaskApi.Domain;

namespace Decisions.MeetingTaskApi.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public void Add(TaskItem task)
    {
        if (!_tasks.TryAdd(task.Id, task))
        {
            throw new InvalidOperationException($"Task '{task.Id}' already exists.");
        }
    }

    public bool Delete(Guid id) => _tasks.TryRemove(id, out _);

    public int DeleteByMeetingId(Guid meetingId)
    {
        var toDelete = _tasks.Values.Where(t => t.MeetingId == meetingId).Select(t => t.Id).ToArray();
        var count = 0;
        foreach (var id in toDelete)
        {
            if (_tasks.TryRemove(id, out _))
            {
                count++;
            }
        }

        return count;
    }

    public TaskItem? Get(Guid id)
    {
        _tasks.TryGetValue(id, out var task);
        return task;
    }

    public IReadOnlyList<TaskItem> ListAll() =>
        [.. _tasks.Values
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.CreatedAt)];

    public IReadOnlyList<TaskItem> ListByMeetingId(Guid meetingId) =>
        [.. _tasks.Values
            .Where(t => t.MeetingId == meetingId)
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.CreatedAt)];

    public void Update(TaskItem task)
    {
        _tasks[task.Id] = task;
    }
}