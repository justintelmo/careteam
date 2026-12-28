using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Tests.Fakes;

public sealed class FakeCareTeamRepository : ICareTeamRepository
{
    public Exception? Failure { get; set; }
    public Dictionary<string, Participant> Participants { get; } = [];
    public Dictionary<string, CareTask> Tasks { get; } = [];
    public Dictionary<string, Note> Notes { get; } = [];

    public Task<IReadOnlyList<Participant>> ListParticipantsAsync(CancellationToken ct) =>
        Failure is null
            ? Task.FromResult<IReadOnlyList<Participant>>([.. Participants.Values])
            : Task.FromException<IReadOnlyList<Participant>>(Failure);

    public Task<Participant?> GetParticipantAsync(string participantId, CancellationToken ct) =>
        Task.FromResult(Participants.GetValueOrDefault(participantId));

    public Task SaveParticipantAsync(Participant participant, CancellationToken ct)
    {
        Participants[participant.Id] = participant;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<CareTask>> ListTasksAsync(string participantId, CareTaskStatus? status, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CareTask>>(
            [.. Tasks.Values.Where(t => t.ParticipantId == participantId && (status is null || t.Status == status))]);

    public Task<CareTask?> GetTaskAsync(string participantId, string taskId, CancellationToken ct) =>
        Task.FromResult(Tasks.GetValueOrDefault(taskId) is { } t && t.ParticipantId == participantId ? t : null);

    public Task SaveTaskAsync(CareTask task, CancellationToken ct)
    {
        Tasks[task.Id] = task;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Note>> ListNotesAsync(string participantId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Note>>([.. Notes.Values.Where(n => n.ParticipantId == participantId)]);

    public Task SaveNoteAsync(Note note, CancellationToken ct)
    {
        Notes[note.Id] = note;
        return Task.CompletedTask;
    }
}
