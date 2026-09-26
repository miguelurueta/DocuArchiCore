using System.Reflection;
using System.Text.RegularExpressions;
using DocuArchi.Api.Controllers.Workflow.Terminar;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationDocumentationDiagramsTests
{
    private static readonly string[] RequiredDiagrams =
    [
        "01-Casos-De-Uso.md",
        "02-Secuencia.md",
        "03-Estados.md",
        "04-Clases.md"
    ];

    [Fact]
    public void Scrum378_Diagrams_Exist_HavePlantUmlBlocks_AndReferenceRealCode()
    {
        ForceLoadReferencedAssemblies();

        var root = FindRepositoryRoot();
        var diagramDirectory = Path.Combine(
            root,
            "Docs",
            "Workflow",
            "Terminar",
            "Core",
            "SCRUM-378-eventos-configurables",
            "Diagramas");

        var failures = new List<string>();
        foreach (var fileName in RequiredDiagrams)
        {
            var path = Path.Combine(diagramDirectory, fileName);
            if (!File.Exists(path))
            {
                failures.Add($"{fileName}: required diagram file is missing.");
                continue;
            }

            var text = File.ReadAllText(path);
            ValidatePlantUmlBlocks(fileName, text, failures);
            ValidateCodeReferences(fileName, text, failures);
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    private static void ValidatePlantUmlBlocks(string fileName, string text, List<string> failures)
    {
        var blocks = Regex.Matches(
            text,
            "```plantuml\\s*(?<body>.*?)```",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);

        if (blocks.Count == 0)
        {
            failures.Add($"{fileName}: no plantuml block found.");
            return;
        }

        for (var index = 0; index < blocks.Count; index++)
        {
            var body = blocks[index].Groups["body"].Value;
            if (!Regex.IsMatch(body, "^\\s*@startuml\\s*$", RegexOptions.Multiline))
            {
                failures.Add($"{fileName}: plantuml block {index + 1} is missing @startuml.");
            }

            if (!Regex.IsMatch(body, "^\\s*@enduml\\s*$", RegexOptions.Multiline))
            {
                failures.Add($"{fileName}: plantuml block {index + 1} is missing @enduml.");
            }

            var altCount = Regex.Matches(body, "^\\s*alt\\b", RegexOptions.Multiline).Count;
            var endCount = Regex.Matches(body, "^\\s*end\\s*$", RegexOptions.Multiline).Count;
            if (endCount < altCount)
            {
                failures.Add($"{fileName}: plantuml block {index + 1} has {altCount} alt blocks but only {endCount} end statements.");
            }
        }
    }

    private static void ValidateCodeReferences(string fileName, string text, List<string> failures)
    {
        var rows = text
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Where(line => line.TrimStart().StartsWith("| CODE |", StringComparison.Ordinal))
            .ToArray();

        if (rows.Length == 0)
        {
            failures.Add($"{fileName}: no CODE reference rows found.");
            return;
        }

        foreach (var row in rows)
        {
            var columns = row.Split('|').Select(value => value.Trim()).ToArray();
            if (columns.Length < 7)
            {
                failures.Add($"{fileName}: invalid CODE row shape: {row}");
                continue;
            }

            var typeName = columns[3];
            var methodName = columns[4];
            var parameters = columns[5];
            var returnType = columns[6];
            var type = ResolveType(typeName);
            if (type is null)
            {
                failures.Add($"{fileName}: type not found: {typeName}");
                continue;
            }

            if (methodName.Equals("No aplica", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var expectedParameters = SplitParameters(parameters);
            var matches = type
                .GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Where(method => method.Name == methodName)
                .Select(method => new
                {
                    Method = method,
                    Parameters = method.GetParameters().Select(parameter => FormatType(parameter.ParameterType)).ToArray(),
                    ReturnType = FormatType(method.ReturnType)
                })
                .Where(candidate => candidate.Parameters.SequenceEqual(expectedParameters)
                    && candidate.ReturnType == returnType)
                .ToArray();

            if (matches.Length != 1)
            {
                var available = string.Join(
                    "; ",
                    type.GetMethods(BindingFlags.Instance | BindingFlags.Public)
                        .Where(method => method.Name == methodName)
                        .Select(method => $"{method.Name}({string.Join(";", method.GetParameters().Select(parameter => FormatType(parameter.ParameterType)))}) : {FormatType(method.ReturnType)}"));

                failures.Add(
                    $"{fileName}: method signature not found or ambiguous: {typeName}.{methodName}({parameters}) : {returnType}. Available: {available}");
            }
        }
    }

    private static string[] SplitParameters(string parameters) =>
        parameters.Equals("No aplica", StringComparison.OrdinalIgnoreCase)
            ? []
            : parameters.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static Type? ResolveType(string fullName) =>
        AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(assembly => assembly.GetType(fullName, throwOnError: false, ignoreCase: false))
            .FirstOrDefault(type => type is not null);

    private static string FormatType(Type type)
    {
        if (type.IsGenericParameter)
        {
            return type.Name;
        }

        if (type.IsArray)
        {
            return $"{FormatType(type.GetElementType()!)}[]";
        }

        if (!type.IsGenericType)
        {
            return type.FullName ?? type.Name;
        }

        var name = type.GetGenericTypeDefinition().FullName ?? type.Name;
        var tickIndex = name.IndexOf('`', StringComparison.Ordinal);
        if (tickIndex >= 0)
        {
            name = name[..tickIndex];
        }

        return $"{name}<{string.Join(",", type.GetGenericArguments().Select(FormatType))}>";
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "Docs"))
                && File.Exists(Path.Combine(directory.FullName, "tests", "TramiteDiasVencimiento.Tests", "TramiteDiasVencimiento.Tests.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate DocuArchiCore repository root.");
    }

    private static void ForceLoadReferencedAssemblies()
    {
        _ = typeof(WorkflowTaskTerminationsController).Assembly;
        _ = typeof(CompleteWorkflowTaskRequestDto).Assembly;
        _ = typeof(AppResponses<>).Assembly;
        _ = typeof(CompleteWorkflowTaskCommand).Assembly;
        _ = typeof(IWorkflowTaskTransitionRepository).Assembly;
        _ = typeof(ICompleteWorkflowTaskService).Assembly;
        _ = typeof(ActionResult<>).Assembly;
    }
}
