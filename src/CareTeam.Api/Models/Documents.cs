using System.Text.Json.Serialization;

namespace CareTeam.Api.Models;

// Every document lives in one container, partitioned by ParticipantId.
// Type tells the document kinds apart.
public static class DocumentTypes
{
    public const string Participant = "participant";
    public const string Task = "task";
    public const string Note = "note";
}

[JsonConverter(typeof(JsonStringEnumConverter<CareTaskStatus>))]
public enum CareTaskStatus
{
    [JsonStringEnumMemberName("open")] Open,
    [JsonStringEnumMemberName("done")] Done
}

public sealed record Participant
{
    public required string Id { get; init; }
    public required string ParticipantId { get; init; }
    public string Type { get; init; } = DocumentTypes.Participant;
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateOnly DateOfBirth { get; init; }
}

public sealed record CareTask
{
    public required string Id { get; init; }
    public required string ParticipantId { get; init; }
    public string Type { get; init; } = DocumentTypes.Task;
    public required string Title { get; init; }
    public CareTaskStatus Status { get; init; }
    public DateOnly? DueDate { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed record Note
{
    public required string Id { get; init; }
    public required string ParticipantId { get; init; }
    public string Type { get; init; } = DocumentTypes.Note;
    public required string Author { get; init; }
    public required string Text { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
