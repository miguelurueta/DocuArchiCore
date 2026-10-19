using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.GestorDocumental.Archivo;
using DocuArchi.Api.Controllers.GestorDocumental.EstructuraOrganica;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum400DocumentationContractTests
{
    private static readonly string DocumentationRoot = Path.Combine(FindCoreRoot(), "Docs", "GestorDocumental", "Expedientes", "Core", "SCRUM-400-catalogos-expediente");
    private static readonly NullabilityInfoContext Nullability = new();

    [Fact]
    public void Required_plain_text_diagrams_exist_and_follow_declared_notation()
    {
        var contract = LoadContract();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);
        foreach (var diagram in contract.RequiredDiagrams)
        {
            var path = Path.Combine(DocumentationRoot, "Diagramas", diagram);
            Assert.True(File.Exists(path), $"{diagram}: diagrama requerido ausente");
            var text = File.ReadAllText(path);
            Assert.DoesNotContain("```mermaid", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Convención", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("[CODE]", text, StringComparison.Ordinal);
            if (diagram == "02-Secuencia.md")
            {
                var openings = Regex.Matches(text, @"┌─+┐").Count;
                var closings = Regex.Matches(text, @"└[─┬]+┘").Count;
                Assert.True(openings > 0 && openings == closings,
                    $"{diagram}: cajas de texto inválidas; aperturas={openings}, cierres={closings}");
                Assert.Contains('▼', text);
            }
        }
    }

    [Fact]
    public void Required_mermaid_sequence_diagrams_exist_and_have_balanced_control_blocks()
    {
        var contract = LoadContract();
        Assert.NotEmpty(contract.RequiredMermaidDiagrams);
        foreach (var diagram in contract.RequiredMermaidDiagrams)
        {
            var path = Path.Combine(DocumentationRoot, "Diagramas", diagram);
            Assert.True(File.Exists(path), $"{diagram}: diagrama UML requerido ausente");
            var lines = File.ReadAllLines(path).Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
            Assert.Contains("```mermaid", lines);
            Assert.Contains("sequenceDiagram", lines);
            Assert.Contains(lines, x => x.StartsWith("actor ", StringComparison.Ordinal));
            Assert.Contains(lines, x => x.StartsWith("participant ", StringComparison.Ordinal));
            Assert.Contains(lines, x => x.StartsWith("Cliente->>", StringComparison.Ordinal));
            Assert.Equal(lines.Count(x => x.StartsWith("alt ", StringComparison.Ordinal)) + lines.Count(x => x.StartsWith("rect ", StringComparison.Ordinal)), lines.Count(x => x == "end"));
            Assert.Single(lines, x => x == "```");
        }
    }

    [Fact]
    public void Diagram_code_references_resolve_to_compiled_owner_exact_overload_and_source_file()
    {
        var contract = LoadContract();
        var assemblies = Assemblies();
        var repositories = RepositoryRoots();
        foreach (var symbol in contract.CodeSymbols)
        {
            Assert.Contains(symbol.Diagram, contract.RequiredDiagrams);
            Assert.True(repositories.TryGetValue(symbol.SourceRepository, out var root), $"{symbol.Diagram}: repositorio desconocido {symbol.SourceRepository}");
            Assert.True(File.Exists(Path.Combine(root!, symbol.SourcePath.Replace('/', Path.DirectorySeparatorChar))), $"{symbol.Diagram}: archivo fuente ausente {symbol.SourceRepository}/{symbol.SourcePath}");
            Assert.True(assemblies.TryGetValue(symbol.Assembly, out var assembly), $"{symbol.Diagram}: assembly desconocido {symbol.Assembly}");
            var owner = assembly!.GetType(symbol.Type, false);
            Assert.True(owner is not null, $"{symbol.Diagram}: tipo inexistente {symbol.Type}");
            if (!string.IsNullOrWhiteSpace(symbol.Method)) ValidateMethod(symbol, owner!);
            foreach (var property in symbol.Properties ?? [])
            {
                var reflected = owner!.GetProperty(property.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                Assert.True(reflected is not null, $"{symbol.Diagram}: propiedad inexistente {symbol.Type}.{property.Key}");
                Assert.Equal(property.Value, Display(reflected!.PropertyType, Nullability.Create(reflected)));
            }
        }
    }

    [Fact]
    public void Every_declared_method_has_the_exact_machine_readable_marker_in_its_diagram()
    {
        var contract = LoadContract();
        foreach (var symbol in contract.CodeSymbols.Where(x => !string.IsNullOrWhiteSpace(x.Method)))
        {
            var diagram = File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", symbol.Diagram));
            var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}) : {symbol.Return}";
            Assert.Contains(marker, diagram, StringComparison.Ordinal);
        }
        var declared = contract.CodeSymbols.Where(x => !string.IsNullOrWhiteSpace(x.Method))
            .Select(x => $"{x.Type}.{x.Method}").ToHashSet(StringComparer.Ordinal);
        foreach (var file in contract.RequiredDiagrams)
        foreach (Match marker in Regex.Matches(File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", file)), @"CODE-REF:\s*([\w.]+)\("))
            Assert.Contains(marker.Groups[1].Value, declared);
    }

    [Fact]
    public void Endpoints_preserve_authorization_routes_verbs_and_public_signatures()
    {
        AssertController(typeof(GestionExpedientesCreateModelController), "api/gestion-expedientes",
            ("GetCreateModel", "create-model", Type.EmptyTypes), ("GetTypes", "tipos-expediente", Type.EmptyTypes));
        AssertController(typeof(ArchivoCatalogosController), "api/archivo",
            ("Fondos", "fondos", Type.EmptyTypes), ("Ciclos", "ciclos", Type.EmptyTypes),
            ("Unidades", "unidades-conservacion", Type.EmptyTypes), ("TiposUnidad", "tipos-unidad-documental", Type.EmptyTypes));
        AssertController(typeof(EstructuraOrganicaController), "api/estructura-organica",
            ("Organigramas", "organigramas", Type.EmptyTypes), ("Areas", "areas", [typeof(int)]));
        // SCRUM-424 replaced the user directory endpoint with expediente-field autocomplete.
        var autocomplete = typeof(GestionExpedientesCreateModelController).GetMethod("Autocomplete",
            [typeof(ExpedienteAutocompleteRequestDto)]);
        Assert.NotNull(autocomplete);
        Assert.Equal("campos/autocomplete", autocomplete.GetCustomAttribute<HttpPostAttribute>()?.Template);
        Assert.Null(typeof(GestionExpedientesCreateModelController).Assembly.GetType(
            "DocuArchi.Api.Controllers.Usuarios.ResponsablesGestionController"));
    }

    private static void AssertController(Type controller, string route, params (string Method, string Template, Type[] Parameters)[] endpoints)
    {
        Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal(route, controller.GetCustomAttribute<RouteAttribute>()?.Template);
        foreach (var endpoint in endpoints)
        {
            var method = controller.GetMethod(endpoint.Method, endpoint.Parameters);
            Assert.True(method is not null, $"{controller.FullName}.{endpoint.Method}: sobrecarga inexistente");
            Assert.Equal(endpoint.Template, method!.GetCustomAttribute<HttpGetAttribute>()?.Template);
        }
    }

    private static void ValidateMethod(CodeSymbol symbol, Type owner)
    {
        var candidates = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static).Where(x => x.Name == symbol.Method).ToArray();
        var matches = candidates.Where(method => method.GetParameters().Select(parameter => Display(parameter.ParameterType, Nullability.Create(parameter))).SequenceEqual(symbol.Parameters ?? [], StringComparer.Ordinal)).ToArray();
        Assert.True(matches.Length == 1, $"{symbol.Diagram}: firma inexistente o ambigua {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters ?? [])}); candidatas: {string.Join(" | ", candidates.Select(Signature))}");
        Assert.Equal(symbol.Return, Display(matches[0].ReturnType, Nullability.Create(matches[0].ReturnParameter)));
        Assert.Equal(owner, matches[0].DeclaringType);
    }

    private static string Signature(MethodInfo method) => $"{method.Name}({string.Join(',', method.GetParameters().Select(x => Display(x.ParameterType, Nullability.Create(x))))}) : {Display(method.ReturnType, Nullability.Create(method.ReturnParameter))}";
    private static string Display(Type type, NullabilityInfo? nullability = null)
    {
        if (type.IsGenericParameter) return type.Name;
        var suffix = !type.IsValueType && nullability?.ReadState == NullabilityState.Nullable ? "?" : "";
        if (!type.IsGenericType) return (type.FullName ?? type.Name) + suffix;
        var name = (type.GetGenericTypeDefinition().FullName ?? type.Name).Split('`')[0];
        var args = type.GetGenericArguments(); var infos = nullability?.GenericTypeArguments ?? [];
        return $"{name}<{string.Join(',', args.Select((argument, index) => Display(argument, index < infos.Length ? infos[index] : null)))}>" + suffix;
    }

    private static Dictionary<string, Assembly> Assemblies() => new(StringComparer.Ordinal)
    {
        ["DocuArchi.Api"] = typeof(GestionExpedientesCreateModelController).Assembly,
        ["MiApp.Services"] = typeof(ExpedienteCreateModelService).Assembly,
        ["MiApp.Repository"] = typeof(ExpedienteTypeCatalogRepository).Assembly,
        ["MiApp.DTOs"] = typeof(ExpedienteCreateModelDto).Assembly
    };
    private static Dictionary<string, string> RepositoryRoots()
    {
        var core = FindCoreRoot(); var parent = Directory.GetParent(core)!.FullName;
        return new(StringComparer.Ordinal) { ["DocuArchiCore"] = core, ["DocuArchi.Api"] = Path.Combine(parent, "DocuArchi.Api"), ["MiApp.Services"] = Path.Combine(parent, "MiApp.Services"), ["MiApp.Repository"] = Path.Combine(parent, "MiApp.Repository"), ["MiApp.DTOs"] = Path.Combine(parent, "MiApp.DTOs") };
    }
    private static DiagramContract LoadContract() => JsonSerializer.Deserialize<DiagramContract>(File.ReadAllText(Path.Combine(DocumentationRoot, "Diagramas", "diagram-contract.json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new InvalidOperationException("Contrato documental SCRUM-400 vacío");
    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null) { if (Directory.Exists(Path.Combine(current.FullName, "Docs")) && Directory.Exists(Path.Combine(current.FullName, "tests"))) return current.FullName; current = current.Parent; }
        throw new DirectoryNotFoundException("No se encontró la raíz DocuArchiCore");
    }
    private sealed class DiagramContract { public int SchemaVersion { get; init; } public Notation Notation { get; init; } = new(); public string[] RequiredDiagrams { get; init; } = []; public string[] RequiredMermaidDiagrams { get; init; } = []; public CodeSymbol[] CodeSymbols { get; init; } = []; }
    private sealed class Notation { public string Code { get; init; } = ""; public string External { get; init; } = ""; public string Concept { get; init; } = ""; }
    private sealed class CodeSymbol { public string Diagram { get; init; } = ""; public string Assembly { get; init; } = ""; public string SourceRepository { get; init; } = ""; public string SourcePath { get; init; } = ""; public string Type { get; init; } = ""; public string? Method { get; init; } public string[]? Parameters { get; init; } public string? Return { get; init; } public Dictionary<string, string>? Properties { get; init; } }
}
