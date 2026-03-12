using Decisions.MeetingTaskApi.Dtos.Reports;

namespace Decisions.MeetingTaskApi.Services;

public interface IReportService
{
    ReportSummaryResponse GenerateSummary(
        DateOnly startDate,
        DateOnly endDate,
        string? attendeeContains = null,
        Domain.TaskStatus? taskStatus = null);
}