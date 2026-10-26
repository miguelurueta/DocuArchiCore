using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

/// <summary>Structural source contract; does not prove behavior or use-case completeness.</summary>
public sealed class Scrum472DocumentationContractTests
{
    internal static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true, WriteIndented = true };
    private static readonly string Root = FindRoot();
    private static readonly string Docs = Path.Combine(Root, "Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario");
    private static readonly string[] Required = ["01-Casos-De-Uso.md", "02-Secuencia.md", "03-Estados.md", "04-Clases.md", "05-Lecturas-Y-Diagnostico.md", "06-Composicion.md"];
    private static readonly Lazy<Symbol[]> Actual = new(() => Inspect(Load<Scope>("review-scope.json")));
    private static readonly SymbolDisplayFormat Types = SymbolDisplayFormat.MinimallyQualifiedFormat.WithMiscellaneousOptions(
        SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier | SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);
    private static string Full(ISymbol type) => type.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);
    private static string TypeName(ITypeSymbol type) => type.ToDisplayString(Types);

    public sealed record Source(string Repo, string File, string Review, string[]? Types = null, string[]? Members = null);
    public sealed record Scope(Source[] Sources);
    public sealed record Symbol(string Id, string Repo, string File, string Type, string Kind, string Name,
        string Signature, string Parameters, string Return, string Access, bool Required, string JsonName, string Attributes,
        string[] Interfaces, string[] Dependencies);
    public sealed record Diagram(string File, string Kind, Node[] Nodes);
    public sealed record Node(string Id, string Category, string Label, string? Symbol);
    public sealed record Relation(string From, string To, string Kind);
    public sealed record Contract(Source[] Sources, Symbol[] Symbols, Diagram[] Diagrams, Relation[] Relations);

    [Fact]
    public void Inventory_is_complete_for_explicit_source_scope_and_matches_semantic_symbols()
    {
        // Explicit bootstrap exports a review candidate and fails deliberately: generation is never PASS.
        if (Environment.GetEnvironmentVariable("SCRUM472_DOC_EXPORT") == "1")
        {
            Directory.CreateDirectory(Path.Combine(Root, ".tmp/s472-docs"));
            File.WriteAllText(Path.Combine(Root, ".tmp/s472-docs/symbols.json"), JsonSerializer.Serialize(Actual.Value, Json));
            throw new InvalidOperationException("INVENTORY_EXPORTED_FOR_REVIEW: generación solamente; ejecutar sin SCRUM472_DOC_EXPORT para validar.");
        }
        var contract = Load<Contract>("diagram-contract.json");
        Assert.Equal(JsonSerializer.Serialize(Load<Scope>("review-scope.json").Sources, Json), JsonSerializer.Serialize(contract.Sources, Json));
        ValidateSymbols(contract.Symbols, Actual.Value);
        var inventory = File.ReadAllText(Path.Combine(Docs, "07-Inventario-Tecnico.md")).ReplaceLineEndings("\n");
        foreach (var symbol in contract.Symbols)
        {
            var section = inventory.Split("## " + symbol.Repo + "\n", StringSplitOptions.None);
            var row = "| " + string.Join(" | ", new[] { symbol.Kind, symbol.File, symbol.Type, symbol.Signature, symbol.Parameters, symbol.Return }
                .Select(x => x.Replace("|", "&#124;"))
                .Select(x => x.Contains('<') || x.Contains('>') ? "`" + x + "`" : x)) + " |";
            Assert.True(section.Length == 2 && section[1].Split("\n## ", StringSplitOptions.None)[0].Contains(row, StringComparison.Ordinal),
                $"07-Inventario-Tecnico.md: {symbol.Repo}/{symbol.File}: {symbol.Type}.{symbol.Name}: fila con propietario, firma, parámetros o retorno omitida: {symbol.Signature}");
        }
    }

    [Fact]
    public async Task Required_diagrams_have_real_mermaid_syntax_and_only_classified_structural_symbols()
    {
        var contract = Load<Contract>("diagram-contract.json");
        var expected = Required.Select(x => "Diagramas/" + x).Order().ToArray();
        Assert.Equal(expected, contract.Diagrams.Select(x => x.File).Order().ToArray());
        foreach (var file in expected)
            Assert.True(File.Exists(Path.Combine(Docs, file)), $"{file}: diagrama requerido ausente");
        var actualTypes = Actual.Value.Where(x => x.Kind == "type").ToDictionary(x => x.Id);
        foreach (var diagram in contract.Diagrams)
        foreach (var node in diagram.Nodes)
        {
            if (node.Category == "code")
                Assert.True(node.Symbol is not null && actualTypes.ContainsKey(node.Symbol), $"{diagram.File}: {node.Id}: tipo de código inexistente {node.Symbol}");
            else
                Assert.True(node.Category is "concept" or "external" && node.Label.EndsWith("[" + node.Category + "]", StringComparison.Ordinal),
                    $"{diagram.File}: {node.Id}: solo actores externos/conceptos explícitos quedan fuera de resolución");
        }
        foreach (var relation in contract.Relations)
        {
            var from = actualTypes[relation.From];
            var valid = relation.Kind == "implements" ? from.Interfaces.Contains(relation.To)
                : relation.Kind == "constructor" && from.Dependencies.Contains(relation.To);
            Assert.True(valid, $"Diagramas/04-Clases.md: {relation.From} -> {relation.To}: relación {relation.Kind} inexistente");
            var classDiagram = contract.Diagrams.Single(x => x.File == "Diagramas/04-Clases.md");
            var fromNode = classDiagram.Nodes.Single(x => x.Symbol == relation.From);
            var toNode = classDiagram.Nodes.Single(x => x.Symbol == relation.To);
            var arrow = relation.Kind == "implements" ? "..|>" : "-->";
            Assert.Contains($"{fromNode.Id} {arrow} {toNode.Id} : {relation.Kind}", File.ReadAllText(Path.Combine(Docs, classDiagram.File)));
        }
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("Tools/documentation-tests/validate-diagrams.mjs");
        start.ArgumentList.Add(Docs);
        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(true); throw new TimeoutException("Diagramas SCRUM-472: parser Mermaid excedió 60 s"); }
        Assert.True(process.ExitCode == 0, await stdout + await stderr);
    }

    [Fact]
    public void Endpoint_attributes_match_public_documented_boundary()
    {
        var controller = typeof(DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.PreparacionRespuestaController);
        Assert.NotNull(controller.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
        Assert.Equal("api/gestion-correspondencia/respuestas", controller.GetCustomAttribute<Microsoft.AspNetCore.Mvc.RouteAttribute>()?.Template);
        var method = controller.GetMethod("Get")!;
        Assert.Equal("{idRespuestaRadicado:long}/preparacion", method.GetCustomAttribute<Microsoft.AspNetCore.Mvc.HttpGetAttribute>()?.Template);
        Assert.NotNull(method.GetParameters().Single(x => x.Name == "idTareaWf").GetCustomAttribute<Microsoft.AspNetCore.Mvc.FromQueryAttribute>());
        var text = File.ReadAllText(Path.Combine(Docs, "05-Contratos-Api.md"));
        Assert.Contains("GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion", text);
        Assert.Contains("ra.gestion.respuesta", text);
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("parameters")]
    [InlineData("return")]
    [InlineData("missing-type")]
    [InlineData("source-file")]
    public void Structural_validator_rejects_inconsistent_contracts(string mutation)
    {
        var value = Actual.Value.First(x => x.Name == "Preparar" && x.Kind == "method");
        var broken = mutation switch
        {
            "owner" => value with { Type = "ClaseEquivocada", Id = "ClaseEquivocada|" + value.Signature },
            "parameters" => value with { Signature = value.Signature.Replace("respuestaId: long", "respuestaId: string") },
            "return" => value with { Return = "int" },
            "missing-type" => value with { Type = "TipoInventado" },
            _ => value with { File = "OtroArchivo.cs" }
        };
        var error = Record.Exception(() => ValidateSymbols([broken], Actual.Value));
        Assert.NotNull(error);
        Assert.Contains(broken.File, error.Message);
        Assert.Contains(broken.Name, error.Message);
    }

    [Fact]
    public void Semantic_model_distinguishes_same_arity_overloads_and_local_function_ownership()
    {
        var tree = CSharpSyntaxTree.ParseText("class A { int F(int x) => x; string F(string x) => x; int Outer() { int Local(int y) => y; return Local(1); } }");
        var compilation = Compilation([tree]);
        var model = compilation.GetSemanticModel(tree);
        var methods = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Select(x => (IMethodSymbol)model.GetDeclaredSymbol(x)!).ToArray();
        Assert.Contains(methods, x => Signature(x) == "F(x: int): int");
        Assert.Contains(methods, x => Signature(x) == "F(x: string): string");
        Assert.DoesNotContain(methods, x => Signature(x) == "F(x: int): string");
        var local = (IMethodSymbol)model.GetDeclaredSymbol(tree.GetRoot().DescendantNodes().OfType<LocalFunctionStatementSyntax>().Single())!;
        Assert.Equal("A", Full(local.ContainingType));
        Assert.Equal("Outer", local.ContainingSymbol.Name);
    }

    private static void ValidateSymbols(Symbol[] expected, Symbol[] actual)
    {
        var implemented = actual.ToDictionary(x => x.Id);
        var errors = new List<string>();
        foreach (var value in expected)
            if (!implemented.TryGetValue(value.Id, out var source) || JsonSerializer.Serialize(value, Json) != JsonSerializer.Serialize(source, Json))
                errors.Add($"{value.File}: {value.Type}.{value.Name}: propietario, sobrecarga, parámetros, retorno, anotaciones o fuente no coincide: {value.Signature}");
        foreach (var value in actual)
            if (!expected.Any(x => x.Id == value.Id)) errors.Add($"{value.File}: {value.Type}.{value.Name}: símbolo implementado sin inventariar: {value.Signature}");
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    private static Symbol[] Inspect(Scope scope)
    {
        var result = new List<Symbol>();
        var parent = Environment.GetEnvironmentVariable("SCRUM472_DOC_SATELLITE_ROOT") ?? Directory.GetParent(Root)!.FullName;
        foreach (var group in scope.Sources.GroupBy(x => x.Repo))
        {
            var repoRoot = group.Key == "DocuArchiCore" ? Root : Path.Combine(parent, group.Key);
            var trees = group.Select(x =>
            {
                var path = Path.GetFullPath(Path.Combine(repoRoot, x.File));
                Assert.True(File.Exists(path), $"{x.Repo}/{x.File}: fuente requerida ausente");
                var parsed = CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path);
                Assert.True(!parsed.GetDiagnostics().Any(x => x.Severity == DiagnosticSeverity.Error),
                    $"{x.Repo}/{x.File}: fuente C# inválida: {string.Join("; ", parsed.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error))}");
                return parsed;
            }).ToArray();
            var compilation = Compilation(trees);
            foreach (var entry in group)
            {
                var tree = trees.Single(x => Path.GetRelativePath(repoRoot, x.FilePath).Replace('\\', '/') == entry.File);
                var model = compilation.GetSemanticModel(tree);
                var declarations = tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>();
                var found = new HashSet<string>();
                var foundMembers = new HashSet<string>();
                foreach (var declaration in declarations)
                {
                    var type = (INamedTypeSymbol)model.GetDeclaredSymbol(declaration)!;
                    var owner = Full(type);
                    if (entry.Types is not null && !entry.Types.Contains(owner)) continue;
                    found.Add(owner);
                    var interfaces = type.Interfaces.Select(Full).Order().ToArray();
                    foreach (var implemented in type.Interfaces) CheckType(implemented, entry.File, owner);
                    foreach (var dependency in type.InstanceConstructors.SelectMany(x => x.Parameters)) CheckType(dependency.Type, entry.File, owner);
                    var dependencies = type.InstanceConstructors.SelectMany(x => x.Parameters).Select(x => Full(x.Type)).Distinct().Order().ToArray();
                    Add(type, "type", owner, "No aplica", "No aplica", interfaces, dependencies);
                    foreach (var member in type.GetMembers().Where(x => x.Locations.Any(l => l.IsInSource && l.SourceTree == tree)))
                    {
                        if (entry.Members is not null && !entry.Members.Contains(member.Name)) continue;
                        foundMembers.Add(member.Name);
                        if (member is IMethodSymbol method && !method.IsImplicitlyDeclared && method.MethodKind is MethodKind.Ordinary or MethodKind.Constructor)
                        {
                            CheckType(method.ReturnType, entry.File, owner + "." + method.Name);
                            foreach (var parameter in method.Parameters) CheckType(parameter.Type, entry.File, owner + "." + method.Name);
                            Add(method, method.MethodKind == MethodKind.Constructor ? "constructor" : "method", Signature(method), Parameters(method), method.MethodKind == MethodKind.Constructor ? "No aplica" : TypeName(method.ReturnType));
                        }
                        else if (member is IPropertySymbol property && !property.IsImplicitlyDeclared)
                        {
                            CheckType(property.Type, entry.File, owner + "." + property.Name);
                            Add(property, "property", property.Name + ": " + TypeName(property.Type), "No aplica", TypeName(property.Type));
                        }
                        else if (member is IFieldSymbol field && !field.IsImplicitlyDeclared)
                        {
                            CheckType(field.Type, entry.File, owner + "." + field.Name);
                            Add(field, "field", field.Name + ": " + TypeName(field.Type), "No aplica", TypeName(field.Type));
                        }
                    }
                    foreach (var localSyntax in declaration.DescendantNodes().OfType<LocalFunctionStatementSyntax>())
                    {
                        var local = (IMethodSymbol)model.GetDeclaredSymbol(localSyntax)!;
                        if (entry.Members is not null && !entry.Members.Contains(local.ContainingSymbol.Name)) continue;
                        if (SymbolEqualityComparer.Default.Equals(local.ContainingType, type)) Add(local, "function", local.ContainingSymbol.Name + "." + Signature(local), Parameters(local), TypeName(local.ReturnType));
                    }
                    void Add(ISymbol symbol, string kind, string signature, string parameters, string returns, string[]? implemented = null, string[]? depends = null)
                    {
                        var attributes = symbol.GetAttributes();
                        var jsonName = attributes.FirstOrDefault(x => x.AttributeClass?.Name == "JsonPropertyNameAttribute")?.ConstructorArguments.FirstOrDefault().Value as string ?? "No aplica";
                        result.Add(new(kind == "type" ? owner : owner + "|" + signature, entry.Repo, entry.File, owner, kind, symbol.Name, signature, parameters, returns,
                            symbol.DeclaredAccessibility.ToString(), symbol is IPropertySymbol { IsRequired: true }, jsonName,
                            string.Join("; ", attributes.Select(x => x.ToString()).Order()), implemented ?? [], depends ?? []));
                    }
                }
                foreach (var expected in entry.Types ?? []) Assert.True(found.Contains(expected), $"{entry.File}: {expected}: tipo no declarado en el archivo");
                foreach (var expected in entry.Members ?? []) Assert.True(foundMembers.Contains(expected), $"{entry.File}: {expected}: método seleccionado ausente en los tipos revisados");
            }
        }
        return result.OrderBy(x => x.Repo).ThenBy(x => x.File).ThenBy(x => x.Id).ToArray();
    }

    private static void CheckType(ITypeSymbol type, string file, string owner)
    {
        Assert.True(type.TypeKind != TypeKind.Error, $"{file}: {owner}: tipo sin resolución semántica {type}");
        if (type is INamedTypeSymbol named) foreach (var argument in named.TypeArguments) CheckType(argument, file, owner);
        if (type is IArrayTypeSymbol array) CheckType(array.ElementType, file, owner);
    }

    private static CSharpCompilation Compilation(IEnumerable<SyntaxTree> trees)
    {
        var paths = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Concat(Directory.GetFiles(AppContext.BaseDirectory, "*.dll")).Distinct(StringComparer.OrdinalIgnoreCase);
        var references = new List<MetadataReference>();
        foreach (var path in paths)
        {
            try { _ = AssemblyName.GetAssemblyName(path); references.Add(MetadataReference.CreateFromFile(path)); }
            catch (BadImageFormatException) { /* Native runtime DLL, not a C# reference. */ }
        }
        var usings = CSharpSyntaxTree.ParseText("global using System; global using System.Collections.Generic; global using System.Linq; global using System.Threading; global using System.Threading.Tasks; global using Microsoft.Extensions.Logging; global using Microsoft.Extensions.DependencyInjection; global using Microsoft.Extensions.Configuration; global using Microsoft.AspNetCore.Http;");
        return CSharpCompilation.Create("DocumentationSourceInspection", trees.Append(usings), references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
    }

    private static string Parameters(IMethodSymbol method) => string.Join(", ", method.Parameters.Select(p =>
        (p.IsThis ? "this " : "") + (p.IsParams ? "params " : "") + (p.RefKind == RefKind.None ? "" : p.RefKind.ToString().ToLowerInvariant() + " ") +
        p.Name + ": " + TypeName(p.Type) + (p.IsOptional ? " = " + (p.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is ParameterSyntax syntax ? syntax.Default?.Value.NormalizeWhitespace().ToFullString() : "default") : "")));
    private static string Signature(IMethodSymbol method) => (method.MethodKind == MethodKind.Constructor ? ".ctor" : method.Name) +
        (method.TypeParameters.Length > 0 ? "<" + string.Join(", ", method.TypeParameters.Select(x => x.Name)) + ">" : "") +
        "(" + Parameters(method) + "): " + (method.MethodKind == MethodKind.Constructor ? "No aplica" : TypeName(method.ReturnType));
    private static T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(Docs, file)), Json) ?? throw new InvalidOperationException(file + ": contrato vacío");
    private static string FindRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null && !File.Exists(Path.Combine(current.FullName, "DocuArchiCore.csproj"))) current = current.Parent;
        return current?.FullName ?? throw new DirectoryNotFoundException("DocuArchiCore.csproj");
    }
}
