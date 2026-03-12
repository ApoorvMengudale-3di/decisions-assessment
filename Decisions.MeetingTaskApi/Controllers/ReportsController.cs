using Decisions.MeetingTaskApi.Dtos.Reports;
using Decisions.MeetingTaskApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Decisions.MeetingTaskApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    private readonly IReportService _reportService = reportService;

    [HttpGet("summary")]
    public ActionResult<ReportSummaryResponse> GetSummary(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] string? attendeeContains = null,
        [FromQuery] Domain.TaskStatus? taskStatus = null)
    {
        return Ok(_reportService.GenerateSummary(startDate, endDate, attendeeContains, taskStatus));
    }
}