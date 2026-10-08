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
    public void Required_diagrams_are_present_and_structurally_valid()
    {
        foreach (var (contractRoot, contract) in LoadContracts())
        {
            Assert.NotEmpty(contract.RequiredDiagrams);
            foreach (var relativePath in contract.RequiredDiagrams)
            {
                var path = Path.Combine(contractRoot, relativePath);
                Assert.True(File.Exists(path), $"{contractRoot}: diagrama ausente: {relativePath}");
                ValidateDiagram(relativePath, File.ReadAllText(path), contract.SchemaVersion);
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

            if (contract.SchemaVersion >= 3)
            {
                Assert.False(string.IsNullOrWhiteSpace(symbol.SourceRepository),
                    $"{symbol.Diagram}: falta sourceRepository para {symbol.Type}");
                Assert.False(string.IsNullOrWhiteSpace(symbol.SourcePath),
                    $"{symbol.Diagram}: falta sourcePath para {symbol.Type}");
                var roots = RepositoryRoots();
                Assert.True(roots.TryGetValue(symbol.SourceRepository!, out var repositoryRoot),
                    $"{symbol.Diagram}: repositorio desconocido: {symbol.SourceRepository}");
                var source = Path.Combine(repositoryRoot!, symbol.SourcePath!.Replace('/', Path.DirectorySeparatorChar));
                Assert.True(File.Exists(source),
                    $"{symbol.Diagram}: archivo fuente ausente para {symbol.Type}: {symbol.SourceRepository}/{symbol.SourcePath}");
            }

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
                    .Select(x => x.Groups[1].Value);
                if (contract.SchemaVersion >= 3)
                {
                    labels = labels.Concat(Regex.Matches(text,
                            "^(?:boundary|control|entity|participant)\\s+\"\\[CODE\\]\\s*(?<name>[A-Za-z_][A-Za-z0-9_]*)\"",
                            RegexOptions.Multiline)
                        .Select(x => x.Groups["name"].Value));
                }
                labels = labels.Distinct(StringComparer.Ordinal);
                foreach (var label in labels) Assert.Contains(label, declaredNames);
            }
        }
    }

    [Fact]
    public void Version_3_contracts_declare_notation_and_apply_it_to_every_required_diagram()
    {
        foreach (var (contractRoot, contract) in LoadContracts().Where(x => x.Contract.SchemaVersion >= 3))
        {
            Assert.Equal("[CODE]", contract.Notation.Code);
            Assert.Equal("[EXTERNAL]", contract.Notation.External);
            Assert.Equal("[CONCEPT]", contract.Notation.Concept);
            foreach (var diagram in contract.RequiredDiagrams)
            {
                var text = File.ReadAllText(Path.Combine(contractRoot, diagram));
                Assert.Contains("Convención", text, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("[CODE]", text, StringComparison.Ordinal);
            }
        }
    }

    private static void ValidateMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(x => x.Name == symbol.Method)
            .ToList();
        Assert.True(candidates.Count > 0,
            $"{symbol.Diagram}: método inexistente: {symbol.Type}.{symbol.Method}");

        var matches = candidates.Where(method => method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x)))
            .SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToList();
        Assert.True(matches.Count == 1,
            $"{symbol.Diagram}: sobrecarga no resuelta de {symbol.Type}.{symbol.Method}({string.Join(", ", symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        var actualReturn = Display(matches[0].ReturnType, Nullability.Create(matches[0].ReturnParameter));
        Assert.True(string.Equals(symbol.Return, actualReturn, StringComparison.Ordinal),
            $"{symbol.Diagram}: retorno inconsistente en {symbol.Type}.{symbol.Method}; esperado {symbol.Return}, real {actualReturn}");
    }

    private static void ValidateDiagram(string file, string text, int schemaVersion)
    {
        var blocks = Regex.Matches(text, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```", RegexOptions.IgnoreCase);
        Assert.Equal(0, Regex.Matches(text, "```").Count % 2);

        var plantUmlBlocks = Regex.Matches(text, "```plantuml\\s*\\r?\\n(?<body>[\\s\\S]*?)```", RegexOptions.IgnoreCase);
        Assert.True(blocks.Count > 0 || plantUmlBlocks.Count > 0,
            $"{file}: no contiene bloque Mermaid o PlantUML cerrado");
        Assert.False(blocks.Count > 0 && plantUmlBlocks.Count > 0,
            $"{file}: no debe mezclar Mermaid y PlantUML en el mismo archivo");

        foreach (Match block in plantUmlBlocks)
            ValidatePlantUmlSequence(file, block.Groups["body"].Value);

        foreach (Match block in blocks)
        {
            var lines = block.Groups["body"].Value.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
            Assert.NotEmpty(lines);
            Assert.Contains(lines[0], new[] { "flowchart LR", "sequenceDiagram", "stateDiagram-v2", "classDiagram" });
            if (lines[0] == "sequenceDiagram") ValidateSequence(file, lines.Skip(1), schemaVersion >= 3);
            if (lines[0] == "classDiagram") ValidateClassDiagram(file, lines.Skip(1));
            if (schemaVersion >= 2 && lines[0] == "flowchart LR") ValidateFlowchart(file, lines.Skip(1));
            if (schemaVersion >= 2 && lines[0] == "stateDiagram-v2") ValidateStateDiagram(file, lines.Skip(1));
        }
    }

    private static void ValidatePlantUmlSequence(string file, string body)
    {
        var lines = body.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        Assert.True(lines.Count >= 3, $"{file}: bloque PlantUML vacío");
        Assert.Equal("@startuml", lines[0]);
        Assert.Equal("@enduml", lines[^1]);

        var participants = new HashSet<string>(StringComparer.Ordinal);
        var activations = new Dictionary<string, int>(StringComparer.Ordinal);
        var frameDepth = 0;
        var actorCount = 0;
        foreach (var line in lines.Skip(1).SkipLast(1))
        {
            var declaration = Regex.Match(line,
                "^(?<kind>actor|boundary|control|entity|participant)\\s+(?:\"[^\"]+\"\\s+as\\s+)?(?<alias>\\w+)$");
            if (declaration.Success)
            {
                Assert.True(participants.Add(declaration.Groups["alias"].Value),
                    $"{file}: lifeline duplicada: {declaration.Groups["alias"].Value}");
                if (declaration.Groups["kind"].Value == "actor") actorCount++;
                continue;
            }

            var activation = Regex.Match(line, "^(?<action>activate|deactivate)\\s+(?<alias>\\w+)$");
            if (activation.Success)
            {
                var alias = activation.Groups["alias"].Value;
                Assert.Contains(alias, participants);
                var current = activations.GetValueOrDefault(alias);
                current += activation.Groups["action"].Value == "activate" ? 1 : -1;
                Assert.True(current >= 0, $"{file}: deactivate sin activate para {alias}");
                activations[alias] = current;
                continue;
            }

            if (line.StartsWith("alt ", StringComparison.Ordinal)) { frameDepth++; continue; }
            if (line.StartsWith("else ", StringComparison.Ordinal))
            {
                Assert.True(frameDepth > 0, $"{file}: else sin fragmento alt");
                continue;
            }
            if (line == "end")
            {
                frameDepth--;
                Assert.True(frameDepth >= 0, $"{file}: end sin fragmento alt");
                continue;
            }

            var message = Regex.Match(line, "^(?<from>\\w+)\\s+(?:->|-->)\\s+(?<to>\\w+)\\s*:\\s*.+$");
            Assert.True(message.Success, $"{file}: sentencia PlantUML no reconocida: {line}");
            Assert.Contains(message.Groups["from"].Value, participants);
            Assert.Contains(message.Groups["to"].Value, participants);
        }

        Assert.Equal(1, actorCount);
        Assert.Equal(0, frameDepth);
        foreach (var activation in activations)
            Assert.True(activation.Value == 0, $"{file}: activación sin cerrar para {activation.Key}");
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

    private static void ValidateSequence(string file, IEnumerable<string> lines, bool requireActor)
    {
        var participants = new HashSet<string>(StringComparer.Ordinal);
        var activations = new Dictionary<string, int>(StringComparer.Ordinal);
        var depth = 0;
        var actorCount = 0;
        foreach (var line in lines)
        {
            if (requireActor)
                Assert.DoesNotMatch(@"&[A-Za-z0-9#]+;", line);
            var participant = Regex.Match(line, @"^(actor|participant)\s+(\w+)\s+as\s+.+$");
            if (participant.Success)
            {
                Assert.True(participants.Add(participant.Groups[2].Value), $"{file}: participante duplicado");
                if (participant.Groups[1].Value == "actor") actorCount++;
                continue;
            }
            var activation = Regex.Match(line, @"^(activate|deactivate)\s+(\w+)$");
            if (activation.Success)
            {
                var alias = activation.Groups[2].Value;
                Assert.Contains(alias, participants);
                var current = activations.GetValueOrDefault(alias);
                current += activation.Groups[1].Value == "activate" ? 1 : -1;
                Assert.True(current >= 0, $"{file}: deactivate sin activate para {alias}");
                activations[alias] = current;
                continue;
            }
            if (line.StartsWith("alt ", StringComparison.Ordinal) || line.StartsWith("opt ", StringComparison.Ordinal) || line.StartsWith("loop ", StringComparison.Ordinal)) { depth++; continue; }
            if (line.StartsWith("else ", StringComparison.Ordinal)) { Assert.True(depth > 0, $"{file}: else sin alt"); continue; }
            if (line == "end") { depth--; Assert.True(depth >= 0, $"{file}: end sin bloque"); continue; }
            var message = Regex.Match(line, @"^(\w+)(?:--?>>|--?x)(\w+):\s*.+$");
            Assert.True(message.Success, $"{file}: sintaxis de secuencia no reconocida: {line}");
            Assert.Contains(message.Groups[1].Value, participants);
            Assert.Contains(message.Groups[2].Value, participants);
        }
        Assert.Equal(0, depth);
        if (requireActor) Assert.Equal(1, actorCount);
        foreach (var activation in activations)
            Assert.True(activation.Value == 0, $"{file}: activación sin cerrar para {activation.Key}");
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

    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot();
        var parent = Directory.GetParent(core)?.FullName
            ?? throw new DirectoryNotFoundException("No se encontró la raíz multi-repo");
        return new(StringComparer.Ordinal)
        {
            ["DocuArchiCore"] = core,
            ["DocuArchi.Api"] = Path.Combine(parent, "DocuArchi.Api"),
            ["MiApp.Services"] = Path.Combine(parent, "MiApp.Services"),
            ["MiApp.Repository"] = Path.Combine(parent, "MiApp.Repository"),
            ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs")
        };
    }

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs"))
                && File.Exists(Path.Combine(current.FullName, "DocuArchiCore.csproj")))
                return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz de DocuArchiCore");
    }

    private sealed class DiagramContract
    {
        public int SchemaVersion { get; init; } = 1;
        public Notation Notation { get; init; } = new();
        public string[] RequiredDiagrams { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }

    private sealed class Notation
    {
        public string Code { get; init; } = "";
        public string External { get; init; } = "";
        public string Concept { get; init; } = "";
    }

    private sealed class CodeSymbol
    {
        public string Diagram { get; init; } = "";
        public string Assembly { get; init; } = "";
        public string? SourceRepository { get; init; }
        public string? SourcePath { get; init; }
        public string Type { get; init; } = "";
        public string? Method { get; init; }
        public string[]? Parameters { get; init; }
        public string? Return { get; init; }
        public Dictionary<string, string>? Properties { get; init; }
    }
}
