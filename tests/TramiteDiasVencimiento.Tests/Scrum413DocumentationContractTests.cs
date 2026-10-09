using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.GestorDocumental.Editor;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum413DocumentationContractTests
{
    private static readonly NullabilityInfoContext Nullability = new();

    [Theory]
    [InlineData("SCRUM-413-actualizacion-contrato-guardar-editor")]
    [InlineData("SCRUM-415-correccion-pareja-plantilla-version")]
    public void Required_diagrams_exist_and_have_valid_supported_mermaid_structure(string documentationFolder)
    {
        var contract = LoadContract(documentationFolder);
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);

        foreach (var required in contract.RequiredDiagrams)
        {
            var path = DiagramPath(documentationFolder, required.File);
            Assert.True(File.Exists(path), $"{required.File}: diagrama requerido ausente");
            var markdown = File.ReadAllText(path);
            Assert.Contains("Convención", markdown, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("[CODE]", markdown, StringComparison.Ordinal);
            ValidateMermaid(required, markdown);
        }
    }

    [Theory]
    [InlineData("SCRUM-413-actualizacion-contrato-guardar-editor")]
    [InlineData("SCRUM-415-correccion-pareja-plantilla-version")]
    public void Diagram_references_resolve_to_source_compiled_owner_exact_overload_return_and_properties(string documentationFolder)
    {
        var contract = LoadContract(documentationFolder);
        var assemblies = Assemblies();
        var roots = RepositoryRoots();
        var diagrams = contract.RequiredDiagrams.Select(x => x.File).ToHashSet(StringComparer.Ordinal);

        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, diagrams);
            Assert.True(roots.TryGetValue(symbol.SourceRepository, out var root),
                $"{symbol.Diagram}: repositorio desconocido {symbol.SourceRepository}");
            Assert.True(File.Exists(Path.Combine(root!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar))),
                $"{symbol.Diagram}: archivo fuente ausente {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly),
                $"{symbol.Diagram}: assembly desconocido {symbol.Assembly}");
            var owner = assembly!.GetType(symbol.Type, false);
            Assert.True(owner is not null, $"{symbol.Diagram}: tipo inexistente {symbol.Type}");

            if (!string.IsNullOrWhiteSpace(symbol.Method))
            {
                var method = ResolveMethod(symbol, owner!);
                Assert.Equal(symbol.Return, Display(method.ReturnType, Nullability.Create(method.ReturnParameter)));
                Assert.Contains(SymbolMarker(symbol), File.ReadAllText(DiagramPath(documentationFolder, symbol.Diagram)), StringComparison.Ordinal);
            }
            else
            {
                Assert.Contains($"CODE-TYPE: {symbol.Type}", File.ReadAllText(DiagramPath(documentationFolder, symbol.Diagram)), StringComparison.Ordinal);
            }

            foreach (var property in symbol.Properties ?? [])
            {
                var reflected = owner!.GetProperty(property.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(reflected is not null, $"{symbol.Diagram}: propiedad inexistente {symbol.Type}.{property.Key}");
                Assert.Equal(property.Value, Display(reflected!.PropertyType, Nullability.Create(reflected)));
            }
        }
    }

    [Theory]
    [InlineData("SCRUM-413-actualizacion-contrato-guardar-editor")]
    [InlineData("SCRUM-415-correccion-pareja-plantilla-version")]
    public void Only_declared_external_and_conceptual_symbols_skip_code_resolution(string documentationFolder)
    {
        var contract = LoadContract(documentationFolder);
        var allText = string.Join(Environment.NewLine,
            contract.RequiredDiagrams.Select(x => File.ReadAllText(DiagramPath(documentationFolder, x.File))));
        foreach (var symbol in contract.ExternalSymbols)
            Assert.Contains($"[EXTERNAL] {symbol}", allText, StringComparison.Ordinal);
        foreach (var symbol in contract.ConceptualSymbols)
            Assert.Contains($"[CONCEPT] {symbol}", allText, StringComparison.Ordinal);
    }

    private static MethodInfo ResolveMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(x => x.Name == symbol.Method).ToArray();
        var matches = candidates.Where(method => method.GetParameters()
            .Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter)))
            .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
        Assert.True(matches.Length == 1,
            $"{symbol.Diagram}: firma inexistente o ambigua {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        return matches[0];
    }

    private static void ValidateMermaid(RequiredDiagram required, string markdown)
    {
        var blocks = Regex.Matches(markdown, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```");
        Assert.True(blocks.Count == 1, $"{required.File}: debe contener exactamente un bloque Mermaid cerrado");
        var lines = blocks[0].Groups["body"].Value.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        Assert.True(lines.Length > 1, $"{required.File}: bloque Mermaid vacío");
        Assert.Equal(required.Kind, lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries)[0]);
        if (required.Kind == "sequenceDiagram")
        {
            var participants = lines.Skip(1).Select(x => Regex.Match(x, @"^(?:actor|participant)\s+(\w+)\s+as\s+.+$"))
                .Where(x => x.Success).Select(x => x.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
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
                Assert.True(depth >= 0, $"{required.File}: bloque end sin apertura");
            }
            Assert.Equal(0, depth);
        }
        else
        {
            Assert.Contains(lines.Skip(1), line => line.Contains("-->", StringComparison.Ordinal) || line.StartsWith("class ", StringComparison.Ordinal));
        }
    }

    private static string SymbolMarker(CodeSymbol symbol) =>
        $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";

    private static string Signature(MethodInfo method) =>
        $"{method.Name}({string.Join(',', method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";

    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        if (type.IsGenericParameter) return type.Name;
        var nullableValueType = Nullable.GetUnderlyingType(type);
        if (nullableValueType is not null) return Display(nullableValueType) + "?";
        var suffix = !type.IsValueType && nullability?.ReadState == NullabilityState.Nullable ? "?" : "";
        if (type.IsArray) return Display(type.GetElementType()!) + "[]" + suffix;
        if (!type.IsGenericType) return (type.FullName ?? type.Name) + suffix;
        var name = (type.GetGenericTypeDefinition().FullName ?? type.Name).Split('`')[0];
        var arguments = type.GetGenericArguments();
        var infos = nullability?.GenericTypeArguments ?? [];
        return $"{name}<{string.Join(',', arguments.Select((argument, index) => Display(argument, index < infos.Length ? infos[index] : null)))}>" + suffix;
    }

    private static Dictionary<string, Assembly> Assemblies() => new(StringComparer.Ordinal)
    {
        ["DocuArchi.Api"] = typeof(ResolveEditorDocumentController).Assembly,
        ["MiApp.Services"] = typeof(ServiceResolveEditorDocument).Assembly,
        ["MiApp.Repository"] = typeof(GuardaEditorDocumentRepository).Assembly,
        ["MiApp.DTOs"] = typeof(EditorResolveDocumentResponseDto).Assembly
    };

    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot();
        var parent = Directory.GetParent(core)!.FullName;
        return new(StringComparer.Ordinal)
        {
            ["DocuArchiCore"] = core,
            ["DocuArchi.Api"] = Path.Combine(parent, "DocuArchi.Api"),
            ["MiApp.Services"] = Path.Combine(parent, "MiApp.Services"),
            ["MiApp.Repository"] = Path.Combine(parent, "MiApp.Repository"),
            ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs")
        };
    }

    private static string DocumentationRoot(string documentationFolder) => Path.Combine(
        FindCoreRoot(), "Docs", "GestorDocumental", "Editor", "DocumentLifecycle", "Core",
        documentationFolder);
    private static string DiagramPath(string documentationFolder, string file) =>
        Path.Combine(DocumentationRoot(documentationFolder), "Diagramas", file);
    private static DiagramContract LoadContract(string documentationFolder) => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(DocumentationRoot(documentationFolder), "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException($"Contrato documental {documentationFolder} vacío");

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs")) && Directory.Exists(Path.Combine(current.FullName, "tests")))
                return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz DocuArchiCore");
    }

    private sealed class DiagramContract
    {
        public int SchemaVersion { get; init; }
        public Notation Notation { get; init; } = new();
        public RequiredDiagram[] RequiredDiagrams { get; init; } = [];
        public string[] ExternalSymbols { get; init; } = [];
        public string[] ConceptualSymbols { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }
    private sealed class Notation { public string Code { get; init; } = ""; public string External { get; init; } = ""; public string Concept { get; init; } = ""; }
    private sealed class RequiredDiagram { public string File { get; init; } = ""; public string Kind { get; init; } = ""; }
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
