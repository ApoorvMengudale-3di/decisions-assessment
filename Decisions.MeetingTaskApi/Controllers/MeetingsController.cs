using Decisions.MeetingTaskApi.Dtos.Common;
using Decisions.MeetingTaskApi.Dtos.Meetings;
using Decisions.MeetingTaskApi.Dtos.Tasks;
using Decisions.MeetingTaskApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Decisions.MeetingTaskApi.Controllers;

[ApiController]
[Route("api/meetings")]
public class MeetingsController(IMeetingService meetingService, ITaskService taskService) : ControllerBase
{
    private readonly IMeetingService _meetingService = meetingService;
    private readonly ITaskService _taskService = taskService;

    [HttpPost]
    public ActionResult<object> Create([FromBody] MeetingCreateRequest request)
    {
        var id = _meetingService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id }, new { meetingId = id });
    }

    [HttpGet("{id:guid}")]
    public ActionResult<MeetingResponse> GetById(Guid id)
    {
        return Ok(_meetingService.Get(id));
    }

    [HttpGet]
    public ActionResult<PagedResponse<MeetingResponse>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        return Ok(_meetingService.List(page, pageSize));
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] MeetingUpdateRequest request)
    {
        _meetingService.Update(id, request);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        _meetingService.Delete(id);
        return NoContent();
    }

    [HttpGet("{meetingId:guid}/tasks")]
    public ActionResult<PagedResponse<TaskResponse>> GetTasksByMeetingId(
        Guid meetingId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        return Ok(_taskService.ListByMeetingId(meetingId, page, pageSize));
    }
}