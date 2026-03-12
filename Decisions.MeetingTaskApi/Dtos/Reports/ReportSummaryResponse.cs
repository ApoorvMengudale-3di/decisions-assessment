using Decisions.MeetingTaskApi.Dtos.Meetings;
using Decisions.MeetingTaskApi.Dtos.Tasks;

namespace Decisions.MeetingTaskApi.Dtos.Reports;

public class ReportSummaryResponse
{
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
    public required int MeetingCount { get; init; }
    public required int TaskCount { get; init; }
    public required IReadOnlyList<MeetingWithTasks> Meetings { get; init; }

    public class MeetingWithTasks
    {
        public required MeetingResponse Meeting { get; init; }
        public required IReadOnlyList<TaskResponse> Tasks { get; init; }
    }
}