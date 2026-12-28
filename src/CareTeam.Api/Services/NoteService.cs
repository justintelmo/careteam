using CareTeam.Api.Contracts;
using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Api.Services;

// A null result means the participant doesn't exist.
public sealed class NoteService(ICareTeamRepository repository, TimeProvider clock)
{
    public async Task<IReadOnlyList<Note>?> ListAsync(string participantId, CancellationToken ct)
    {
        if (await repository.GetParticipantAsync(participantId, ct) is null) return null;

        var notes = await repository.ListNotesAsync(participantId, ct);
        return [.. notes.OrderByDescending(n => n.CreatedAt)];
    }

    public async Task<Note?> CreateAsync(string participantId, CreateNoteRequest request, CancellationToken ct)
    {
        if (await repository.GetParticipantAsync(participantId, ct) is null) return null;

        var note = new Note
        {
            Id = Guid.NewGuid().ToString(),
            ParticipantId = participantId,
            Author = request.Author!,
            Text = request.Text!,
            CreatedAt = clock.GetUtcNow()
        };

        await repository.SaveNoteAsync(note, ct);
        return note;
    }
}
