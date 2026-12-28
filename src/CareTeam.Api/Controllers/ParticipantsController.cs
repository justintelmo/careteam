using CareTeam.Api.Contracts;
using CareTeam.Api.Models;
using CareTeam.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CareTeam.Api.Controllers;

[ApiController]
[Route("api/participants")]
public sealed class ParticipantsController(ParticipantService participants) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Participant>>> List(CancellationToken ct) =>
        Ok(await participants.ListAsync(ct));

    [HttpGet("{participantId}")]
    public async Task<ActionResult<Participant>> Get(string participantId, CancellationToken ct) =>
        await participants.GetAsync(participantId, ct) is { } participant ? participant : NotFound();

    [HttpPost]
    public async Task<ActionResult<Participant>> Create(CreateParticipantRequest request, CancellationToken ct)
    {
        var participant = await participants.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { participantId = participant.Id }, participant);
    }
}
