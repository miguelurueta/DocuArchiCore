using System.Text.RegularExpressions;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowErrorCatalogDocumentationTests
{
    [Fact]
    public void PublicAndTechnicalCodesHaveDocumentedDescriptions()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "DocuArchiCore.csproj"))) directory = directory.Parent;
        Assert.NotNull(directory);
        var root = directory!.FullName;
        var docs = File.ReadAllText(Path.Combine(root, "Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/05-Contratos-Api.md"));
        docs += File.ReadAllText(Path.Combine(root, "Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/05-Contratos-Api.md"));
        foreach (var file in new[] { "WorkflowTerminationErrors.cs", "WorkflowTerminationDiagnostics.cs" })
        {
            var source = File.ReadAllText(Path.GetFullPath(Path.Combine(root, "../MiApp.Services/Service/Workflow/Terminar/Errors", file)));
            foreach (var code in Regex.Matches(source, "\"((?:WORKFLOW|EMAIL)_[A-Z_]+)\"").Select(match => match.Groups[1].Value).Distinct())
                Assert.Contains("`" + code + "`", docs, StringComparison.Ordinal);
        }
        Assert.Contains("Descripción", docs, StringComparison.Ordinal);
        Assert.Contains("Acción recomendada", docs, StringComparison.Ordinal);
    }
}
