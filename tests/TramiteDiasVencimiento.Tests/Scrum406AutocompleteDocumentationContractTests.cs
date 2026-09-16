using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Autocomplete;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum406AutocompleteDocumentationContractTests
{
    private static readonly string DocumentationRoot = FindDocumentationRoot();
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_diagrams_exist_and_use_the_supported_mermaid_grammar()
    {
        var contract = LoadContract();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        foreach (var relativePath in contract.RequiredDiagrams)
        {
            var path = Path.Combine(DocumentationRoot, "Diagramas", relativePath);
            Assert.True(File.Exists(path), $"{relativePath}: diagrama requerido ausente");
            ValidateMermaid(relativePath, File.ReadAllText(path));
        }
    }

    [Fact]
    public void Diagram_references_resolve_to_source_compiled_owner_and_exact_overload()
    {
        var assemblies = Assemblies();
        var repositories = RepositoryRoots();
        var contract = LoadContract();

        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, contract.RequiredDiagrams);
            Assert.True(repositories.TryGetValue(symbol.SourceRepository, out var repository),
                $"{symbol.Diagram}: repositorio no permitido: {symbol.SourceRepository}");
            var source = Path.Combine(repository!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.True(File.Exists(source), $"{symbol.Diagram}: archivo fuente ausente para {symbol.Type}: {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly),
                $"{symbol.Diagram}: assembly no permitido: {symbol.Assembly}");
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
    public void Code_labels_and_exact_signatures_are_declared_by_contract()
    {
        var contract = LoadContract();
        var names = contract.CodeSymbols.Select(x => x.Type.Split('.').Last()).ToHashSet(StringComparer.Ordinal);
        foreach (var diagram in contract.RequiredDiagrams)
        {
            var text = File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", diagram));
            foreach (Match match in Regex.Matches(text, @"CODE:\s*([A-Za-z_][A-Za-z0-9_]*)"))
                Assert.Contains(match.Groups[1].Value, names);
        }

        foreach (var symbol in contract.CodeSymbols.Where(x => !string.IsNullOrWhiteSpace(x.Method)))
        {
            var text = File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", symbol.Diagram));
            var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(",", symbol.Parameters ?? [])}) : {symbol.Return}";
            Assert.Contains(marker, text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Endpoint_preserves_route_authorization_verb_and_public_contract()
    {
        var controller = typeof(ConsultaPreviaRadicadoController);
        Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/radicacion/consulta-previa", controller.GetCustomAttribute<RouteAttribute>()?.Template);
        var method = controller.GetMethod(nameof(ConsultaPreviaRadicadoController.GetAutocompleteAsync),
            [typeof(long), typeof(string), typeof(ConsultaPreviaRadicadoAutocompleteRequestDto), typeof(CancellationToken)]);
        Assert.NotNull(method);
        Assert.Equal("plantillas/{idPlantilla:long}/campos/{nombreCanonico}/autocomplete",
            method!.GetCustomAttribute<HttpPostAttribute>()?.Template);
        Assert.Equal(typeof(Task<ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>>), method.ReturnType);
    }

    private static void ValidateMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
            .Where(x => x.Name == symbol.Method).ToArray();
        var matches = candidates.Where(method => method.GetParameters().Select(parameter =>
            Display(parameter.ParameterType, Nullability.Create(parameter))).SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
        Assert.True(matches.Length == 1,
            $"{symbol.Diagram}: firma inexistente o ambigua: {symbol.Type}.{symbol.Method}({string.Join(", ", symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        Assert.Equal(symbol.Return, Display(matches[0].ReturnType, Nullability.Create(matches[0].ReturnParameter)));
        Assert.Equal(owner, matches[0].DeclaringType);
    }

    private static void ValidateMermaid(string file, string text)
    {
        var blocks = Regex.Matches(text, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```", RegexOptions.IgnoreCase);
        Assert.Equal(1, blocks.Count);
        Assert.Equal(0, Regex.Matches(text, "```").Count % 2);
        var lines = blocks[0].Groups["body"].Value.Split('\n').Select(x => x.Trim())
            .Where(x => x.Length > 0 && !x.StartsWith("%%", StringComparison.Ordinal)).ToArray();
        Assert.Contains(lines[0], new[] { "flowchart LR", "sequenceDiagram", "stateDiagram-v2", "classDiagram" });
        if (lines[0] == "sequenceDiagram") ValidateSequence(file, lines.Skip(1));
        if (lines[0] == "classDiagram") ValidateClasses(file, lines.Skip(1));
        if (lines[0] == "flowchart LR") ValidateFlow(file, lines.Skip(1));
        if (lines[0] == "stateDiagram-v2") ValidateStates(file, lines.Skip(1));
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
        var declarations = content.Select(x => Regex.Match(x, @"^class\s+(\w+)$")).Where(x => x.Success)
            .Select(x => x.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(declarations);
        foreach (var line in content.Where(x => !x.StartsWith("class ")))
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
            Assert.Matches(@"^\w+(?:\[[^\]]+\]|\{[^}]+\})?\s*-->(?:\|[^|]+\|)?\s*\w+(?:\[[^\]]+\]|\{[^}]+\})?$", line);
    }

    private static void ValidateStates(string file, IEnumerable<string> lines)
    {
        foreach (var line in lines)
            Assert.Matches(@"^(?:\[\*\]|\w+)\s*-->\s*(?:\[\*\]|\w+)(?::\s*.+)?$", line);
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

    private static Dictionary<string, Assembly> Assemblies() => new(StringComparer.Ordinal)
    {
        ["DocuArchi.Api"] = typeof(ConsultaPreviaRadicadoController).Assembly,
        ["MiApp.Services"] = typeof(ConsultaPreviaRadicadoAutocompleteService).Assembly,
        ["MiApp.Repository"] = typeof(ConsultaPreviaRadicadoAutocompleteRepository).Assembly,
        ["MiApp.DTOs"] = typeof(ConsultaPreviaRadicadoAutocompleteRequestDto).Assembly,
        ["MiApp.Models"] = typeof(ConsultaPreviaRadicadoAutocompleteQuery).Assembly
    };

    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot();
        var parent = Directory.GetParent(core)?.FullName ?? throw new DirectoryNotFoundException("No existe raíz multirepo");
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["DocuArchiCore"] = core,
            ["DocuArchi.Api"] = Path.Combine(parent, "DocuArchi.Api"),
            ["MiApp.Services"] = Path.Combine(parent, "MiApp.Services"),
            ["MiApp.Repository"] = Path.Combine(parent, "MiApp.Repository"),
            ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs"),
            ["MiApp.Models"] = Path.Combine(parent, "MiApp.Models")
        };
    }

    private static DiagramContract LoadContract() => JsonSerializer.Deserialize<DiagramContract>(
        File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Contrato documental SCRUM-406 vacío");

    private static string FindDocumentationRoot() => Path.Combine(FindCoreRoot(), "Docs", "Radicacion", "ConsultaPrevia", "Core", "SCRUM-406-api-autocomplete-consulta-previa");

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "Docs")) && Directory.Exists(Path.Combine(current.FullName, "tests"))) return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz DocuArchiCore");
    }

    private sealed class DiagramContract
    {
        public string[] RequiredDiagrams { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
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
