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

public sealed class Scrum390DocumentationContractTests
{
    private static readonly string DocumentationRoot = Path.Combine(FindCoreRoot(), "Docs", "Workflow", "Terminar", "Core",
        "SCRUM-390-preview-transiciones-workflow");
    private static readonly string Root = Path.Combine(FindCoreRoot(), "Docs", "Workflow", "Terminar", "Core",
        "SCRUM-390-preview-transiciones-workflow", "Diagramas");

    [Fact]
    public void ContractDocuments_RequireNumericStateIdTokenAndForbidObsoleteHashSemantics()
    {
        var files = new[] { "01-Resumen.md", "03-Funciones.md", "05-Contratos-Api.md", "06-Documento-Tecnico-Frontend.md", "07-Pruebas.md", "09-Riesgos-Y-Compatibilidad.md" };
        var text = string.Join(Environment.NewLine, files.Select(file => File.ReadAllText(Path.Combine(DocumentationRoot, file))));

        Assert.Contains("TokenVersion: long", text, StringComparison.Ordinal);
        Assert.Contains("StateId", text, StringComparison.Ordinal);
        Assert.Contains("JSON number", text, StringComparison.Ordinal);
        Assert.DoesNotContain("token SHA-256 opaco", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("tokenVersion` es opaco", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("tokenVersion` opaco", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RequiredDiagrams_ExistAndHaveSupportedBalancedMermaid()
    {
        var contract = Load();
        Assert.Equal(4, contract.RequiredDiagrams.Length);
        Assert.Equal("[CODE]", contract.Notation.Code);
        Assert.Equal("[EXTERNAL]", contract.Notation.External);
        Assert.Equal("[CONCEPT]", contract.Notation.Concept);
        foreach (var item in contract.RequiredDiagrams)
        {
            var path = Path.Combine(Root, item.File);
            Assert.True(File.Exists(path), $"{item.File}: diagrama requerido ausente");
            var text = File.ReadAllText(path);
            var block = Regex.Match(text, "```mermaid\\s*\\r?\\n(?<body>[\\s\\S]*?)```");
            Assert.True(block.Success, $"{item.File}: bloque Mermaid ausente o inválido");
            var lines = block.Groups["body"].Value.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim()).Where(value => value.Length > 0).ToArray();
            Assert.StartsWith(item.Kind, lines[0], StringComparison.Ordinal);
            Assert.Equal(CountBlocks(lines, opening: true), CountBlocks(lines, opening: false));
            Assert.Contains("Convención", text, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void DiagramReferences_ResolveExactCompiledOwnerOverloadParametersAndReturn()
    {
        var contract = Load();
        var assemblies = new[]
        {
            typeof(WorkflowTransitionPreviewController).Assembly,
            typeof(WorkflowTransitionPreviewDto).Assembly,
            typeof(WorkflowPreviewTaskRow).Assembly,
            typeof(WorkflowTaskPreviewRepository).Assembly,
            typeof(ConsultarTransicionesDisponiblesService).Assembly
        }.Distinct().ToArray();

        foreach (var symbol in contract.CodeSymbols)
        {
            var owner = assemblies.Select(value => value.GetType(symbol.Type, false)).FirstOrDefault(value => value is not null);
            Assert.NotNull(owner);
            var candidates = owner!.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Where(value => value.Name == symbol.Method).ToArray();
            var matches = candidates.Where(value => value.GetParameters().Select(parameter => Display(parameter.ParameterType))
                .SequenceEqual(symbol.Parameters, StringComparer.Ordinal)).ToArray();
            Assert.True(matches.Length == 1,
                $"{symbol.Diagram}: firma inexistente o ambigua {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters)})");
            Assert.Equal(symbol.Return, Display(matches[0].ReturnType));
            var marker = $"CODE-REF: {symbol.Type}.{symbol.Method}({string.Join(',', symbol.Parameters)}) : {symbol.Return}";
            Assert.Contains(marker, File.ReadAllText(Path.Combine(Root, symbol.Diagram)), StringComparison.Ordinal);
        }

        foreach (var file in contract.RequiredDiagrams.Select(value => Path.Combine(Root, value.File)))
        foreach (Match marker in Regex.Matches(File.ReadAllText(file), @"CODE-TYPE:\s+([A-Za-z0-9_.]+)"))
            Assert.Contains(assemblies, assembly => assembly.GetType(marker.Groups[1].Value, false) is not null);
    }

    [Fact]
    public void OnlyDeclaredExternalAndConceptualSymbolsAreExcludedFromCodeResolution()
    {
        var contract = Load();
        var all = string.Join(Environment.NewLine,
            contract.RequiredDiagrams.Select(value => File.ReadAllText(Path.Combine(Root, value.File))));
        foreach (Match value in Regex.Matches(all, @"EXTERNAL\s+([A-Za-z0-9_]+)"))
            Assert.Contains(value.Groups[1].Value, contract.ExternalSymbols);
        foreach (Match value in Regex.Matches(all, @"CONCEPT\s+([A-Za-z0-9_]+)"))
            Assert.Contains(value.Groups[1].Value, contract.ConceptualSymbols);
    }

    private static int CountBlocks(string[] lines, bool opening) => lines.Count(value => opening
        ? Regex.IsMatch(value, @"^(alt|opt|loop|par|critical|rect)\b")
        : value == "end");

    private static string Display(Type type)
    {
        if (type == typeof(void)) return "void";
        if (type == typeof(int)) return "int";
        if (type == typeof(long)) return "long";
        if (type == typeof(string)) return "string";
        if (!type.IsGenericType) return type.Name;
        var name = type.Name[..type.Name.IndexOf('`')];
        return $"{name}<{string.Join(',', type.GetGenericArguments().Select(Display))}>";
    }

    private static Contract Load() => JsonSerializer.Deserialize<Contract>(
        File.ReadAllText(Path.Combine(Root, "diagram-contract.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

    private static string FindCoreRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "DocuArchiCore.csproj"))) return current.FullName;
            current = current.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la raíz DocuArchiCore.");
    }

    private sealed class Contract
    {
        public Notation Notation { get; init; } = new();
        public Diagram[] RequiredDiagrams { get; init; } = [];
        public string[] ExternalSymbols { get; init; } = [];
        public string[] ConceptualSymbols { get; init; } = [];
        public CodeSymbol[] CodeSymbols { get; init; } = [];
    }
    private sealed class Notation { public string Code { get; init; } = ""; public string External { get; init; } = ""; public string Concept { get; init; } = ""; }
    private sealed class Diagram { public string File { get; init; } = ""; public string Kind { get; init; } = ""; }
    private sealed class CodeSymbol { public string Diagram { get; init; } = ""; public string Type { get; init; } = ""; public string Method { get; init; } = ""; public string[] Parameters { get; init; } = []; public string Return { get; init; } = ""; }
}
