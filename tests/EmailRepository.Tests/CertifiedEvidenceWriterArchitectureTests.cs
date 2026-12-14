using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace EmailRepository.Tests;

public sealed class CertifiedEvidenceWriterArchitectureTests
{
    [Fact]
    public void ProductionCallersDoNotBypassCertifiedPreparationWithLegacyCrud()
    {
        var root = Scrum246DocumentationDiagramsContractTests.Root;
        var satellites = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM244_SATELLITE_ROOT") ?? Path.Combine(root, ".."));
        var violations = new List<string>();
        foreach (var (repo, folder) in new[] { ("MiApp.Services", "Service"), ("DocuArchi.Api", "Controllers"), ("DocuArchi.Api", "Infrastructure") })
        {
            var directory = Path.Combine(satellites, repo, folder);
            Assert.True(Directory.Exists(directory), "Required production scope missing: " + directory);
            foreach (var file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
            {
                var syntax = CSharpSyntaxTree.ParseText(File.ReadAllText(file)).GetRoot();
                foreach (var call in syntax.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    var name = call.Expression switch { MemberAccessExpressionSyntax m => m.Name.Identifier.ValueText, MemberBindingExpressionSyntax m => m.Name.Identifier.ValueText, IdentifierNameSyntax n => n.Identifier.ValueText, _ => "" };
                    if (name is "RegistrarEvidenciaCertificadaAsync" or "ActualizarEvidenciaCertificadaAsync")
                        violations.Add(Path.GetRelativePath(satellites, file) + ": " + name);
                }
                if (syntax.DescendantTokens().Any(t => t.ValueText.Contains("ra_email_evidencia_certificada", StringComparison.OrdinalIgnoreCase)))
                    violations.Add(Path.GetRelativePath(satellites, file) + ": direct evidence-table access outside Repository");
            }
        }
        Assert.True(violations.Count == 0, "Legacy evidence CRUD has no concurrent uniqueness guarantee. A new caller requires reviewed persistence design and replacement of this guard:\n" + string.Join("\n", violations));
    }
}
