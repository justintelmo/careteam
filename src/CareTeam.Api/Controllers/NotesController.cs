using CareTeam.Api.Contracts;
using CareTeam.Api.Models;
using CareTeam.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareTeam.Api.Controllers;

[ApiController]
[Route("api/participants/{participantId}/notes")]
public sealed class NotesController(NoteService notes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Note>>> List(string participantId, CancellationToken ct) =>
        await notes.ListAsync(participantId, ct) is { } result ? Ok(result) : NotFound();

    [HttpPost]
    public async Task<ActionResult<Note>> Create(string participantId, CreateNoteRequest request, CancellationToken ct) =>
        await notes.CreateAsync(participantId, request, ct) is { } note
            ? CreatedAtAction(nameof(List), new { participantId }, note)
            : NotFound();
}
