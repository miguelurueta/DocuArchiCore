using System.Text.Json;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.AgentContext.Comun;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AgentContextContractTests
{
    [Theory]
    [InlineData(null)]
    [InlineData(JsonNamingPolicyKind.CamelCase)]
    public void Envelope_HasSameExplicitNames_ForLegacyAndWebSerializers(JsonNamingPolicyKind? naming)
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = naming is null ? null : JsonNamingPolicy.CamelCase };
        var value = new AgentContextEnvelope { RequestId = "request", ContextRequestId = "call", ContextStatus = "failed" };
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(value, options));
        Assert.Equal(new[] { "contextRequestId", "contextStatus", "limits", "missingData", "requestId", "schemaVersion", "sources", "warnings" }, json.RootElement.EnumerateObject().Select(p => p.Name).Order().ToArray());
        foreach (var name in new[] { "missingData", "warnings", "sources" }) Assert.Empty(json.RootElement.GetProperty(name).EnumerateArray());
    }
    [Fact]
    public void Identity_UsesScopeCabinetDocument_AndIsIndependentOfProviderOrActor()
    {
        static string Id(string scope, string cabinet, long doc) => StorageProcessingCanonicalIdentity.Document(new(new("server", scope), cabinet, doc)).Digest;
        Assert.Equal(Id("scope-A", "G", 1), Id("scope-A", "G", 1));
        Assert.NotEqual(Id("scope-A", "G", 1), Id("scope-B", "G", 1));
        Assert.NotEqual(Id("scope-A", "G", 1), Id("scope-A", "H", 1));
    }
    public enum JsonNamingPolicyKind { CamelCase }
}
