using System.Text.Json;
using CareTeam.Api.Data;
using CareTeam.Api.Models;

namespace CareTeam.Tests.Data;

public class CosmosDocumentTests
{
    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    [Test]
    public void A_document_of_another_type_is_treated_as_not_found()
    {
        var note = Parse("""{"id":"n1","participantId":"p1","type":"note","author":"a","text":"t"}""");

        Assert.That(CosmosDocument.As<CareTask>(note, DocumentTypes.Task), Is.Null);
    }

    [Test]
    public void A_matching_document_is_deserialized()
    {
        var task = Parse(
            """{"id":"t1","participantId":"p1","type":"task","title":"x","status":"done","createdAt":"2026-01-05T09:00:00+00:00"}""");

        Assert.That(CosmosDocument.As<CareTask>(task, DocumentTypes.Task)?.Status, Is.EqualTo(CareTaskStatus.Done));
    }
}
