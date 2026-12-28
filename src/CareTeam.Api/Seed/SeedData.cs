using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Api.Seed;

// Entirely made-up people. Ids and dates are fixed, so seeding again overwrites instead of duplicating.
public static class SeedData
{
    private static readonly (string First, string Last, DateOnly Born)[] People =
    [
        ("Alma", "Testwell", new(1941, 2, 14)),
        ("Bernard", "Sample", new(1938, 7, 3)),
        ("Celia", "Mockford", new(1945, 11, 21)),
        ("Dmitri", "Placeholder", new(1950, 1, 9)),
        ("Edna", "Fixture", new(1936, 5, 30)),
        ("Frank", "Demoson", new(1948, 9, 17)),
        ("Gloria", "Specimen", new(1943, 4, 2)),
        ("Harold", "Stubbs", new(1939, 12, 25)),
        ("Ines", "Fakley", new(1952, 6, 8)),
        ("Julius", "Dummett", new(1947, 8, 12))
    ];

    private static readonly string[] TaskTitles =
    [
        "Schedule podiatry visit", "Check blood pressure weekly", "Review medication list",
        "Arrange transportation to day center", "Dietitian follow-up"
    ];

    private static readonly string[] NoteTexts =
    [
        "Attended the day center. Ate well and joined the group activity.",
        "Reports mild knee pain when walking. Will ask physical therapy to assess.",
        "Family asked about transportation times. Driver schedule shared.",
        "Blood pressure within usual range today.",
        "Sleeping poorly this week. Nurse to follow up."
    ];

    private static readonly DateTimeOffset Epoch = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static async Task SeedAsync(ICareTeamRepository repository, CancellationToken ct)
    {
        for (var i = 0; i < People.Length; i++)
        {
            var (first, last, born) = People[i];
            var id = $"seed-{i + 1:00}";

            await repository.SaveParticipantAsync(new Participant
            {
                Id = id, ParticipantId = id, FirstName = first, LastName = last, DateOfBirth = born
            }, ct);

            // Three tasks (the first already done) and two notes each.
            for (var t = 0; t < 3; t++)
            {
                await repository.SaveTaskAsync(new CareTask
                {
                    Id = $"{id}-task-{t + 1}",
                    ParticipantId = id,
                    Title = TaskTitles[(i + t) % TaskTitles.Length],
                    Status = t == 0 ? CareTaskStatus.Done : CareTaskStatus.Open,
                    DueDate = DateOnly.FromDateTime(Epoch.AddDays(30 + t * 7).Date),
                    CreatedAt = Epoch.AddDays(t)
                }, ct);
            }

            for (var n = 0; n < 2; n++)
            {
                await repository.SaveNoteAsync(new Note
                {
                    Id = $"{id}-note-{n + 1}",
                    ParticipantId = id,
                    Author = n == 0 ? "Demo Nurse" : "Demo Social Worker",
                    Text = NoteTexts[(i + n) % NoteTexts.Length],
                    CreatedAt = Epoch.AddDays(n * 3)
                }, ct);
            }
        }
    }
}
