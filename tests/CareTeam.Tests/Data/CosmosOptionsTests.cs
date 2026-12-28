using CareTeam.Api.Data;

namespace CareTeam.Tests.Data;

public class CosmosOptionsTests
{
    private const string Local = "AccountEndpoint=https://localhost:8081/;AccountKey=abc";
    private const string Remote = "AccountEndpoint=https://real.documents.azure.com:443/;AccountKey=abc";

    [TestCase("https://real.documents.azure.com/", null, false, true, TestName = "Endpoint works outside Development")]
    [TestCase(null, Local, true, true, TestName = "Emulator connection string works in Development")]
    [TestCase(null, Local, false, false, TestName = "Connection string rejected outside Development")]
    [TestCase(null, Remote, true, false, TestName = "Non-local connection string rejected")]
    [TestCase("https://real.documents.azure.com/", Remote, false, false, TestName = "Real key rejected even with an endpoint set")]
    [TestCase(null, "nonsense", true, false, TestName = "Malformed connection string rejected")]
    [TestCase(null, null, true, false, TestName = "Nothing configured rejected")]
    public void Validation(string? endpoint, string? connectionString, bool isDevelopment, bool valid)
    {
        var options = new CosmosOptions { AccountEndpoint = endpoint, ConnectionString = connectionString };

        Assert.That(options.IsValid(isDevelopment), Is.EqualTo(valid));
    }
}
