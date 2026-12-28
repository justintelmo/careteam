namespace CareTeam.Api.Models;

// Every document lives in one container, partitioned by ParticipantId.
// Type tells the document kinds apart.
public static class DocumentTypes
{
    public const string Participant = "participant";
    public const string Task = "task";
    public const string Note = "note";
}
