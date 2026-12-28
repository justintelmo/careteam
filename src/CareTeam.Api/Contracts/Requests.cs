using System.ComponentModel.DataAnnotations;
using CareTeam.Api.Models;

namespace CareTeam.Api.Contracts;

// Value types are nullable so [Required] can tell "missing" apart from a default value.
public sealed record CreateParticipantRequest
{
    [Required, StringLength(100)] public string? FirstName { get; init; }
    [Required, StringLength(100)] public string? LastName { get; init; }
    [Required] public DateOnly? DateOfBirth { get; init; }
}

public sealed record CreateTaskRequest
{
    [Required, StringLength(200)] public string? Title { get; init; }
    public DateOnly? DueDate { get; init; }
}

public sealed record UpdateTaskStatusRequest
{
    [Required, EnumDataType(typeof(CareTaskStatus))] public CareTaskStatus? Status { get; init; }
}

public sealed record CreateNoteRequest
{
    [Required, StringLength(100)] public string? Author { get; init; }
    [Required, StringLength(4000)] public string? Text { get; init; }
}
