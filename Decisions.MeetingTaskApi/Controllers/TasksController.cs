using Decisions.MeetingTaskApi.Dtos.Tasks;
using Decisions.MeetingTaskApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Decisions.MeetingTaskApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    private readonly ITaskService _taskService = taskService;

    [HttpPost]
    public ActionResult<object> Create([FromBody] TaskCreateRequest request)
    {
        var id = _taskService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id }, new { taskId = id });
    }

    [HttpGet("{id:guid}")]
    public ActionResult<TaskResponse> GetById(Guid id)
    {
        return Ok(_taskService.Get(id));
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] TaskUpdateRequest request)
    {
        _taskService.Update(id, request);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        _taskService.Delete(id);
        return NoContent();
    }
}