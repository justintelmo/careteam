namespace CareTeam.Api.Models;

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
