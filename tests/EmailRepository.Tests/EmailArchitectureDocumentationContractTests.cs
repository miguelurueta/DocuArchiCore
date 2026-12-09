using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace EmailRepository.Tests;

// Source semantic analysis complements the existing compiled SCRUM-242/244/245/246 tests.
// It includes private/local functions, partial types and positional record properties.
public sealed class EmailArchitectureDocumentationDiagramsContractTests
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };
    private static string Root => Scrum246DocumentationDiagramsContractTests.Root;
    // CI validates submitted documentation against separately reconstructed satellites.
    private static string SatelliteRoot => Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM244_SATELLITE_ROOT") ?? Path.Combine(Root, ".."));
    private static string Docs => Path.Combine(Root, "Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono");
    private static readonly (string Repo, string Path)[] Scope = [
        ("MiApp.Services", "Service/Email"), ("MiApp.Repository", "Repositorio/Email"),
        ("MiApp.DTOs", "DTOs/Email"), ("MiApp.Models", "Models/Email"),
        ("MiApp.DTOs", "DTOs/Utilidades/AppResponses.cs"),
        ("MiApp.DTOs", "DTOs/Errors/AppError.cs"),
        ("MiApp.Repository", "Repositorio/DataAccess/DapperCrudEngine.cs"),
        ("MiApp.Repository", "Repositorio/DataAccess/DapperCrudEngine.Transactions.cs"),
        ("MiApp.Repository", "Repositorio/DataAccess/DapperCrudEngine.Despacho.cs"),
        ("MiApp.Repository", "Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs"),
        ("MiApp.Repository", "Repositorio/DataAccess/DapperCrudEngine.PreparacionCertificada.cs"),
        ("DocuArchi.Api", "Controllers/Email"),
        ("DocuArchi.Api", "Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs"),
        ("DocuArchi.Api", "Infrastructure/DependencyInjection/EmailConfigurationExtensions.cs"),
        ("DocuArchi.Api", "Infrastructure/DependencyInjection/HttpEmailAttachmentContextAccessor.cs")
    ];
    private static readonly SymbolDisplayFormat Full = SymbolDisplayFormat.FullyQualifiedFormat
        .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier | SymbolDisplayMiscellaneousOptions.UseSpecialTypes);
    private static string Type(ITypeSymbol t) => t.ToDisplayString(Full).Replace("global::", "");
    public sealed record Entry(string Repo, string File, string Owner, string Kind, string Name, string Signature,
        string Identity, string Parameters, string Returns, string[] Dependencies, string[] Attributes, bool Required, string Description);
    public sealed record Source(string Repo, string File, string Sha256);
    public sealed record Inventory(Source[] Sources, Entry[] Symbols);
    private static readonly Lazy<Inventory> Current = new(ReadCurrent);
    private static Inventory ReadCurrent()
    {
        var files = Scope.SelectMany(s => {
            var full = Path.GetFullPath(Path.Combine(SatelliteRoot, s.Repo, s.Path));
            Assert.True(File.Exists(full) || Directory.Exists(full), $"{s.Repo}/{s.Path}: scope required but absent");
            return (File.Exists(full) ? new[] { full } : Directory.GetFiles(full, "*.cs", SearchOption.AllDirectories))
                .Select(f => (Repo: s.Repo, File: Path.GetRelativePath(Path.Combine(SatelliteRoot, s.Repo), f).Replace('\\', '/'), Full: f));
        }).OrderBy(f => f.Repo, StringComparer.Ordinal).ThenBy(f => f.File, StringComparer.Ordinal).ToArray();
        var trees = files.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f.Full), new CSharpParseOptions(LanguageVersion.Preview), f.Full)).ToArray();
        var globals = CSharpSyntaxTree.ParseText("global using System; global using System.IO; global using System.Linq; global using System.Collections.Generic; global using System.Threading; global using System.Threading.Tasks; global using System.Net.Http;", new CSharpParseOptions(LanguageVersion.Preview));
        var paths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Concat(Directory.GetFiles(AppContext.BaseDirectory, "*.dll"))
            .Where(p => Path.GetFileName(p) != "EmailRepository.Tests.dll" && Path.GetFileName(p) != "DocuArchi.Api.dll")
            .GroupBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase).Select(g => g.First());
        var compilation = CSharpCompilation.Create("EmailDocumentationSourceReview", trees.Append(globals),
            paths.Select(p => MetadataReference.CreateFromFile(p)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        Assert.True(errors.Length == 0, "Semantic source review cannot resolve code:\n" + string.Join("\n", errors.Select(e => e.ToString())));
        var result = new List<Entry>();
        for (var i = 0; i < trees.Length; i++)
        {
            var model = compilation.GetSemanticModel(trees[i]); var file = files[i];
            void Add(ISymbol symbol, SyntaxNode node)
            {
                if (symbol is IMethodSymbol { MethodKind: MethodKind.PropertyGet or MethodKind.PropertySet }) return;
                var owner = symbol is INamedTypeSymbol nt ? Type(nt) : Type(symbol.ContainingType!);
                var kind = symbol switch { INamedTypeSymbol t => t.TypeKind.ToString().ToLowerInvariant(), IMethodSymbol m => m.MethodKind == MethodKind.LocalFunction ? "function" : m.MethodKind == MethodKind.Constructor ? "constructor" : "method", IPropertySymbol => "property", IFieldSymbol => "field", _ => "unknown" };
                var parameters = symbol is IMethodSymbol method ? string.Join(", ", method.Parameters.Select(p =>
                    (p.RefKind == RefKind.None ? "" : p.RefKind.ToString().ToLowerInvariant() + " ") + p.Name + ": " + Type(p.Type) + (p.IsOptional ? " = default" : ""))) : "No aplica";
                var returns = symbol switch { IMethodSymbol { MethodKind: MethodKind.Constructor } => "No aplica", IMethodSymbol m => Type(m.ReturnType), IPropertySymbol p => Type(p.Type), IFieldSymbol f => Type(f.Type), _ => "No aplica" };
                var name = symbol is IMethodSymbol { MethodKind: MethodKind.Constructor } ? ".ctor" : symbol.Name;
                if (symbol is IMethodSymbol { IsGenericMethod: true } generic) name += "<" + string.Join(", ", generic.TypeParameters.Select(p => p.Name)) + ">";
                var signature = symbol is IMethodSymbol ? name + "(" + parameters + "): " + returns : symbol is INamedTypeSymbol ? owner : name + ": " + returns;
                var deps = symbol is INamedTypeSymbol type ? type.Interfaces.Select(Type).Concat(type.BaseType is null ? [] : new[] { Type(type.BaseType) })
                    : symbol is IMethodSymbol ctor && ctor.MethodKind == MethodKind.Constructor ? ctor.Parameters.Select(p => Type(p.Type)) : Enumerable.Empty<string>();
                var attrs = symbol.GetAttributes().Select(a => a.ToString() ?? "").Order(StringComparer.Ordinal).ToArray();
                var required = symbol is IPropertySymbol { IsRequired: true } || attrs.Any(a => a.StartsWith("System.ComponentModel.DataAnnotations.RequiredAttribute", StringComparison.Ordinal));
                // Documentation IDs distinguish namespaces, generic arity, owner and overloads.
                var identity = symbol.GetDocumentationCommentId() ?? owner + "::" + signature;
                if (symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction })
                    identity += "@" + (symbol.ContainingSymbol.GetDocumentationCommentId() ?? symbol.ContainingSymbol.ToDisplayString(Full));
                var xml = symbol.GetDocumentationCommentXml();
                var description = string.IsNullOrWhiteSpace(xml) ? "Declaraci\u00f3n implementada; consultar el archivo fuente." : System.Text.RegularExpressions.Regex.Replace(xml, "<[^>]+>", " ").Trim();
                result.Add(new(file.Repo, file.File, owner, kind, name, signature, identity, parameters, returns,
                    deps.Order(StringComparer.Ordinal).ToArray(), attrs, required, string.Join(" ", description.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))));
            }
            foreach (var node in trees[i].GetRoot().DescendantNodes())
            {
                ISymbol? symbol = node switch {
                    BaseTypeDeclarationSyntax n => model.GetDeclaredSymbol(n),
                    MethodDeclarationSyntax n => model.GetDeclaredSymbol(n),
                    ConstructorDeclarationSyntax n => model.GetDeclaredSymbol(n),
                    PropertyDeclarationSyntax n => model.GetDeclaredSymbol(n),
                    LocalFunctionStatementSyntax n => model.GetDeclaredSymbol(n),
                    VariableDeclaratorSyntax n when n.Parent?.Parent is FieldDeclarationSyntax => model.GetDeclaredSymbol(n),
                    EnumMemberDeclarationSyntax n => model.GetDeclaredSymbol(n),
                    _ => null
                };
                if (symbol is not null) Add(symbol, node);
                if (node is TypeDeclarationSyntax declaration && model.GetDeclaredSymbol(declaration) is INamedTypeSymbol type)
                {
                    foreach (var member in type.GetMembers().Where(m => m.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == trees[i] && r.GetSyntax() is ParameterSyntax)))
                        Add(member, member.DeclaringSyntaxReferences.First(r => r.SyntaxTree == trees[i]).GetSyntax());
                    // Primary constructors have no ConstructorDeclarationSyntax.
                    foreach (var ctor in type.Constructors.Where(c => !c.IsImplicitlyDeclared && c.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == trees[i] && r.GetSyntax() is TypeDeclarationSyntax))) Add(ctor, declaration);
                }
            }
        }
        return new(files.Select(f => new Source(f.Repo, f.File, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(f.Full).Replace("\r\n", "\n")))))).ToArray(),
            result.DistinctBy(s => (s.Repo, s.File, s.Identity)).OrderBy(s => s.Repo, StringComparer.Ordinal).ThenBy(s => s.File, StringComparer.Ordinal).ThenBy(s => s.Identity, StringComparer.Ordinal).ToArray());
    }
    internal static string[] Compare(Inventory expected, Inventory actual)
    {
        string Key(Entry s) => $"{s.Repo}/{s.File}: {s.Owner}: {s.Identity}: {s.Signature}";
        var actualByKey = actual.Symbols.ToDictionary(Key);
        var actualFiles = actual.Sources.ToDictionary(s => s.Repo + "/" + s.File);
        return expected.Symbols.Select(Key).Except(actual.Symbols.Select(Key)).Select(s => s + ": reference/owner/overload/signature absent")
            .Concat(actual.Symbols.Select(Key).Except(expected.Symbols.Select(Key)).Select(s => s + ": implementation missing from inventory"))
            .Concat(expected.Symbols.Where(s => actualByKey.TryGetValue(Key(s), out var current) && JsonSerializer.Serialize(s, Json) != JsonSerializer.Serialize(current, Json))
                .Select(s => Key(s) + ": properties, annotations, dependencies or documented metadata differ"))
            .Concat(expected.Sources.Where(s => !actualFiles.TryGetValue(s.Repo + "/" + s.File, out var current) || current.Sha256 != s.Sha256)
                .Select(s => s.Repo + "/" + s.File + ": normalized source changed; review documentation before accepting snapshot"))
            .ToArray();
    }
    [Fact]
    public async Task EmailSourceInventoryAndAllRequiredDiagramsMatchSemanticCode()
    {
        var actual = Current.Value;
        if (Environment.GetEnvironmentVariable("EMAIL_DOCS_EXPORT") == "1")
        { Directory.CreateDirectory(Path.Combine(Root, ".tmp")); File.WriteAllText(Path.Combine(Root, ".tmp/email-source-inventory.json"), JsonSerializer.Serialize(actual, Json)); return; }
        var expected = JsonSerializer.Deserialize<Inventory>(File.ReadAllText(Path.Combine(Docs, "email-source-inventory.json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        expected = new(
            EmailDocumentationComposition.Componer(expected.Sources, "architectureSources").OrderBy(s => s.Repo, StringComparer.Ordinal).ThenBy(s => s.File, StringComparer.Ordinal).ToArray(),
            EmailDocumentationComposition.Componer(expected.Symbols, "architectureSymbols").OrderBy(s => s.Repo, StringComparer.Ordinal).ThenBy(s => s.File, StringComparer.Ordinal).ThenBy(s => s.Identity, StringComparer.Ordinal).ToArray());
        var errors = Compare(expected, actual);
        Assert.True(errors.Length == 0, string.Join("\n", errors));
        // All attributes, nullability, files and positional properties are part of the reviewed snapshot.
        Assert.Equal(JsonSerializer.Serialize(actual, Json), JsonSerializer.Serialize(expected, Json));
        var inventory = EmailDocumentationComposition.AgregarInventario(File.ReadAllText(Path.Combine(Docs, "07-Inventario-Email-Completo.md")));
        foreach (var symbol in actual.Symbols)
        {
            string Escape(string value) => value.Replace("|", "&#124;");
            var row = inventory.Split('\n').FirstOrDefault(l => l.Contains("`" + Escape(symbol.Identity) + "`", StringComparison.Ordinal)
                && l.Contains("| " + symbol.Repo + ": " + symbol.File + " |", StringComparison.Ordinal));
            Assert.True(row is not null && new[] { symbol.Repo, symbol.File, symbol.Owner, symbol.Name, symbol.Parameters, symbol.Returns }.All(v => row.Contains(Escape(v), StringComparison.Ordinal)),
                $"07-Inventario-Email-Completo.md: {symbol.File}: {symbol.Identity}: row, owner, parameters or return missing/inconsistent");
            if (symbol.Kind == "property")
                Assert.True(inventory.Split('\n').Any(l => l.Contains(symbol.Owner) && l.Contains("| " + symbol.Name + " |") && l.Contains(symbol.Returns) && symbol.Attributes.All(a => l.Contains(Escape(a)))),
                    $"07-Inventario-Email-Completo.md: {symbol.File}: {symbol.Identity}: property validation/type row missing");
        }
        foreach (var method in actual.Symbols.Where(s => s.Kind == "method" && s.Attributes.Any(a => a.StartsWith("Microsoft.AspNetCore.Mvc.Http", StringComparison.Ordinal))))
        {
            // Attribute strings here come from Roslyn AttributeData, not source-text searches.
            string Argument(string attr) => System.Text.RegularExpressions.Regex.Match(attr, "\"([^\"]*)\"").Groups[1].Value;
            var owner = actual.Symbols.First(s => s.Owner == method.Owner && s.Kind == "class");
            var prefix = owner.Attributes.FirstOrDefault(a => a.StartsWith("Microsoft.AspNetCore.Mvc.RouteAttribute", StringComparison.Ordinal)) ?? "";
            foreach (var attr in method.Attributes.Where(a => a.StartsWith("Microsoft.AspNetCore.Mvc.Http", StringComparison.Ordinal)))
            {
                var verb = attr.Split("Http")[1].Split("Attribute")[0].ToUpperInvariant();
                var route = "/" + string.Join("/", new[] { Argument(prefix).Trim('/'), Argument(attr).Trim('/') }.Where(s => s.Length > 0));
                Assert.True(inventory.Split('\n').Any(l => l.Contains("| " + verb + " |") && l.Contains("`" + route + "`") && l.Contains(method.Name)),
                    $"07-Inventario-Email-Completo.md: {method.File}: {method.Identity}: endpoint verb/route missing: {verb} {route}");
                if (owner.Attributes.Any(a => a.StartsWith("Microsoft.AspNetCore.Authorization.AuthorizeAttribute", StringComparison.Ordinal)))
                    Assert.True(inventory.Split('\n').Any(l => l.Contains("`" + route + "`") && l.Contains("[Authorize]")), $"{method.File}: {route}: authorization missing");
            }
        }
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("Tools/documentation-tests/validate-email-architecture.mjs");
        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));
        try { await process.WaitForExitAsync(timeout.Token); } catch (OperationCanceledException) { process.Kill(true); throw; }
        Assert.True(process.ExitCode == 0, await stdout + await stderr);
    }
    [Theory]
    [InlineData("owner")][InlineData("parameter")][InlineData("return")][InlineData("overload")][InlineData("missing")]
    [InlineData("dto-required")][InlineData("dto-validation")]
    public void SemanticInventoryRejectsDrift(string defect)
    {
        var current = Current.Value; var rows = current.Symbols.ToArray();
        var i = Array.FindIndex(rows, s => defect.StartsWith("dto-", StringComparison.Ordinal) ? s.Kind == "property" && s.Repo == "MiApp.DTOs" : s.Kind == "method");
        rows[i] = defect switch {
            "owner" => rows[i] with { Owner = "Nonexistent.Owner" },
            "parameter" => rows[i] with { Signature = rows[i].Signature + " changedParameter: int" },
            "return" => rows[i] with { Signature = rows[i].Signature + " changedReturn: bool" },
            "overload" => rows[i] with { Identity = rows[i].Identity + "(System.Int32)" },
            "dto-required" => rows[i] with { Required = !rows[i].Required },
            "dto-validation" => rows[i] with { Attributes = ["NonexistentValidationAttribute"] },
            _ => rows[i] with { File = "missing.cs" }
        };
        Assert.NotEmpty(Compare(new(current.Sources, rows), current));
    }
    [Theory]
    [InlineData("signature")][InlineData("owner")][InlineData("missing")][InlineData("source")]
    public void CertifiedPreparationCompositionStillRejectsUndocumentedDrift(string defect)
    {
        var current = Current.Value;
        var rows = current.Symbols.ToArray();
        var sources = current.Sources.ToArray();
        var index = Array.FindIndex(rows, s => s.Kind == "method" && s.File.EndsWith("RepositorioCorreo.PreparacionCertificada.cs", StringComparison.Ordinal));
        Assert.True(index >= 0);
        if (defect == "signature") rows[index] = rows[index] with { Signature = rows[index].Signature + " unexpected: int" };
        if (defect == "owner") rows[index] = rows[index] with { Owner = "Nonexistent.CertifiedOwner" };
        if (defect == "missing") rows = rows.Where((_, i) => i != index).ToArray();
        if (defect == "source")
        {
            var source = Array.FindIndex(sources, s => s.File.EndsWith("RepositorioCorreo.PreparacionCertificada.cs", StringComparison.Ordinal));
            sources[source] = sources[source] with { Sha256 = new string('0', 64) };
        }
        Assert.NotEmpty(Compare(new(sources, rows), current));
    }
    [Fact]
    public void SemanticIdentitiesDistinguishNamespacesAndActualOverloads()
    {
        var symbols = Current.Value.Symbols;
        var evidence = symbols.Where(s => s.Kind == "class" && s.Name == "CertimailEvidenceDto").ToArray();
        Assert.Equal(2, evidence.Length);
        Assert.Equal(2, evidence.Select(s => s.Identity).Distinct().Count());
        var overloads = symbols.Where(s => s.Kind == "method" && s.Owner == "MiApp.Services.Service.Email.ServicioDespachoCorreo" && s.Name == "SolicitarEnvioAsync").ToArray();
        Assert.Equal(2, overloads.Length);
        Assert.Equal(2, overloads.Select(s => s.Identity).Distinct().Count());
    }
    [Fact]
    public void AdditionalTextSchemeHasCurrentSignaturesAndActualHttpMappings()
    {
        var folder = Path.Combine(Docs, "Esquemas-Texto");
        var file = Path.Combine(folder, "01-Flujo-Tecnico-Email-Completo.txt");
        Assert.True(File.Exists(file), "Esquemas-Texto/01-Flujo-Tecnico-Email-Completo.txt: required scheme missing");
        using var contract = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "contrato.json")));
        Assert.Equal(Path.GetFileName(file), contract.RootElement.GetProperty("requiredFile").GetString());
        var text = File.ReadAllText(file);
        foreach (var reference in contract.RootElement.GetProperty("references").EnumerateArray())
        {
            string Get(string key) => reference.GetProperty(key).GetString()!;
            Assert.True(Current.Value.Symbols.Any(s => s.Identity == Get("identity") && s.Owner == Get("owner") && s.Signature == Get("signature") && s.File == Get("file") && s.Repo == Get("repo")),
                $"{file}: {Get("owner")}: {Get("signature")}: source owner/signature/file mismatch");
            Assert.True(text.Contains(Get("signature")) && text.Contains(Get("owner")) && text.Contains(Get("file")), $"{file}: {Get("identity")}: traceability missing");
        }
        var map = typeof(DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo).GetMethod("MapStatus", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        foreach (var mapping in contract.RootElement.GetProperty("httpMappings").EnumerateArray())
        {
            var code = mapping.GetProperty("code").GetString()!;
            var expected = mapping.GetProperty("status").GetInt32();
            var response = new MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>
            { errors = [new MiApp.DTOs.DTOs.Errors.AppError { Code = code }] };
            Assert.True((int)map.Invoke(null, [response])! == expected, $"{file}: {code}: HTTP mapping differs from compiled MapStatus");
            Assert.Contains($"{code} → HTTP {expected}", text);
        }
        foreach (var source in contract.RootElement.GetProperty("additionalSourceFiles").EnumerateArray())
        {
            var path = Path.Combine(SatelliteRoot, source.GetProperty("repo").GetString()!, source.GetProperty("file").GetString()!);
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n"))));
            Assert.True(hash == source.GetProperty("sha256").GetString(), $"{file}: {path}: auxiliary source changed; review text scheme");
        }
        var claim = typeof(MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService).GetMethod("ValidateClaim")!;
        Assert.Equal("ValidateClaim<T>(claimName: string): ClaimValidationResult<T>", Scrum244DocumentationDiagramsContractTests.MethodSignature(claim));
        Assert.Contains("ValidateClaim<T>(claimName: string): ClaimValidationResult<T>", text);
        foreach (var marker in new[] { "┌", "┐", "│", "▼", "[DECISIÓN]", "H00", "H26", "P01", "A08", "R05", "HTTP 401", "HTTP 403", "HTTP 409", "HTTP 500", "HTTP 503" }) Assert.Contains(marker, text);
    }
}
