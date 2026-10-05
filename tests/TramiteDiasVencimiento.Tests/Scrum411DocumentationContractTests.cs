using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.GestorDocumental.Editor;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.Editor;
using MiApp.Repository.Repositorio.GestorDocumental.Editor;
using MiApp.Services.Service.GestorDocumental.Editor;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum411DocumentationContractTests
{
    private static readonly string DocumentationRoot = Path.Combine(
        FindCoreRoot(), "Docs", "GestorDocumental", "Editor", "ImageContent", "Core",
        "SCRUM-411-lectura-contenido-imagen-editor");
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_diagrams_exist_and_supported_mermaid_syntax_is_valid()
    {
        var contract = LoadContract();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);

        foreach (var required in contract.RequiredDiagrams)
        {
            var path = DiagramPath(required.File);
            Assert.True(File.Exists(path), $"{required.File}: diagrama requerido ausente");
            var text = File.ReadAllText(path);
            Assert.Contains("Convención", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(contract.Notation.Code, text, StringComparison.Ordinal);
            ValidateMermaid(required, text);
        }
    }

    [Fact]
    public void Diagram_code_references_resolve_to_source_compiled_owner_exact_overload_and_properties()
    {
        var contract = LoadContract();
        var assemblies = Assemblies();
        var roots = RepositoryRoots();
        var required = contract.RequiredDiagrams.Select(x => x.File).ToHashSet(StringComparer.Ordinal);

        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, required);
            Assert.True(roots.TryGetValue(symbol.SourceRepository, out var root),
                $"{symbol.Diagram}: repositorio desconocido {symbol.SourceRepository}");
            var source = Path.Combine(root!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.True(File.Exists(source),
                $"{symbol.Diagram}: archivo fuente ausente {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly),
                $"{symbol.Diagram}: assembly desconocido {symbol.Assembly}");
            var owner = assembly!.GetType(symbol.Type, false);
            Assert.True(owner is not null, $"{symbol.Diagram}: tipo inexistente {symbol.Type}");

            if (!string.IsNullOrWhiteSpace(symbol.Method))
            {
                var method = ResolveMethod(symbol, owner!);
                Assert.Equal(symbol.Return, Display(method.ReturnType, Nullability.Create(method.ReturnParameter)));
                Assert.Equal(owner, method.DeclaringType);
                var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";
                Assert.Contains(marker, File.ReadAllText(DiagramPath(symbol.Diagram)), StringComparison.Ordinal);
            }
            else
            {
                Assert.Contains($"CODE-TYPE: {symbol.Type}",
                    File.ReadAllText(DiagramPath(symbol.Diagram)), StringComparison.Ordinal);
            }

            foreach (var item in symbol.Properties ?? [])
            {
                var property = owner!.GetProperty(item.Key,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(property is not null, $"{symbol.Diagram}: propiedad inexistente {symbol.Type}.{item.Key}");
                Assert.Equal(item.Value, Display(property!.PropertyType, Nullability.Create(property)));
            }

            foreach (var interfaceName in symbol.Interfaces ?? [])
            {
                var contractType = owner!.Assembly.GetType(interfaceName, false);
                Assert.True(contractType is not null,
                    $"{symbol.Diagram}: interfaz inexistente {interfaceName}");
                Assert.True(contractType!.IsAssignableFrom(owner),
                    $"{symbol.Diagram}: {symbol.Type} no implementa {interfaceName}");
            }
        }
    }

    [Fact]
    public void Contract_is_explicit_and_only_declared_external_or_conceptual_symbols_skip_code_resolution()
    {
        var contract = LoadContract();
        Assert.NotEmpty(contract.CodeSymbols);
        Assert.NotEmpty(contract.ExternalSymbols);
        Assert.NotEmpty(contract.ConceptualSymbols);

        var external = new HashSet<string>(contract.ExternalSymbols, StringComparer.Ordinal);
        var conceptual = new HashSet<string>(contract.ConceptualSymbols, StringComparer.Ordinal);
        foreach (var required in contract.RequiredDiagrams)
        {
            var text = File.ReadAllText(DiagramPath(required.File));
            foreach (Match match in Regex.Matches(text, @"\[EXTERNAL\]\s+([A-Za-z0-9_]+)"))
                Assert.Contains(match.Groups[1].Value, external);
            foreach (Match match in Regex.Matches(text, @"\[CONCEPT\]\s+([A-Za-z0-9_]+)"))
                Assert.Contains(match.Groups[1].Value, conceptual);
        }

        foreach (var item in external)
            Assert.Contains(contract.RequiredDiagrams, x => File.ReadAllText(DiagramPath(x.File)).Contains($"[EXTERNAL] {item}", StringComparison.Ordinal));
        foreach (var item in conceptual)
            Assert.Contains(contract.RequiredDiagrams, x => File.ReadAllText(DiagramPath(x.File)).Contains($"[CONCEPT] {item}", StringComparison.Ordinal));
    }

    [Fact]
    public void Every_machine_readable_code_marker_is_declared_in_the_contract()
    {
        var contract = LoadContract();
        var expected = contract.CodeSymbols.Select(SymbolMarker).ToHashSet(StringComparer.Ordinal);
        var found = new HashSet<string>(StringComparer.Ordinal);
        foreach (var diagram in contract.RequiredDiagrams)
        {
            foreach (var line in File.ReadLines(DiagramPath(diagram.File)))
            {
                var trimmed = line.Trim().TrimStart('%').Trim();
                if (trimmed.StartsWith("CODE-REF:", StringComparison.Ordinal) ||
                    trimmed.StartsWith("CODE-TYPE:", StringComparison.Ordinal))
                    found.Add(trimmed);
            }
        }
        Assert.Equal(expected.OrderBy(x => x), found.OrderBy(x => x));
    }

    [Fact]
    public void Ci_docs_profile_executes_the_scrum_411_documentation_contract()
    {
        var workflow = Path.Combine(FindCoreRoot(), ".github", "workflows",
            "reusable-multirepo-backend-build.yml");
        Assert.True(File.Exists(workflow), $"workflow CI ausente: {workflow}");
        var text = File.ReadAllText(workflow);
        Assert.Contains("Validate documentation diagrams against compiled code", text, StringComparison.Ordinal);
        Assert.Contains("FullyQualifiedName~Scrum411DocumentationContractTests", text, StringComparison.Ordinal);
    }

    private static MethodInfo ResolveMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                          BindingFlags.Instance | BindingFlags.Static)
            .Where(x => x.Name == symbol.Method && x.GetGenericArguments().Length == symbol.GenericArity)
            .ToArray();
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
        Assert.True(blocks.Count == 1, $"{required.File}: debe contener exactamente un bloque Mermaid");
        var lines = blocks[0].Groups["body"].Value.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim()).Where(x => x.Length > 0 && !x.StartsWith("%%", StringComparison.Ordinal)).ToArray();
        Assert.True(lines.Length > 1, $"{required.File}: bloque Mermaid vacío");
        Assert.Equal(required.Kind, lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries)[0]);
        switch (required.Kind)
        {
            case "sequenceDiagram": ValidateSequence(required.File, lines); break;
            case "flowchart": ValidateFlowchart(required.File, lines); break;
            case "stateDiagram-v2": ValidateState(required.File, lines); break;
            case "classDiagram": ValidateClasses(required.File, lines); break;
            default: Assert.Fail($"{required.File}: tipo Mermaid no soportado {required.Kind}"); break;
        }
    }

    private static void ValidateSequence(string file, string[] lines)
    {
        var participants = lines.Skip(1)
            .Select(x => Regex.Match(x, @"^(?:actor|participant)\s+(\w+)\s+as\s+.+$"))
            .Where(x => x.Success).Select(x => x.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(participants);
        var depth = 0;
        foreach (var line in lines.Skip(1))
        {
            if (Regex.IsMatch(line, @"^(alt|opt|loop|par|critical|rect)\b")) depth++;
            else if (line == "end") { depth--; Assert.True(depth >= 0, $"{file}: bloque end sin apertura"); }
            var message = Regex.Match(line, @"^(\w+)(?:--?>>|->>)(\w+):");
            if (message.Success)
            {
                Assert.Contains(message.Groups[1].Value, participants);
                Assert.Contains(message.Groups[2].Value, participants);
            }
        }
        Assert.Equal(0, depth);
        Assert.Contains(lines, x => x.StartsWith("alt ", StringComparison.Ordinal));
    }

    private static void ValidateFlowchart(string file, string[] lines)
    {
        Assert.Matches(@"^flowchart\s+(LR|RL|TB|TD|BT)$", lines[0]);
        Assert.Contains(lines.Skip(1), x => x.Contains("-->", StringComparison.Ordinal) || x.Contains("-->|", StringComparison.Ordinal));
        foreach (var line in lines.Skip(1))
            Assert.True(line.Contains("-->", StringComparison.Ordinal) || Regex.IsMatch(line, @"^[A-Za-z][A-Za-z0-9_]*[\[(]"),
                $"{file}: instrucción flowchart no soportada: {line}");
    }

    private static void ValidateState(string file, string[] lines)
    {
        foreach (var line in lines.Skip(1))
            Assert.True(line.Contains("-->", StringComparison.Ordinal) || line.StartsWith("state ", StringComparison.Ordinal),
                $"{file}: instrucción stateDiagram no soportada: {line}");
        Assert.Contains(lines, x => x.StartsWith("[*] -->", StringComparison.Ordinal));
    }

    private static void ValidateClasses(string file, string[] lines)
    {
        var classes = lines.Skip(1).Select(x => Regex.Match(x, @"^class\s+(\w+)(?:\["".+""\])?$"))
            .Where(x => x.Success).Select(x => x.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(classes);
        foreach (var line in lines.Skip(1).Where(x => x.Contains("--", StringComparison.Ordinal) || x.Contains("..", StringComparison.Ordinal)))
        {
            var relation = Regex.Match(line, @"^(\w+)\s+(?:<\|\.\.|\.\.\|>|-->|\.\.>|o--|\*--)\s+(\w+)");
            Assert.True(relation.Success, $"{file}: relación classDiagram inválida: {line}");
            Assert.Contains(relation.Groups[1].Value, classes);
            Assert.Contains(relation.Groups[2].Value, classes);
        }
    }

    private static string SymbolMarker(CodeSymbol symbol) => string.IsNullOrWhiteSpace(symbol.Method)
        ? $"CODE-TYPE: {symbol.Type}"
        : $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";

    private static string Signature(MethodInfo method) =>
        $"{method.Name}({string.Join(',', method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";

    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        if (type.IsByRef) return Display(type.GetElementType()!, nullability?.ElementType) + "&";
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
        ["DocuArchi.Api"] = typeof(SolicitaEditorImageContentController).Assembly,
        ["MiApp.Services"] = typeof(ServiceSolicitaEditorImageContent).Assembly,
        ["MiApp.Repository"] = typeof(SolicitaEditorImageContentRepository).Assembly,
        ["MiApp.Models"] = typeof(RaEditorDocumentImage).Assembly,
        ["MiApp.DTOs"] = typeof(AppResponses<>).Assembly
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
            ["MiApp.Models"] = Path.Combine(parent, "MiApp.Models"),
            ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs")
        };
    }

    private static string DiagramPath(string file) => Path.Combine(DocumentationRoot, "Diagramas", file);
    private static DiagramContract LoadContract() => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Contrato documental SCRUM-411 vacío");

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs")) &&
                Directory.Exists(Path.Combine(current.FullName, "tests"))) return current.FullName;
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
        public int GenericArity { get; init; }
        public string[]? Parameters { get; init; }
        public string? Return { get; init; }
        public Dictionary<string, string>? Properties { get; init; }
        public string[]? Interfaces { get; init; }
    }
}
