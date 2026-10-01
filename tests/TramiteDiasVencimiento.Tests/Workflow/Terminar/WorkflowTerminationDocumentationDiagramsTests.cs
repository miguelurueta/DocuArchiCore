using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.Workflow.Terminar;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationDocumentationDiagramsTests
{
    private static readonly string DocumentationRoot = FindDocumentationRoot();
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_diagrams_exist_and_have_valid_supported_mermaid_syntax()
    {
        var contract = LoadContract();
        Assert.Equal(6, contract.RequiredDiagrams.Length);
        foreach (var relativePath in contract.RequiredDiagrams)
        {
            var path = Path.Combine(DocumentationRoot, relativePath);
            Assert.True(File.Exists(path), $"{relativePath}: diagrama requerido ausente");
            ValidateMermaid(relativePath, File.ReadAllText(path));
        }
    }

    [Fact]
    public void Required_documents_and_traced_source_files_exist()
    {
        var contract = LoadContract();
        Assert.NotEmpty(contract.RequiredDocuments);
        Assert.NotEmpty(contract.SourceFiles);
        foreach (var relativePath in contract.RequiredDocuments)
            Assert.True(File.Exists(Path.Combine(DocumentationRoot, relativePath)), $"{relativePath}: documento requerido ausente");

        var coordinatorRoot = FindCoordinatorRoot();
        var workspaceRoot = Directory.GetParent(coordinatorRoot)?.FullName
            ?? throw new DirectoryNotFoundException("No se encontró la raíz multi-repositorio");
        foreach (var source in contract.SourceFiles)
        {
            var repositoryRoot = source.Repository == "DocuArchiCore" ? coordinatorRoot : Path.Combine(workspaceRoot, source.Repository);
            var fullRepositoryRoot = Path.GetFullPath(repositoryRoot) + Path.DirectorySeparatorChar;
            var path = Path.GetFullPath(Path.Combine(repositoryRoot, source.Path));
            Assert.True(path.StartsWith(fullRepositoryRoot, StringComparison.OrdinalIgnoreCase), $"{source.Repository}/{source.Path}: ruta fuera del repositorio");
            Assert.True(File.Exists(path), $"{source.Repository}/{source.Path}: archivo fuente trazado ausente");
        }
    }

    [Fact]
    public void Code_references_resolve_to_compiled_types_members_and_exact_overloads()
    {
        var assemblies = new Dictionary<string, Assembly>(StringComparer.Ordinal)
        {
            ["DocuArchi.Api"] = typeof(WorkflowTaskTerminationsController).Assembly,
            ["MiApp.Services"] = typeof(CompleteWorkflowTaskService).Assembly,
            ["MiApp.Repository"] = typeof(WorkflowSuccessorTaskRepository).Assembly,
            ["MiApp.Models"] = typeof(CompleteWorkflowTaskCommand).Assembly,
            ["MiApp.DTOs"] = typeof(CompleteWorkflowTaskRequestDto).Assembly
        };
        var contract = LoadContract();
        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, contract.RequiredDiagrams);
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly), $"{symbol.Diagram}: ensamblado no permitido: {symbol.Assembly}");
            var owner = assembly!.GetType(symbol.Type, throwOnError: false);
            Assert.True(owner is not null, $"{symbol.Diagram}: tipo inexistente: {symbol.Type}");
            if (!string.IsNullOrWhiteSpace(symbol.Method)) ValidateMethod(symbol, owner!);
            foreach (var property in symbol.Properties ?? [])
            {
                var reflected = owner!.GetProperty(property.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(reflected is not null, $"{symbol.Diagram}: propiedad inexistente: {symbol.Type}.{property.Key}");
                Assert.Equal(property.Value, Display(reflected!.PropertyType, Nullability.Create(reflected)));
            }
        }
    }

    [Fact]
    public void Every_code_label_and_signature_marker_is_declared_in_the_contract()
    {
        var contract = LoadContract();
        var names = contract.CodeSymbols.Select(symbol => symbol.Type.Split('.').Last()).ToHashSet(StringComparer.Ordinal);
        foreach (var diagram in contract.RequiredDiagrams)
        {
            var text = File.ReadAllText(Path.Combine(DocumentationRoot, diagram));
            foreach (Match match in Regex.Matches(text, @"CODE:\s*([A-Za-z_][A-Za-z0-9_]*)"))
                Assert.Contains(match.Groups[1].Value, names);
        }
        foreach (var symbol in contract.CodeSymbols.Where(symbol => !string.IsNullOrWhiteSpace(symbol.Method)))
        {
            var text = File.ReadAllText(Path.Combine(DocumentationRoot, symbol.Diagram));
            var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(",", symbol.Parameters ?? [])}) : {symbol.Return}";
            Assert.Contains(marker, text, StringComparison.Ordinal);
        }
    }

    private static void ValidateMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(method => method.Name == symbol.Method).ToArray();
        var matches = candidates.Where(method => method.GetParameters()
            .Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter)))
            .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
        Assert.True(matches.Length == 1,
            $"{symbol.Diagram}: firma inexistente o ambigua: {symbol.Type}.{symbol.Method}({string.Join(", ", symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        Assert.Equal(symbol.Return, Display(matches[0].ReturnType, Nullability.Create(matches[0].ReturnParameter)));
    }

    private static void ValidateMermaid(string file, string text)
    {
        Assert.Equal(0, Regex.Matches(text, "```").Count % 2);
        var blocks = Regex.Matches(text, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```", RegexOptions.IgnoreCase);
        Assert.True(blocks.Count > 0, $"{file}: no contiene un bloque Mermaid cerrado");
        foreach (Match block in blocks)
        {
            var lines = block.Groups["body"].Value.Split('\n').Select(line => line.Trim())
                .Where(line => line.Length > 0 && !line.StartsWith("%%", StringComparison.Ordinal)).ToArray();
            Assert.NotEmpty(lines);
            Assert.Contains(lines[0], new[] { "flowchart LR", "flowchart TD", "sequenceDiagram", "stateDiagram-v2", "classDiagram" });
            if (lines[0] == "sequenceDiagram") ValidateSequence(file, lines.Skip(1));
            if (lines[0] == "classDiagram") ValidateClasses(file, lines.Skip(1));
            if (lines[0].StartsWith("flowchart ", StringComparison.Ordinal)) ValidateFlow(file, lines.Skip(1));
            if (lines[0] == "stateDiagram-v2") ValidateStates(file, lines.Skip(1));
        }
    }

    private static void ValidateSequence(string file, IEnumerable<string> lines)
    {
        var participants = new HashSet<string>(StringComparer.Ordinal);
        var depth = 0;
        foreach (var line in lines)
        {
            var declaration = Regex.Match(line, @"^(?:actor|participant)\s+(\w+)(?:\s+as\s+.+)?$");
            if (declaration.Success) { Assert.True(participants.Add(declaration.Groups[1].Value), $"{file}: participante duplicado"); continue; }
            if (line.StartsWith("alt ") || line.StartsWith("opt ") || line.StartsWith("loop ")) { depth++; continue; }
            if (line.StartsWith("else ")) { Assert.True(depth > 0, $"{file}: else sin bloque"); continue; }
            if (line == "end") { Assert.True(--depth >= 0, $"{file}: end sin bloque"); continue; }
            if (line.StartsWith("Note ", StringComparison.Ordinal)) continue;
            var message = Regex.Match(line, @"^(\w+)(?:--?>>|--?x)(\w+):\s*.+$");
            Assert.True(message.Success, $"{file}: sintaxis de secuencia no reconocida: {line}");
            Assert.Contains(message.Groups[1].Value, participants);
            Assert.Contains(message.Groups[2].Value, participants);
        }
        Assert.Equal(0, depth);
    }

    private static void ValidateClasses(string file, IEnumerable<string> lines)
    {
        var content = lines.ToArray();
        var declarations = content.Select(line => Regex.Match(line, @"^class\s+(\w+)$")).Where(match => match.Success)
            .Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(declarations);
        foreach (var line in content.Where(line => !line.StartsWith("class ", StringComparison.Ordinal)))
        {
            var relation = Regex.Match(line, @"^(\w+)\s+(?:-->|\.\.\|>|--\|>)\s+(\w+)$");
            Assert.True(relation.Success, $"{file}: relación no reconocida: {line}");
            Assert.Contains(relation.Groups[1].Value, declarations);
            Assert.Contains(relation.Groups[2].Value, declarations);
        }
    }

    private static void ValidateFlow(string file, IEnumerable<string> lines)
    {
        foreach (var line in lines)
            Assert.Matches(@"^\w+(?:\[[^\]]+\]|\{[^}]+\})?\s*(?:(?:-->|-\.->)(?:\|[^|]+\|)?\s*\w+(?:\[[^\]]+\]|\{[^}]+\})?)?$", line);
    }

    private static void ValidateStates(string file, IEnumerable<string> lines)
    {
        foreach (var line in lines)
            Assert.Matches(@"^(?:\[\*\]|\w+)\s*-->\s*(?:\[\*\]|\w+)(?::\s*.+)?$", line);
    }

    private static string Signature(MethodInfo method) =>
        $"{method.Name}({string.Join(", ", method.GetParameters().Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";

    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        if (type.IsGenericParameter) return type.Name;
        var nullableValueType = Nullable.GetUnderlyingType(type);
        if (nullableValueType is not null) return Display(nullableValueType) + "?";
        var suffix = !type.IsValueType && nullability?.ReadState == NullabilityState.Nullable ? "?" : "";
        if (!type.IsGenericType) return (type.FullName ?? type.Name) + suffix;
        var name = (type.GetGenericTypeDefinition().FullName ?? type.Name).Split('`')[0];
        var arguments = type.GetGenericArguments();
        var infos = nullability?.GenericTypeArguments ?? [];
        return $"{name}<{string.Join(",", arguments.Select((argument, index) => Display(argument, index < infos.Length ? infos[index] : null)))}>" + suffix;
    }

    private static DiagramContract LoadContract() => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Contrato documental SCRUM-379 vacío");

    private static string FindDocumentationRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "Docs", "Workflow", "Terminar", "Core", "SCRUM-379-conectores-finales");
            if (Directory.Exists(candidate)) return candidate;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la documentación canónica de SCRUM-379");
    }

    private static string FindCoordinatorRoot()
    {
        var current = new DirectoryInfo(DocumentationRoot);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "tests")) && Directory.Exists(Path.Combine(current.FullName, "Docs"))) return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz del coordinador DocuArchiCore");
    }

    private sealed class DiagramContract
    {
        public string[] RequiredDiagrams { get; init; } = [];
        public string[] RequiredDocuments { get; init; } = [];
        public SourceFile[] SourceFiles { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }
    private sealed class SourceFile { public string Repository { get; init; } = ""; public string Path { get; init; } = ""; }
    private sealed class CodeSymbol
    {
        public string Diagram { get; init; } = "";
        public string Assembly { get; init; } = "";
        public string Type { get; init; } = "";
        public string? Method { get; init; }
        public string[]? Parameters { get; init; }
        public string? Return { get; init; }
        public Dictionary<string, string>? Properties { get; init; }
    }
}
