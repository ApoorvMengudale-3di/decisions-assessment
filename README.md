# Decisions: Meeting & Task Management API

This repository contains an ASP.NET Core Web API that supports:

- Meeting CRUD (create, retrieve by id, list, update, delete)
- Task CRUD (create, retrieve by id, update, delete) + list tasks by meeting
- Report generation (meetings + their tasks for a date range)

Data is stored **in-memory** (thread-safe dictionaries) to match the assignment requirements.

## Tech stack

- .NET 8 (ASP.NET Core Web API)
- Swagger / OpenAPI (built-in template)
- xUnit (unit tests)

## How to run

From the repository root:

```bash
dotnet run --project .\Decisions.MeetingTaskApi\
```

Then open Swagger UI at:

- `https://localhost:xxxx/swagger` (port is shown in the console output)

## How to run tests

```bash
dotnet test .\Decisions.Assessment.slnx
```

## API Endpoints

### Meetings

- **Create**: `POST /api/meetings`
- **Get by id**: `GET /api/meetings/{id}`
- **List (paginated)**: `GET /api/meetings?page=1&pageSize=50`
- **Update**: `PUT /api/meetings/{id}`
- **Delete**: `DELETE /api/meetings/{id}`

### Tasks

- **Create**: `POST /api/tasks`
- **Get by id**: `GET /api/tasks/{id}`
- **Update**: `PUT /api/tasks/{id}`
- **Delete**: `DELETE /api/tasks/{id}`
- **List by meeting (paginated)**: `GET /api/meetings/{meetingId}/tasks?page=1&pageSize=50`

### Reports

- **Summary**: `GET /api/reports/summary?startDate=2026-03-01&endDate=2026-03-31`

Optional filters:

- `attendeeContains=alex` (case-insensitive substring match against attendees)
- `taskStatus=Done` (`Todo`, `InProgress`, `Done`, `Cancelled`)

## Example payloads

### Create meeting

```json
{
  "title": "Weekly Sync",
  "description": "Status and blockers",
  "startTime": "2026-03-06T10:00:00+00:00",
  "endTime": "2026-03-06T10:30:00+00:00",
  "attendees": ["alex@company.com", "sam@company.com"]
}
```

### Create task

```json
{
  "title": "Send recap",
  "description": "Email action items",
  "dueDate": "2026-03-07",
  "meetingId": "00000000-0000-0000-0000-000000000000",
  "status": "Todo"
}
```

## Error handling & validation

- **Model validation**: uses DataAnnotations via `[ApiController]` (400 responses for invalid payloads)
- **Business rule validation**:
  - Meeting `EndTime` must be after `StartTime`
  - Creating tasks requires the referenced meeting to exist
- **Not found**: missing meeting/task IDs return 404

## Notes / assumptions / limitations

- In-memory storage means data is lost when the app restarts.
- Deleting a meeting **cascades** and deletes its associated tasks.
- For the report:
  - Meetings are included if their time window overlaps the requested date range (UTC date comparison).
  - Tasks are included if their `DueDate` is within the requested date range (inclusive).

