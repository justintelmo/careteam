using System.ComponentModel.DataAnnotations;
using CareTeam.Api.Contracts;
using CareTeam.Api.Models;
using CareTeam.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareTeam.Api.Controllers;

[ApiController]
[Route("api/participants/{participantId}/tasks")]
public sealed class TasksController(TaskService tasks) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CareTask>>> List(
        string participantId,
        [FromQuery, EnumDataType(typeof(CareTaskStatus))] CareTaskStatus? status,
        CancellationToken ct) =>
        await tasks.ListAsync(participantId, status, ct) is { } result ? Ok(result) : NotFound();

    [HttpPost]
    public async Task<ActionResult<CareTask>> Create(string participantId, CreateTaskRequest request, CancellationToken ct) =>
        await tasks.CreateAsync(participantId, request, ct) is { } task
            ? CreatedAtAction(nameof(List), new { participantId }, task)
            : NotFound();

    [HttpPatch("{taskId}")]
    public async Task<ActionResult<CareTask>> SetStatus(
        string participantId, string taskId, UpdateTaskStatusRequest request, CancellationToken ct) =>
        await tasks.SetStatusAsync(participantId, taskId, request.Status!.Value, ct) is { } task ? task : NotFound();
}
