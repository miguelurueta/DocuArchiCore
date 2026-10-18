using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.Radicacion.Terminar;
using DocuArchi.Api.Controllers.Workflow.Terminar;
using MiApp.DTOs.DTOs.Radicacion.Terminar;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class Scrum418DocumentationContractTests
{
    private static readonly string DocumentationRoot = Path.Combine(
        FindCoreRoot(), "Docs", "Workflow", "Terminar", "Core",
        "SCRUM-418-terminar-tarea-completar-gestion");
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void ContractDocuments_SeparateConcurrencyPreviewAndIdempotencyTokens()
    {
        var text = string.Join(Environment.NewLine,
            new[] { "05-Contratos-Api.md", "06-Documento-Tecnico-Frontend.md", "10-Inventario-Tecnico.md" }
                .Select(file => File.ReadAllText(Path.Combine(DocumentationRoot, file))));

        Assert.Contains("StateId", text, StringComparison.Ordinal);
        Assert.Contains("JSON number", text, StringComparison.Ordinal);
        Assert.Contains("managedDestinationPreviewToken", text, StringComparison.Ordinal);
        Assert.Contains("Idempotency-Key", text, StringComparison.Ordinal);
        Assert.Contains("no son intercambiables", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Required_documents_and_diagrams_exist_with_supported_mermaid_and_notation()
    {
        var contract = LoadContract();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);

        foreach (var document in contract.RequiredDocuments)
            Assert.True(File.Exists(Path.Combine(DocumentationRoot, document)),
                $"{document}: documento requerido ausente");

        foreach (var diagram in contract.RequiredDiagrams)
        {
            var path = DiagramPath(diagram.File);
            Assert.True(File.Exists(path), $"{diagram.File}: diagrama requerido ausente");
            var markdown = File.ReadAllText(path);
            Assert.Contains("Convención", markdown, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(contract.Notation.Code, markdown, StringComparison.Ordinal);
            ValidateMermaid(diagram, markdown);
        }
    }

    [Fact]
    public void Diagram_references_resolve_to_source_compiled_owner_exact_overload_return_and_dto_properties()
    {
        var contract = LoadContract();
        var assemblies = Assemblies();
        var roots = RepositoryRoots();
        var diagrams = contract.RequiredDiagrams.Select(value => value.File).ToHashSet(StringComparer.Ordinal);

        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, diagrams);
            Assert.True(roots.TryGetValue(symbol.SourceRepository, out var repositoryRoot),
                $"{symbol.Diagram}: repositorio no declarado {symbol.SourceRepository}");
            var fullRoot = Path.GetFullPath(repositoryRoot!) + Path.DirectorySeparatorChar;
            var source = Path.GetFullPath(Path.Combine(
                repositoryRoot!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar)));
            Assert.True(source.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase),
                $"{symbol.Diagram}: ruta fuera del repositorio {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(File.Exists(source),
                $"{symbol.Diagram}: archivo fuente ausente {symbol.SourceRepository}/{symbol.SourcePath}");

            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly),
                $"{symbol.Diagram}: ensamblado no permitido {symbol.Assembly}");
            var owner = assembly!.GetType(symbol.Type, throwOnError: false);
            Assert.True(owner is not null, $"{symbol.Diagram}: tipo inexistente {symbol.Type}");

            var diagramText = File.ReadAllText(DiagramPath(symbol.Diagram));
            if (!string.IsNullOrWhiteSpace(symbol.Method))
            {
                var method = ResolveMethod(symbol, owner!);
                Assert.Equal(symbol.Return, Display(method.ReturnType, Nullability.Create(method.ReturnParameter)));
                Assert.Contains(SymbolMarker(symbol), diagramText, StringComparison.Ordinal);
            }
            else
            {
                Assert.Contains($"CODE-TYPE: {symbol.Type}", diagramText, StringComparison.Ordinal);
            }

            foreach (var property in symbol.Properties ?? [])
            {
                var reflected = owner!.GetProperty(
                    property.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(reflected is not null,
                    $"{symbol.Diagram}: propiedad inexistente {symbol.Type}.{property.Key}");
                Assert.Equal(property.Value, Display(reflected!.PropertyType, Nullability.Create(reflected)));
            }
        }
    }

    [Fact]
    public void Only_explicitly_declared_external_and_conceptual_symbols_are_excluded_from_code_resolution()
    {
        var contract = LoadContract();
        var allText = string.Join(Environment.NewLine,
            contract.RequiredDiagrams.Select(value => File.ReadAllText(DiagramPath(value.File))));

        foreach (var symbol in contract.ExternalSymbols)
            Assert.Contains($"[EXTERNAL] {symbol}", allText, StringComparison.Ordinal);
        foreach (var symbol in contract.ConceptualSymbols)
            Assert.Contains($"[CONCEPT] {symbol}", allText, StringComparison.Ordinal);

        foreach (Match marker in Regex.Matches(allText, @"\[(EXTERNAL|CONCEPT)\]\s+([A-Za-z0-9_]+)"))
        {
            var declared = marker.Groups[1].Value == "EXTERNAL"
                ? contract.ExternalSymbols
                : contract.ConceptualSymbols;
            Assert.Contains(marker.Groups[2].Value, declared);
        }
    }

    private static MethodInfo ResolveMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(method => method.Name == symbol.Method).ToArray();
        var matches = candidates.Where(method => method.GetParameters()
            .Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter)))
            .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
        Assert.True(matches.Length == 1,
            $"{symbol.Diagram}: firma inexistente o ambigua {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        return matches[0];
    }

    private static void ValidateMermaid(RequiredDiagram required, string markdown)
    {
        Assert.Equal(0, Regex.Matches(markdown, "```").Count % 2);
        var blocks = Regex.Matches(markdown, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```");
        Assert.True(blocks.Count == 1,
            $"{required.File}: debe contener exactamente un bloque Mermaid cerrado");
        var lines = blocks[0].Groups["body"].Value
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim()).Where(line => line.Length > 0).ToArray();
        Assert.True(lines.Length > 1, $"{required.File}: bloque Mermaid vacío");
        Assert.StartsWith(required.Kind, lines[0], StringComparison.Ordinal);

        if (required.Kind == "sequenceDiagram")
        {
            var participants = lines.Skip(1)
                .Select(line => Regex.Match(line, @"^(?:actor|participant)\s+(\w+)\s+as\s+.+$"))
                .Where(match => match.Success)
                .Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            Assert.NotEmpty(participants);
            var depth = 0;
            foreach (var line in lines.Skip(1))
            {
                if (Regex.IsMatch(line, @"^(alt|opt|loop|par|critical|rect)\b")) depth++;
                else if (line == "end") depth--;
                var message = Regex.Match(line, @"^(\w+)(?:--?>>|->>)(\w+):");
                if (message.Success)
                {
                    Assert.Contains(message.Groups[1].Value, participants);
                    Assert.Contains(message.Groups[2].Value, participants);
                }
                Assert.True(depth >= 0, $"{required.File}: end sin apertura");
            }
            Assert.Equal(0, depth);
        }
        else if (required.Kind == "classDiagram")
        {
            var declarations = lines.Skip(1)
                .Select(line => Regex.Match(line, @"^class\s+(\w+)$"))
                .Where(match => match.Success)
                .Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            Assert.NotEmpty(declarations);
            foreach (var relation in lines.Skip(1).Select(line => Regex.Match(line, @"^(\w+)\s+-->\s+(\w+)$"))
                         .Where(match => match.Success))
            {
                Assert.Contains(relation.Groups[1].Value, declarations);
                Assert.Contains(relation.Groups[2].Value, declarations);
            }
        }
        else
        {
            Assert.Contains(lines.Skip(1), line => line.Contains("-->", StringComparison.Ordinal));
        }
    }

    private static string SymbolMarker(CodeSymbol symbol) =>
        $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";

    private static string Signature(MethodInfo method) =>
        $"{method.Name}({string.Join(',', method.GetParameters().Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";

    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        var nullableValue = Nullable.GetUnderlyingType(type);
        if (nullableValue is not null) return Display(nullableValue) + "?";
        var suffix = !type.IsValueType && nullability?.ReadState == NullabilityState.Nullable ? "?" : "";
        if (type == typeof(void)) return "void";
        if (type == typeof(bool)) return "bool";
        if (type == typeof(int)) return "int";
        if (type == typeof(long)) return "long";
        if (type == typeof(string)) return "string" + suffix;
        if (type.IsArray) return Display(type.GetElementType()!) + "[]" + suffix;
        if (!type.IsGenericType) return type.Name + suffix;
        var name = type.Name[..type.Name.IndexOf('`')];
        var arguments = type.GetGenericArguments();
        var infos = nullability?.GenericTypeArguments ?? [];
        return $"{name}<{string.Join(',', arguments.Select((argument, index) => Display(argument, index < infos.Length ? infos[index] : null)))}>" + suffix;
    }

    private static Dictionary<string, Assembly> Assemblies() => new(StringComparer.Ordinal)
    {
        ["DocuArchi.Api"] = typeof(RadicationCompletionPolicyController).Assembly,
        ["MiApp.Services"] = typeof(CompleteWorkflowTaskService).Assembly,
        ["MiApp.Repository"] = typeof(WorkflowManagedDestinationRepository).Assembly,
        ["MiApp.Models"] = typeof(CompleteWorkflowTaskCommand).Assembly,
        ["MiApp.DTOs"] = typeof(CompleteWorkflowTaskRequestDto).Assembly
    };

    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot();
        var configured = Environment.GetEnvironmentVariable("SCRUM418_SATELLITE_ROOT");
        var localWorktrees = Path.Combine(core, ".tmp", "opsxj", "scrum-418");
        var satelliteRoot = !string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(configured)
            : Directory.Exists(Path.Combine(localWorktrees, "MiApp.Services"))
                ? localWorktrees
                : Directory.GetParent(core)!.FullName;
        return new(StringComparer.Ordinal)
        {
            ["DocuArchiCore"] = core,
            ["DocuArchi.Api"] = Path.Combine(satelliteRoot, "DocuArchi.Api"),
            ["MiApp.Services"] = Path.Combine(satelliteRoot, "MiApp.Services"),
            ["MiApp.Repository"] = Path.Combine(satelliteRoot, "MiApp.Repository"),
            ["MiApp.DTOs"] = Path.Combine(satelliteRoot, "MiApp.DTOs"),
            ["MiApp.Models"] = Path.Combine(satelliteRoot, "MiApp.Models")
        };
    }

    private static string DiagramPath(string file) => Path.Combine(DocumentationRoot, "Diagramas", file);

    private static DiagramContract LoadContract() => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Contrato documental SCRUM-418 vacío");

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs"))
                && Directory.Exists(Path.Combine(current.FullName, "tests")))
                return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz DocuArchiCore");
    }

    private sealed class DiagramContract
    {
        public int SchemaVersion { get; init; }
        public Notation Notation { get; init; } = new();
        public string[] RequiredDocuments { get; init; } = [];
        public RequiredDiagram[] RequiredDiagrams { get; init; } = [];
        public string[] ExternalSymbols { get; init; } = [];
        public string[] ConceptualSymbols { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }

    private sealed class Notation
    {
        public string Code { get; init; } = "";
        public string External { get; init; } = "";
        public string Concept { get; init; } = "";
    }

    private sealed class RequiredDiagram
    {
        public string File { get; init; } = "";
        public string Kind { get; init; } = "";
    }

    private sealed class CodeSymbol
    {
        public string Diagram { get; init; } = "";
        public string Assembly { get; init; } = "";
        public string SourceRepository { get; init; } = "";
        public string SourcePath { get; init; } = "";
        public string Type { get; init; } = "";
        public string? Method { get; init; }
        public string[]? Parameters { get; init; }
        public string? Return { get; init; }
        public Dictionary<string, string>? Properties { get; init; }
    }
}
