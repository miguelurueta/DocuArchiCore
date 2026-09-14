using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos;
using MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using Xunit;

public sealed class InstrumentosArchivisticosDocumentationContractTests
{
    private static readonly string DocsRoot = FindDocsRoot();
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_mermaid_diagrams_are_present_and_structurally_valid()
    {
        foreach (var (contractRoot, contract) in LoadContracts())
        {
            Assert.NotEmpty(contract.RequiredDiagrams);
            foreach (var relativePath in contract.RequiredDiagrams)
            {
                var path = Path.Combine(contractRoot, relativePath);
                Assert.True(File.Exists(path), $"{contractRoot}: diagrama ausente: {relativePath}");
                ValidateMermaid(relativePath, File.ReadAllText(path), contract.SchemaVersion);
            }
        }
    }

    [Fact]
    public void Code_references_resolve_to_compiled_types_members_and_exact_signatures()
    {
        var assemblies = new Dictionary<string, Assembly>(StringComparer.Ordinal)
        {
            ["DocuArchi.Api"] = typeof(InstrumentosArchivisticosController).Assembly,
            ["MiApp.Services"] = typeof(InstrumentoArchivisticoQueryService).Assembly,
            ["MiApp.Repository"] = typeof(InstrumentoArchivisticoRepository).Assembly,
            ["MiApp.DTOs"] = typeof(InstrumentoArchivisticoDto).Assembly
        };

        foreach (var (_, contract) in LoadContracts())
        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.True(contract.RequiredDiagrams.Contains(symbol.Diagram, StringComparer.Ordinal),
                $"{symbol.Diagram}: referencia asociada a un diagrama no requerido: {symbol.Type}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly),
                $"{symbol.Diagram}: assembly no permitido: {symbol.Assembly}");
            var type = assembly!.GetType(symbol.Type, throwOnError: false);
            Assert.True(type is not null, $"{symbol.Diagram}: tipo inexistente: {symbol.Type}");

            if (!string.IsNullOrWhiteSpace(symbol.Method))
                ValidateMethod(symbol, type!);

            foreach (var expected in symbol.Properties ?? [])
            {
                var property = type!.GetProperty(expected.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(property is not null, $"{symbol.Diagram}: propiedad inexistente: {symbol.Type}.{expected.Key}");
                Assert.Equal(expected.Value, Display(property!.PropertyType, Nullability.Create(property)));
            }
        }
    }

    [Fact]
    public void Every_code_label_in_diagrams_is_declared_in_contract()
    {
        foreach (var (contractRoot, contract) in LoadContracts())
        {
            var declaredNames = contract.CodeSymbols.Select(x => x.Type.Split('.').Last()).ToHashSet(StringComparer.Ordinal);
            foreach (var diagram in contract.RequiredDiagrams)
            {
                var text = File.ReadAllText(Path.Combine(contractRoot, diagram));
                var labels = Regex.Matches(text, @"CODE:\s*([A-Za-z_][A-Za-z0-9_]*)")
                    .Select(x => x.Groups[1].Value).Distinct(StringComparer.Ordinal);
                foreach (var label in labels) Assert.Contains(label, declaredNames);
            }
        }
    }

    private static void ValidateMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(x => x.Name == symbol.Method)
            .ToList();
        Assert.NotEmpty(candidates);

        var matches = candidates.Where(method => method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x)))
            .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToList();
        Assert.True(matches.Count == 1,
            $"{symbol.Diagram}: sobrecarga no resuelta de {symbol.Type}.{symbol.Method}({string.Join(", ", symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        Assert.Equal(symbol.Return, Display(matches[0].ReturnType, Nullability.Create(matches[0].ReturnParameter)));
    }

    private static void ValidateMermaid(string file, string text, int schemaVersion)
    {
        var blocks = Regex.Matches(text, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```", RegexOptions.IgnoreCase);
        Assert.True(blocks.Count > 0, $"{file}: no contiene bloque Mermaid cerrado");
        Assert.Equal(0, Regex.Matches(text, "```").Count % 2);

        foreach (Match block in blocks)
        {
            var lines = block.Groups["body"].Value.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
            Assert.NotEmpty(lines);
            Assert.Contains(lines[0], new[] { "flowchart LR", "sequenceDiagram", "stateDiagram-v2", "classDiagram" });
            if (lines[0] == "sequenceDiagram") ValidateSequence(file, lines.Skip(1));
            if (lines[0] == "classDiagram") ValidateClassDiagram(file, lines.Skip(1));
            if (schemaVersion >= 2 && lines[0] == "flowchart LR") ValidateFlowchart(file, lines.Skip(1));
            if (schemaVersion >= 2 && lines[0] == "stateDiagram-v2") ValidateStateDiagram(file, lines.Skip(1));
        }
    }

    private static void ValidateFlowchart(string file, IEnumerable<string> lines)
    {
        var nodes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var relation = Regex.Match(line, @"^(\w+)(?:\[[^\]]+\])?\s*-->\s*(\w+)(?:\[[^\]]+\])?$");
            Assert.True(relation.Success, $"{file}: sintaxis flowchart no reconocida: {line}");
            nodes.Add(relation.Groups[1].Value);
            nodes.Add(relation.Groups[2].Value);
        }
        Assert.NotEmpty(nodes);
    }

    private static void ValidateStateDiagram(string file, IEnumerable<string> lines)
    {
        var count = 0;
        foreach (var line in lines)
        {
            var transition = Regex.Match(line, @"^(?:\[\*\]|\w+)\s*-->\s*(?:\[\*\]|\w+)(?::\s*.+)?$");
            Assert.True(transition.Success, $"{file}: transición de estado no reconocida: {line}");
            count++;
        }
        Assert.True(count > 0, $"{file}: el diagrama de estados no contiene transiciones");
    }

    private static void ValidateSequence(string file, IEnumerable<string> lines)
    {
        var participants = new HashSet<string>(StringComparer.Ordinal);
        var depth = 0;
        foreach (var line in lines)
        {
            var participant = Regex.Match(line, @"^participant\s+(\w+)\s+as\s+.+$");
            if (participant.Success) { Assert.True(participants.Add(participant.Groups[1].Value), $"{file}: participante duplicado"); continue; }
            if (line.StartsWith("alt ", StringComparison.Ordinal) || line.StartsWith("opt ", StringComparison.Ordinal) || line.StartsWith("loop ", StringComparison.Ordinal)) { depth++; continue; }
            if (line.StartsWith("else ", StringComparison.Ordinal)) { Assert.True(depth > 0, $"{file}: else sin alt"); continue; }
            if (line == "end") { depth--; Assert.True(depth >= 0, $"{file}: end sin bloque"); continue; }
            var message = Regex.Match(line, @"^(\w+)(?:--?>>|--?x)(\w+):\s*.+$");
            Assert.True(message.Success, $"{file}: sintaxis de secuencia no reconocida: {line}");
            Assert.Contains(message.Groups[1].Value, participants);
            Assert.Contains(message.Groups[2].Value, participants);
        }
        Assert.Equal(0, depth);
    }

    private static void ValidateClassDiagram(string file, IEnumerable<string> lines)
    {
        var declarations = lines.Select(x => Regex.Match(x, @"^class\s+(\w+)(?:\[.+\])?$")).Where(x => x.Success)
            .Select(x => x.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(declarations);
        foreach (var line in lines.Where(x => !x.StartsWith("class ", StringComparison.Ordinal)))
        {
            var relation = Regex.Match(line, @"^(\w+)\s+(?:-->|\.\.\|>|--\|>)\s+(\w+)$");
            Assert.True(relation.Success, $"{file}: relación de clase no reconocida: {line}");
            Assert.Contains(relation.Groups[1].Value, declarations);
            Assert.Contains(relation.Groups[2].Value, declarations);
        }
    }

    private static string Signature(MethodInfo method) =>
        $"{method.Name}({string.Join(", ", method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";

    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        if (type.IsGenericParameter) return type.Name;
        var suffix = !type.IsValueType && nullability?.ReadState == NullabilityState.Nullable ? "?" : "";
        if (!type.IsGenericType) return (type.FullName ?? type.Name) + suffix;
        var name = (type.GetGenericTypeDefinition().FullName ?? type.Name).Split('`')[0];
        var arguments = type.GetGenericArguments();
        var infos = nullability?.GenericTypeArguments ?? [];
        return $"{name}<{string.Join(",", arguments.Select((argument, index) => Display(argument, index < infos.Length ? infos[index] : null)))}>" + suffix;
    }

    private static IReadOnlyList<(string Root, DiagramContract Contract)> LoadContracts()
    {
        var files = Directory.GetFiles(DocsRoot, "diagram-contract.json", SearchOption.AllDirectories);
        Assert.NotEmpty(files);
        return files.Select(file => (Path.GetDirectoryName(file)!, JsonSerializer.Deserialize<DiagramContract>(
            File.ReadAllText(file), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException($"Contrato de diagramas vacío: {file}"))).ToList();
    }

    [Fact]
    public void Every_referenced_method_has_an_exact_machine_readable_signature_in_its_diagram()
    {
        foreach (var (contractRoot, contract) in LoadContracts().Where(x => x.Contract.SchemaVersion >= 2))
        foreach (var group in contract.CodeSymbols.Where(x => !string.IsNullOrWhiteSpace(x.Method)).GroupBy(x => x.Diagram))
        {
            var text = File.ReadAllText(Path.Combine(contractRoot, group.Key));
            foreach (var symbol in group)
            {
                var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(",", symbol.Parameters ?? [])}) : {symbol.Return}";
                Assert.Contains(marker, text, StringComparison.Ordinal);
            }
        }
    }

    private static string FindDocsRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "Docs", "GestionDocumental", "InstrumentosArchivisticos", "Core");
            if (Directory.Exists(candidate)) return candidate;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la carpeta canónica de InstrumentosArchivisticos/Core");
    }

    private sealed class DiagramContract
    {
        public int SchemaVersion { get; init; } = 1;
        public string[] RequiredDiagrams { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }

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
