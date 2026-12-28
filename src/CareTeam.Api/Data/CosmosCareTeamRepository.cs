using System.Net;
using System.Text.Json;
using CareTeam.Api.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CareTeam.Api.Data;

public sealed class CosmosCareTeamRepository(CosmosClient client, IOptions<CosmosOptions> options) : ICareTeamRepository
{
    private readonly Container _container =
        client.GetContainer(options.Value.DatabaseName, options.Value.ContainerName);

    // Cross-partition: there is no single participantId to target. Fine at care-team scale.
    public Task<IReadOnlyList<Participant>> ListParticipantsAsync(CancellationToken ct) =>
        QueryAsync<Participant>(OfType(DocumentTypes.Participant), partition: null, ct);

    public Task<Participant?> GetParticipantAsync(string participantId, CancellationToken ct) =>
        ReadAsync<Participant>(participantId, participantId, p => p.Type == DocumentTypes.Participant, ct);

    public Task SaveParticipantAsync(Participant participant, CancellationToken ct) =>
        UpsertAsync(participant, participant.ParticipantId, ct);

    public Task<IReadOnlyList<CareTask>> ListTasksAsync(string participantId, CareTaskStatus? status, CancellationToken ct)
    {
        var query = status is null
            ? OfType(DocumentTypes.Task)
            : new QueryDefinition("SELECT * FROM c WHERE c.type = @type AND c.status = @status")
                .WithParameter("@type", DocumentTypes.Task)
                .WithParameter("@status", JsonSerializer.SerializeToElement(status.Value).GetString());

        return QueryAsync<CareTask>(query, participantId, ct);
    }

    public Task<CareTask?> GetTaskAsync(string participantId, string taskId, CancellationToken ct) =>
        ReadAsync<CareTask>(participantId, taskId, t => t.Type == DocumentTypes.Task, ct);

    public Task SaveTaskAsync(CareTask task, CancellationToken ct) => UpsertAsync(task, task.ParticipantId, ct);

    public Task<IReadOnlyList<Note>> ListNotesAsync(string participantId, CancellationToken ct) =>
        QueryAsync<Note>(OfType(DocumentTypes.Note), participantId, ct);

    public Task SaveNoteAsync(Note note, CancellationToken ct) => UpsertAsync(note, note.ParticipantId, ct);

    private static QueryDefinition OfType(string type) =>
        new QueryDefinition("SELECT * FROM c WHERE c.type = @type").WithParameter("@type", type);

    private Task UpsertAsync<T>(T document, string participantId, CancellationToken ct) =>
        _container.UpsertItemAsync(document, new PartitionKey(participantId), cancellationToken: ct);

    // Point read by id + partition key: the cheapest operation in Cosmos.
    private async Task<T?> ReadAsync<T>(string participantId, string id, Func<T, bool> isExpectedType, CancellationToken ct)
        where T : class
    {
        try
        {
            T document = await _container.ReadItemAsync<T>(id, new PartitionKey(participantId), cancellationToken: ct);
            return isExpectedType(document) ? document : null;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound && ex.SubStatusCode == 0)
        {
            // Sub-status 0 is "no such item". Anything else (missing container, say) is a real error.
            return null;
        }
    }

    private async Task<IReadOnlyList<T>> QueryAsync<T>(QueryDefinition query, string? partition, CancellationToken ct)
    {
        var requestOptions = new QueryRequestOptions
        {
            PartitionKey = partition is null ? null : new PartitionKey(partition)
        };

        using var iterator = _container.GetItemQueryIterator<T>(query, requestOptions: requestOptions);
        var results = new List<T>();
        while (iterator.HasMoreResults)
            results.AddRange(await iterator.ReadNextAsync(ct));
        return results;
    }
}
