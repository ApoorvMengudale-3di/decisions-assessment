using Decisions.MeetingTaskApi.Dtos.Common;
using Decisions.MeetingTaskApi.Dtos.Tasks;

namespace Decisions.MeetingTaskApi.Services;

public interface ITaskService
{
    Guid Create(TaskCreateRequest request);
    TaskResponse Get(Guid id);
    PagedResponse<TaskResponse> ListByMeetingId(Guid meetingId, int page, int pageSize);
    void Update(Guid id, TaskUpdateRequest request);
    void Delete(Guid id);
}