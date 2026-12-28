using CareTeam.Api.Contracts;
using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Api.Services;

// A null result means the participant (or task) doesn't exist.
public sealed class TaskService(ICareTeamRepository repository, TimeProvider clock)
{
    public async Task<IReadOnlyList<CareTask>?> ListAsync(string participantId, CareTaskStatus? status, CancellationToken ct)
    {
        if (await repository.GetParticipantAsync(participantId, ct) is null) return null;

        var tasks = await repository.ListTasksAsync(participantId, status, ct);
        return [.. tasks.OrderBy(t => t.CreatedAt)];
    }

    public async Task<CareTask?> CreateAsync(string participantId, CreateTaskRequest request, CancellationToken ct)
    {
        if (await repository.GetParticipantAsync(participantId, ct) is null) return null;

        var task = new CareTask
        {
            Id = Guid.NewGuid().ToString(),
            ParticipantId = participantId,
            Title = request.Title!,
            Status = CareTaskStatus.Open,
            DueDate = request.DueDate,
            CreatedAt = clock.GetUtcNow()
        };

        await repository.SaveTaskAsync(task, ct);
        return task;
    }

    public async Task<CareTask?> SetStatusAsync(string participantId, string taskId, CareTaskStatus status, CancellationToken ct)
    {
        if (await repository.GetTaskAsync(participantId, taskId, ct) is not { } task) return null;

        var updated = task with { Status = status };
        await repository.SaveTaskAsync(updated, ct);
        return updated;
    }
}
