using CareTeam.Api.Seed;
using CareTeam.Tests.Fakes;

namespace CareTeam.Tests.Data;

public class SeedDataTests
{
    [Test]
    public async Task Seeding_twice_leaves_ten_participants_each_with_tasks_and_notes()
    {
        var repo = new FakeCareTeamRepository();

        await SeedData.SeedAsync(repo, default);
        var (tasks, notes) = (repo.Tasks.Count, repo.Notes.Count);
        await SeedData.SeedAsync(repo, default);

        Assert.Multiple(() =>
        {
            Assert.That(repo.Participants, Has.Count.EqualTo(10));
            Assert.That(repo.Tasks, Has.Count.EqualTo(tasks));
            Assert.That(repo.Notes, Has.Count.EqualTo(notes));
        });
        foreach (var id in repo.Participants.Keys)
        {
            Assert.That(repo.Tasks.Values.Any(t => t.ParticipantId == id), Is.True);
            Assert.That(repo.Notes.Values.Any(n => n.ParticipantId == id), Is.True);
        }
    }
}
