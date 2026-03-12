using Decisions.MeetingTaskApi.Domain;

namespace Decisions.MeetingTaskApi.Repositories;

public interface IMeetingRepository
{
    Meeting? Get(Guid id);
    IReadOnlyList<Meeting> List();
    void Add(Meeting meeting);
    void Update(Meeting meeting);
    bool Delete(Guid id);
    bool Exists(Guid id);
}