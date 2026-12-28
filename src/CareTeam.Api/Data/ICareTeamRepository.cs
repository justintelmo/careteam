using CareTeam.Api.Models;

namespace CareTeam.Api.Data;

public interface ICareTeamRepository
{
    Task<IReadOnlyList<Participant>> ListParticipantsAsync(CancellationToken ct);
    Task<Participant?> GetParticipantAsync(string participantId, CancellationToken ct);
    Task SaveParticipantAsync(Participant participant, CancellationToken ct);

    Task<IReadOnlyList<CareTask>> ListTasksAsync(string participantId, CareTaskStatus? status, CancellationToken ct);
    Task<CareTask?> GetTaskAsync(string participantId, string taskId, CancellationToken ct);
    Task SaveTaskAsync(CareTask task, CancellationToken ct);

    Task<IReadOnlyList<Note>> ListNotesAsync(string participantId, CancellationToken ct);
    Task SaveNoteAsync(Note note, CancellationToken ct);
}
