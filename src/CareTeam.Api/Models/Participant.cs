namespace CareTeam.Api.Models;

public sealed record Participant
{
    public required string Id { get; init; }
    public required string ParticipantId { get; init; }
    public string Type { get; init; } = DocumentTypes.Participant;
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateOnly DateOfBirth { get; init; }
}
