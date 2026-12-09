using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EmailRepository.Tests;

// Test-only composition: keeps the historical inventories immutable and compares
// their explicit additions/replacements with the independently inspected live code.
internal static class EmailDocumentationComposition
{
    internal static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true };
    internal static string Root => Scrum246DocumentationDiagramsContractTests.Root;
    internal static string Folder => Path.Combine(Root, "Docs/Email/Despacho/Core/SCRUM-248-proveedor-certimail");
    private static readonly Lazy<JsonObject> Contract = new(LeerContrato);

    private static JsonObject LeerContrato()
    {
        var contract = JsonNode.Parse(File.ReadAllText(Path.Combine(Folder, "historical-documentation-composition.json")))!.AsObject();
        if (contract["schemaVersion"]?.GetValue<int>() != 1) throw new InvalidDataException("DOC_COMPOSITION_SCHEMA");
        foreach (var baseline in contract["baselines"]!.AsArray())
        {
            var path = baseline!["path"]!.GetValue<string>();
            var text = File.ReadAllText(Path.Combine(Root, path)).Replace("\r\n", "\n");
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
            if (hash != baseline["sha256"]!.GetValue<string>())
                throw new InvalidDataException("DOC_COMPOSITION_BASELINE_CHANGED: " + path);
        }
        return contract;
    }

    internal static T[] Componer<T>(T[] baseline, string section)
        => Aplicar(baseline, Contract.Value["sections"]![section]!.AsObject());

    internal static T[] Aplicar<T>(T[] baseline, JsonObject section)
    {
        if (section.Any(p => p.Key is not ("additions" or "replacements")))
            throw new InvalidDataException("DOC_COMPOSITION_OPERATION: only explicit additions/replacements are supported");
        var result = baseline.ToList();
        bool Equal(T value, T other) => JsonNode.DeepEquals(JsonSerializer.SerializeToNode(value, Json), JsonSerializer.SerializeToNode(other, Json));
        foreach (var replacement in section["replacements"]!.AsArray())
        {
            var before = replacement!["before"]!.Deserialize<T>(Json)!;
            var after = replacement["after"]!.Deserialize<T>(Json)!;
            var matches = result.Select((value, index) => (value, index)).Where(x => Equal(x.value, before)).ToArray();
            if (matches.Length != 1) throw new InvalidDataException("DOC_COMPOSITION_PREIMAGE: expected exactly one reviewed baseline entry");
            result[matches[0].index] = after;
        }
        foreach (var addition in section["additions"]!.AsArray())
        {
            var item = addition!.Deserialize<T>(Json)!;
            if (result.Any(x => Equal(x, item))) throw new InvalidDataException("DOC_COMPOSITION_DUPLICATE");
            result.Add(item);
        }
        // No wildcard suppression, removal, fallback export or source-derived expectations.
        if (result.Select(x => JsonSerializer.Serialize(x, Json)).Distinct().Count() != result.Count)
            throw new InvalidDataException("DOC_COMPOSITION_DUPLICATE");
        return result.ToArray();
    }

    internal static string AgregarInventario(string historical)
        => historical + "\n" + File.ReadAllText(Path.Combine(Folder, "13-Composicion-Validacion-Documental.md"));
}
