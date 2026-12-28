using CareTeam.Api.Contracts;
using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Api.Services;

public sealed class ParticipantService(ICareTeamRepository repository)
{
    public async Task<IReadOnlyList<Participant>> ListAsync(CancellationToken ct)
    {
        var participants = await repository.ListParticipantsAsync(ct);
        return [.. participants.OrderBy(p => p.LastName).ThenBy(p => p.FirstName)];
    }

    public Task<Participant?> GetAsync(string participantId, CancellationToken ct) =>
        repository.GetParticipantAsync(participantId, ct);

    public async Task<Participant> CreateAsync(CreateParticipantRequest request, CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString();
        var participant = new Participant
        {
            Id = id,
            ParticipantId = id,
            FirstName = request.FirstName!,
            LastName = request.LastName!,
            DateOfBirth = request.DateOfBirth!.Value
        };

        await repository.SaveParticipantAsync(participant, ct);
        return participant;
    }
}
