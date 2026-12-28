using CareTeam.Api.Contracts;
using CareTeam.Api.Models;
using CareTeam.Api.Services;
using CareTeam.Tests.Fakes;

namespace CareTeam.Tests.Services;

public class ServiceTests
{
    private static readonly DateTimeOffset Start = new(2026, 1, 5, 9, 0, 0, TimeSpan.Zero);

    private FakeCareTeamRepository _repo = null!;
    private FixedTimeProvider _clock = null!;
    private ParticipantService _participants = null!;
    private TaskService _tasks = null!;
    private NoteService _notes = null!;

    [SetUp]
    public void SetUp()
    {
        _repo = new FakeCareTeamRepository();
        _clock = new FixedTimeProvider(Start);
        _participants = new ParticipantService(_repo);
        _tasks = new TaskService(_repo, _clock);
        _notes = new NoteService(_repo, _clock);
    }

    private Task<Participant> AddParticipant(string last = "Lovelace", string first = "Ada") =>
        _participants.CreateAsync(
            new CreateParticipantRequest { FirstName = first, LastName = last, DateOfBirth = new DateOnly(1945, 3, 2) },
            default);

    [Test]
    public async Task Create_participant_uses_its_id_as_partition_key()
    {
        var created = await AddParticipant();

        Assert.That(created.ParticipantId, Is.EqualTo(created.Id));
        Assert.That(await _participants.GetAsync(created.Id, default), Is.EqualTo(created));
    }

    [Test]
    public async Task List_participants_sorts_by_last_then_first_name()
    {
        await AddParticipant("Turing", "Alan");
        await AddParticipant("Hopper", "Grace");
        await AddParticipant("Hopper", "Alice");

        var names = (await _participants.ListAsync(default)).Select(p => $"{p.FirstName} {p.LastName}");

        Assert.That(names, Is.EqualTo(new[] { "Alice Hopper", "Grace Hopper", "Alan Turing" }));
    }

    [Test]
    public async Task Unknown_participant_returns_null_and_writes_nothing()
    {
        var task = await _tasks.CreateAsync("nope", new CreateTaskRequest { Title = "x" }, default);
        var note = await _notes.CreateAsync("nope", new CreateNoteRequest { Author = "a", Text = "t" }, default);

        Assert.Multiple(() =>
        {
            Assert.That(task, Is.Null);
            Assert.That(note, Is.Null);
            Assert.That(_repo.Tasks, Is.Empty);
            Assert.That(_repo.Notes, Is.Empty);
        });
        Assert.That(await _tasks.ListAsync("nope", null, default), Is.Null);
        Assert.That(await _notes.ListAsync("nope", default), Is.Null);
    }

    [Test]
    public async Task New_task_is_open_and_stamped_with_the_clock()
    {
        var p = await AddParticipant();

        var task = await _tasks.CreateAsync(p.Id, new CreateTaskRequest { Title = "Schedule podiatry" }, default);

        Assert.That(task!.Status, Is.EqualTo(CareTaskStatus.Open));
        Assert.That(task.CreatedAt, Is.EqualTo(Start));
    }

    [Test]
    public async Task List_tasks_can_filter_to_open()
    {
        var p = await AddParticipant();
        var done = await _tasks.CreateAsync(p.Id, new CreateTaskRequest { Title = "a" }, default);
        await _tasks.CreateAsync(p.Id, new CreateTaskRequest { Title = "b" }, default);
        await _tasks.SetStatusAsync(p.Id, done!.Id, CareTaskStatus.Done, default);

        var open = await _tasks.ListAsync(p.Id, CareTaskStatus.Open, default);

        Assert.That(open!.Select(t => t.Title), Is.EqualTo(new[] { "b" }));
    }

    [Test]
    public async Task Set_status_on_another_participants_task_returns_null()
    {
        var owner = await AddParticipant();
        var other = await AddParticipant("Hopper", "Grace");
        var task = await _tasks.CreateAsync(owner.Id, new CreateTaskRequest { Title = "a" }, default);

        var result = await _tasks.SetStatusAsync(other.Id, task!.Id, CareTaskStatus.Done, default);

        Assert.That(result, Is.Null);
        Assert.That(_repo.Tasks[task.Id].Status, Is.EqualTo(CareTaskStatus.Open));
    }

    [Test]
    public async Task Notes_are_listed_newest_first()
    {
        var p = await AddParticipant();
        await _notes.CreateAsync(p.Id, new CreateNoteRequest { Author = "RN", Text = "older" }, default);
        _clock.Now = Start.AddHours(1);
        await _notes.CreateAsync(p.Id, new CreateNoteRequest { Author = "RN", Text = "newer" }, default);

        var notes = await _notes.ListAsync(p.Id, default);

        Assert.That(notes!.Select(n => n.Text), Is.EqualTo(new[] { "newer", "older" }));
    }
}
