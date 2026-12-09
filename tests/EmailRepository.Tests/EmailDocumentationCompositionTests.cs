using System.Text.Json.Nodes;
using Xunit;

namespace EmailRepository.Tests;

public sealed class EmailDocumentationCompositionTests
{
    private sealed record Member(string Identity, string Signature);

    [Theory]
    [InlineData("stale-preimage")]
    [InlineData("duplicate")]
    [InlineData("removal")]
    public void CompositionRejectsUnreviewedOrAmbiguousChanges(string defect)
    {
        var section = JsonNode.Parse("""{"additions":[],"replacements":[]}""")!.AsObject();
        if (defect == "stale-preimage") section["replacements"] = JsonNode.Parse("""[{"before":{"identity":"old","signature":"changed"},"after":{"identity":"old","signature":"new"}}]""");
        if (defect == "duplicate") section["additions"] = JsonNode.Parse("""[{"identity":"old","signature":"kept"}]""");
        if (defect == "removal") section["removals"] = new JsonArray("old");
        Assert.Throws<InvalidDataException>(() => EmailDocumentationComposition.Aplicar(new[] { new Member("old", "kept") }, section));
    }
}
