using System.Text.Json.Serialization;

namespace CareTeam.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<CareTaskStatus>))]
public enum CareTaskStatus
{
    [JsonStringEnumMemberName("open")] Open,
    [JsonStringEnumMemberName("done")] Done
}
