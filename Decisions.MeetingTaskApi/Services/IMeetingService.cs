using Decisions.MeetingTaskApi.Dtos.Common;
using Decisions.MeetingTaskApi.Dtos.Meetings;

namespace Decisions.MeetingTaskApi.Services;

public interface IMeetingService
{
    Guid Create(MeetingCreateRequest request);
    MeetingResponse Get(Guid id);
    PagedResponse<MeetingResponse> List(int page, int pageSize);
    void Update(Guid id, MeetingUpdateRequest request);
    void Delete(Guid id);
}