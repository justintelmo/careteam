using System.Text.Json;

namespace CareTeam.Api.Data;

public static class CosmosDocument
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // Check the type before deserializing: an id can point at a different kind of document.
    public static T? As<T>(JsonElement document, string type) where T : class =>
        document.GetProperty("type").GetString() == type ? document.Deserialize<T>(Json) : null;
}
