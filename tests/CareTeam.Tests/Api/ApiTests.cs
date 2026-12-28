using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CareTeam.Api.Data;
using CareTeam.Tests.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CareTeam.Tests.Api;

// Boots the real app in memory, with only the repository swapped out.
public class ApiTests
{
    private FakeCareTeamRepository _repo = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _repo = new FakeCareTeamRepository();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Cosmos:AccountEndpoint", "https://unused.invalid/");
            builder.UseSetting("Cors:AllowedOrigins:0", "https://web.example");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ICareTeamRepository>();
                services.AddSingleton<ICareTeamRepository>(_repo);
            });
        });
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    private async Task<string> CreateParticipant()
    {
        var response = await _client.PostAsJsonAsync("/api/participants",
            new { firstName = "Ada", lastName = "Lovelace", dateOfBirth = "1945-03-02" });
        response.EnsureSuccessStatusCode();
        return (await Json(response)).GetProperty("id").GetString()!;
    }

    private static async Task AssertProblem(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.That(response.StatusCode, Is.EqualTo(status));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That((await Json(response)).GetProperty("status").GetInt32(), Is.EqualTo((int)status));
    }

    [Test]
    public async Task Created_participant_can_be_fetched_from_its_location_and_listed()
    {
        var created = await _client.PostAsJsonAsync("/api/participants",
            new { firstName = "Ada", lastName = "Lovelace", dateOfBirth = "1945-03-02" });

        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var fetched = await Json(await _client.GetAsync(created.Headers.Location));
        Assert.That(fetched.GetProperty("lastName").GetString(), Is.EqualTo("Lovelace"));
        var list = await Json(await _client.GetAsync("/api/participants"));
        Assert.That(list.GetArrayLength(), Is.EqualTo(1));
    }

    [Test]
    public async Task Task_can_be_added_completed_and_filtered_out_of_open()
    {
        var pid = await CreateParticipant();
        var created = await _client.PostAsJsonAsync($"/api/participants/{pid}/tasks", new { title = "Check BP" });
        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var task = await Json(created);
        Assert.That(task.GetProperty("status").GetString(), Is.EqualTo("open"));

        var patched = await _client.PatchAsJsonAsync(
            $"/api/participants/{pid}/tasks/{task.GetProperty("id").GetString()}", new { status = "done" });

        Assert.That((await Json(patched)).GetProperty("status").GetString(), Is.EqualTo("done"));
        var open = await Json(await _client.GetAsync($"/api/participants/{pid}/tasks?status=open"));
        Assert.That(open.GetArrayLength(), Is.Zero);
    }

    [Test]
    public async Task Note_can_be_added_and_listed()
    {
        var pid = await CreateParticipant();

        var created = await _client.PostAsJsonAsync($"/api/participants/{pid}/notes",
            new { author = "RN", text = "Stable." });

        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var notes = await Json(await _client.GetAsync($"/api/participants/{pid}/notes"));
        Assert.That(notes[0].GetProperty("text").GetString(), Is.EqualTo("Stable."));
    }

    [TestCase("GET", "/api/participants/nope", null)]
    [TestCase("GET", "/api/participants/nope/tasks", null)]
    [TestCase("GET", "/api/participants/nope/notes", null)]
    [TestCase("POST", "/api/participants/nope/tasks", """{"title":"x"}""")]
    [TestCase("POST", "/api/participants/nope/notes", """{"author":"a","text":"t"}""")]
    [TestCase("PATCH", "/api/participants/nope/tasks/nope", """{"status":"done"}""")]
    [TestCase("GET", "/api/nothing-here", null)]
    public async Task Missing_resources_return_404_problem(string method, string url, string? body) =>
        await AssertProblem(await Send(method, url, body), HttpStatusCode.NotFound);

    [TestCase("POST", "/api/participants", "{}")]
    [TestCase("POST", "/api/participants", """{"firstName":"A","lastName":"B"}""")]
    [TestCase("POST", "/api/participants/x/tasks", """{"title":"   "}""")]
    [TestCase("POST", "/api/participants/x/notes", """{"author":"a"}""")]
    [TestCase("POST", "/api/participants/x/notes", "not json")]
    [TestCase("PATCH", "/api/participants/x/tasks/y", "{}")]
    [TestCase("PATCH", "/api/participants/x/tasks/y", """{"status":"later"}""")]
    [TestCase("PATCH", "/api/participants/x/tasks/y", """{"status":99}""")]
    [TestCase("GET", "/api/participants/x/tasks?status=later", null)]
    [TestCase("GET", "/api/participants/x/tasks?status=99", null)]
    public async Task Invalid_input_returns_400_problem(string method, string url, string? body) =>
        await AssertProblem(await Send(method, url, body), HttpStatusCode.BadRequest);

    [Test]
    public async Task Unhandled_errors_return_500_problem_without_details()
    {
        _repo.Failure = new InvalidOperationException("secret internals");

        var response = await _client.GetAsync("/api/participants");

        await AssertProblem(response, HttpStatusCode.InternalServerError);
        Assert.That(await response.Content.ReadAsStringAsync(), Does.Not.Contain("secret internals"));
    }

    // A preflight is the OPTIONS request a browser sends to ask whether a cross-origin call is allowed.
    [TestCase("https://web.example", true)]
    [TestCase("https://someone-else.example", false)]
    public async Task Preflight_allows_only_configured_origins(string origin, bool allowed)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/participants");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");

        var response = await _client.SendAsync(request);

        Assert.That(response.Headers.Contains("Access-Control-Allow-Origin"), Is.EqualTo(allowed));
    }

    private Task<HttpResponseMessage> Send(string method, string url, string? body)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (body is not null) request.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        return _client.SendAsync(request);
    }
}
