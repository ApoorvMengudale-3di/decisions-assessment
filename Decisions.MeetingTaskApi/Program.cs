using Decisions.MeetingTaskApi.Infrastructure;
using Decisions.MeetingTaskApi.Repositories;
using Decisions.MeetingTaskApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMeetingRepository, InMemoryMeetingRepository>();
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

builder.Services.AddSingleton<IMeetingService, MeetingService>();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddSingleton<IReportService, ReportService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
