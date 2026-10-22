using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum401DocumentationContractTests
{
    private static readonly string Root = Path.Combine(FindCoreRoot(), "Docs", "GestorDocumental",
        "Expedientes", "Core", "SCRUM-401-crear-expediente");
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_diagrams_exist_and_supported_syntax_is_balanced()
    {
        var contract = Load();
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);
        foreach (var file in contract.RequiredDiagrams)
        {
            var path = Path.Combine(Root, "Diagramas", file);
            Assert.True(File.Exists(path), $"{file}: diagrama requerido ausente");
            var text = File.ReadAllText(path);
            Assert.Contains("Convención", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("[CODE]", text, StringComparison.Ordinal);
            // SCRUM-426 adds a current Mermaid view alongside the legacy diagrams.
            // Keep the exact symbol/owner checks below and validate the new view explicitly.
            var mermaid = Assert.Single(Regex.Matches(text, @"```mermaid\s*\r?\n(?<body>[\s\S]*?)\r?\n```")
                .Cast<Match>());
            var body = mermaid.Groups["body"].Value;
            var expected = file switch
            {
                "01-Casos-De-Uso.md" => "flowchart LR",
                "02-Secuencia.md" => "sequenceDiagram",
                "03-Estados.md" => "stateDiagram-v2",
                "04-Clases.md" => "classDiagram",
                _ => throw new InvalidOperationException("Unexpected required diagram")
            };
            Assert.StartsWith(expected, body.TrimStart(), StringComparison.Ordinal);
            Assert.Equal(Regex.Matches(text, @"(?m)^```[^\r\n]*$").Count % 2, 0);
            if (file == "02-Secuencia.md")
                Assert.Equal(Regex.Matches(body, @"(?m)^\s*opt ").Count,
                    Regex.Matches(body, @"(?m)^\s*end\s*$").Count);
        }
        foreach (var file in contract.RequiredMermaidDiagrams)
        {
            var path = Path.Combine(Root, "Diagramas", file);
            Assert.True(File.Exists(path), $"{file}: UML requerido ausente");
            var lines = File.ReadAllLines(path).Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
            Assert.Contains("sequenceDiagram", lines);
            Assert.Equal(lines.Count(x => x.StartsWith("alt ", StringComparison.Ordinal)),
                lines.Count(x => x == "end"));
            Assert.Single(lines, x => x == "```");
        }
    }

    [Fact]
    public void Diagram_references_resolve_exact_compiled_owners_overloads_and_properties()
    {
        var contract = Load();
        var assemblies = Assemblies();
        var roots = RepositoryRoots();
        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.True(roots.TryGetValue(symbol.SourceRepository, out var repository));
            Assert.True(File.Exists(Path.Combine(repository!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar))),
                $"{symbol.Diagram}: archivo ausente {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly));
            var owner = assembly!.GetType(symbol.Type, false);
            Assert.NotNull(owner);
            if (!string.IsNullOrWhiteSpace(symbol.Method))
            {
                var matches = owner!.GetMethods().Where(x => x.Name == symbol.Method)
                    .Where(x => x.GetParameters().Select(p => Display(p.ParameterType, Nullability.Create(p)))
                        .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
                Assert.True(matches.Length == 1,
                    $"{symbol.Diagram}: firma inexistente/ambigua {symbol.Type}.{symbol.Method}");
                Assert.Equal(symbol.Return, Display(matches[0].ReturnType,
                    Nullability.Create(matches[0].ReturnParameter)));
                var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";
                Assert.Contains(marker, File.ReadAllText(Path.Combine(Root, "Diagramas", symbol.Diagram)), StringComparison.Ordinal);
            }
            foreach (var property in symbol.Properties ?? [])
            {
                var reflected = owner!.GetProperty(property.Key);
                Assert.NotNull(reflected);
                Assert.Equal(property.Value, Display(reflected!.PropertyType, Nullability.Create(reflected)));
            }
        }
    }

    [Fact]
    public void Contract_inventory_is_explicit_not_discovered_from_disk()
    {
        var contract = Load();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Single(contract.RequiredMermaidDiagrams);
        Assert.NotEmpty(contract.CodeSymbols);
        Assert.DoesNotContain(contract.CodeSymbols, x => x.Type.StartsWith("[EXTERNAL]", StringComparison.Ordinal));
    }

    private static string Display(Type type, NullabilityInfo? info = null)
    {
        var nullable = type.IsValueType && Nullable.GetUnderlyingType(type) is not null
            || !type.IsValueType && info?.ReadState == NullabilityState.Nullable;
        var actual = Nullable.GetUnderlyingType(type) ?? type;
        string result;
        if (!actual.IsGenericType) result = actual.FullName ?? actual.Name;
        else
        {
            var name = (actual.GetGenericTypeDefinition().FullName ?? actual.Name).Split('`')[0];
            var infos = info?.GenericTypeArguments ?? [];
            result = $"{name}<{string.Join(',', actual.GetGenericArguments().Select((x, i) => Display(x, i < infos.Length ? infos[i] : null)))}>";
        }
        return result + (nullable ? "?" : string.Empty);
    }

    private static DiagramContract Load() => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(Root, "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Contrato documental SCRUM-401 vacío");

    private static Dictionary<string, Assembly> Assemblies() => new()
    {
        ["DocuArchi.Api"] = typeof(GestionExpedientesCreateModelController).Assembly,
        ["MiApp.Services"] = typeof(CrearExpedienteUseCase).Assembly,
        ["MiApp.Repository"] = typeof(ExpedienteWriteRepository).Assembly,
        ["MiApp.DTOs"] = typeof(CrearExpedienteResponseDto).Assembly
    };

    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot(); var parent = Directory.GetParent(core)!.FullName;
        return new() { ["DocuArchi.Api"] = Path.Combine(parent, "DocuArchi.Api"),
            ["MiApp.Services"] = Path.Combine(parent, "MiApp.Services"),
            ["MiApp.Repository"] = Path.Combine(parent, "MiApp.Repository"),
            ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs") };
    }

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs"))
                && Directory.Exists(Path.Combine(current.FullName, "tests"))) return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz Core");
    }

    private sealed class DiagramContract { public Notation Notation { get; init; } = new(); public string[] RequiredDiagrams { get; init; } = []; public string[] RequiredMermaidDiagrams { get; init; } = []; public CodeSymbol[] CodeSymbols { get; init; } = []; }
    private sealed class Notation { public string Code { get; init; } = ""; public string External { get; init; } = ""; public string Concept { get; init; } = ""; }
    private sealed class CodeSymbol { public string Diagram { get; init; } = ""; public string Assembly { get; init; } = ""; public string SourceRepository { get; init; } = ""; public string SourcePath { get; init; } = ""; public string Type { get; init; } = ""; public string? Method { get; init; } public string[]? Parameters { get; init; } public string? Return { get; init; } public Dictionary<string, string>? Properties { get; init; } }
}
