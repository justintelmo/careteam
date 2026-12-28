namespace CareTeam.Api.Models;

public sealed record Note
{
    public required string Id { get; init; }
    public required string ParticipantId { get; init; }
    public string Type { get; init; } = DocumentTypes.Note;
    public required string Author { get; init; }
    public required string Text { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
