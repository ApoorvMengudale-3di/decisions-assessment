using System.Collections.Concurrent;
using Decisions.MeetingTaskApi.Domain;

namespace Decisions.MeetingTaskApi.Repositories;

public class InMemoryMeetingRepository : IMeetingRepository
{
    private readonly ConcurrentDictionary<Guid, Meeting> _meetings = new();

    public void Add(Meeting meeting)
    {
        if (!_meetings.TryAdd(meeting.Id, meeting))
        {
            throw new InvalidOperationException($"Meeting '{meeting.Id}' already exists.");
        }
    }

    public bool Delete(Guid id) => _meetings.TryRemove(id, out _);

    public bool Exists(Guid id) => _meetings.ContainsKey(id);

    public Meeting? Get(Guid id)
    {
        _meetings.TryGetValue(id, out var meeting);
        return meeting;
    }

    public IReadOnlyList<Meeting> List() =>
        [.. _meetings.Values.OrderBy(m => m.StartTime)];

    public void Update(Meeting meeting)
    {
        _meetings[meeting.Id] = meeting;
    }
}