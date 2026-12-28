using System.Data.Common;

namespace CareTeam.Api.Data;

public sealed class CosmosOptions
{
    public string? AccountEndpoint { get; set; }
    public string? ConnectionString { get; set; }
    public string DatabaseName { get; set; } = "careteam";
    public string ContainerName { get; set; } = "chart";

    // A connection string carries an account key, so it is only ever accepted for the local emulator.
    public bool IsValid(bool isDevelopment) =>
        string.IsNullOrEmpty(ConnectionString)
            ? !string.IsNullOrEmpty(AccountEndpoint)
            : isDevelopment && IsLocal(ConnectionString);

    private static bool IsLocal(string connectionString)
    {
        try
        {
            var parts = new DbConnectionStringBuilder { ConnectionString = connectionString };
            return parts.TryGetValue("AccountEndpoint", out var value)
                && Uri.TryCreate((string)value, UriKind.Absolute, out var uri)
                && uri.IsLoopback;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
