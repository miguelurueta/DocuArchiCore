using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using DocuArchi.Api.Controllers.Email.Despacho;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using Xunit;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace EmailRepository.Tests;

public sealed class Scrum244DocumentationDiagramsContractTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true, WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private static readonly NullabilityInfoContext Nullable = new();
    private static string Root
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "DocuArchiCore.csproj"))) dir = dir.Parent;
            return dir?.FullName ?? throw new DirectoryNotFoundException("DocuArchiCore.csproj");
        }
    }
    private static string SatelliteRoot => Environment.GetEnvironmentVariable("SCRUM244_SATELLITE_ROOT") ?? Path.GetFullPath(Path.Combine(Root, ".."));
    private static Type Resolve(string name) => new[] { typeof(ControladorCorreo).Assembly, typeof(IServiceDespachoCorreo).Assembly, typeof(IRepositorioCorreo).Assembly, typeof(SolicitudEnvioCorreoDto).Assembly, typeof(MiApp.Models.Models.Email.RaEmailOutbox).Assembly }
        .Select(a => a.GetType(name)).FirstOrDefault(t => t is not null) ?? throw new InvalidOperationException($"Tipo inexistente: {name}");

    internal static string TypeName(Type type, NullabilityInfo? info = null)
    {
        if (type.IsByRef) return TypeName(type.GetElementType()!, info?.ElementType);
        if (type.IsArray) return TypeName(type.GetElementType()!, info?.ElementType) + "[]";
        var name = type == typeof(string) ? "string" : type == typeof(int) ? "int" : type == typeof(long) ? "long" : type == typeof(bool) ? "bool" : type == typeof(void) ? "void" : type.Name.Split('`')[0];
        if (type.IsGenericType) name += "<" + string.Join(", ", type.GetGenericArguments().Select((t, i) => TypeName(t, info?.GenericTypeArguments.ElementAtOrDefault(i)))) + ">";
        if (info?.ReadState == NullabilityState.Nullable && !type.IsValueType && !type.IsGenericParameter) name += "?";
        return name;
    }
    internal static string MethodSignature(MethodBase method)
    {
        var name = method is ConstructorInfo ? ".ctor" : method.Name;
        if (method.IsGenericMethod) name += "<" + string.Join(", ", method.GetGenericArguments().Select(t => t.Name)) + ">";
        var parameters = method.GetParameters().Select(p => (p.IsOut ? "out " : p.ParameterType.IsByRef ? "ref " : "") + p.Name + ": " + TypeName(p.ParameterType, Nullable.Create(p)) + (p.IsOptional ? " = default" : ""));
        var result = method is MethodInfo m ? TypeName(m.ReturnType, Nullable.Create(m.ReturnParameter)) : "No aplica";
        return name + "(" + string.Join(", ", parameters) + "): " + result;
    }
    internal static string PropertySignature(PropertyInfo p) => p.Name + ": " + TypeName(p.PropertyType, Nullable.Create(p)) +
        "; " + (p.IsDefined(typeof(RequiredMemberAttribute)) ? "required; " : "") +
        string.Join(", ", p.GetCustomAttributesData().Where(a => a.AttributeType.Namespace == "System.ComponentModel.DataAnnotations").Select(a => a.AttributeType.Name.Replace("Attribute", "") + "(" + string.Join(",", a.ConstructorArguments.Select(x => x.Value)) + ")"));

    public sealed record Source(string Repo, string File, string Type, string Review);
    public sealed record Symbol(string Id, string Repo, string File, string Type, string Kind, string Name, string Signature, string? StructuralIdentity = null);
    public sealed record Diagram(string File);
    public sealed record Relation(string From, string To, string Kind);
    public sealed record Contract(Source[] Sources, Symbol[] Symbols, Diagram[] Diagrams, Relation[] Relations);

    private static bool HasMethod(Type owner, string name, string signature) => owner.GetMethods(Declared)
        .Any(m => m.Name == name && MethodSignature(m) == signature);

    private static string ClrType(Type type)
    {
        if (type.IsByRef) return ClrType(type.GetElementType()!) + "&";
        if (type.IsArray) return ClrType(type.GetElementType()!) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        if (type.IsGenericParameter) return (type.DeclaringMethod is null ? "!" : "!!") + type.GenericParameterPosition;
        return type.IsGenericType
            ? type.GetGenericTypeDefinition().FullName + "<" + string.Join(",", type.GetGenericArguments().Select(ClrType)) + ">"
            : type.FullName ?? type.Name;
    }

    private static string ClrIdentity(MethodBase method) => method.DeclaringType!.FullName + "::" + method.Name
        + "`" + (method.IsGenericMethod ? method.GetGenericArguments().Length : 0)
        + "(" + string.Join(",", method.GetParameters().Select(p => ClrType(p.ParameterType))) + "):"
        + (method is MethodInfo m ? ClrType(m.ReturnType) : "constructor");

    private static bool Declares(TypeDeclarationSyntax declaration, Type type) =>
        declaration.Identifier.ValueText == type.Name.Split('`')[0]
        && string.Join(".", declaration.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(n => n.Name.ToString())) == type.Namespace;

    private sealed class DomainA { public sealed class Address { } }
    private sealed class DomainB { public sealed class Address { } }
    private sealed class NamespaceOverloads
    {
        public int Find(DomainA.Address value) => 1;
        public int Find(DomainB.Address value) => 2;
    }

    [Fact]
    public void Structural_identity_distinguishes_parameter_types_with_same_short_name()
    {
        var methods = typeof(NamespaceOverloads).GetMethods(Declared).Where(m => m.Name == "Find").ToArray();
        Assert.Equal(2, methods.Length);
        Assert.Equal(MethodSignature(methods[0]), MethodSignature(methods[1]));
        Assert.NotEqual(ClrIdentity(methods[0]), ClrIdentity(methods[1]));
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("parameter")]
    [InlineData("return")]
    [InlineData("missing")]
    public void Compiler_metadata_rejects_inconsistent_references(string mutation)
    {
        var owner = typeof(ControladorCorreo);
        var method = owner.GetMethod("EnviarAsync")!;
        var name = method.Name;
        var signature = MethodSignature(method);
        if (mutation == "owner") owner = typeof(ServicioDespachoCorreo);
        if (mutation == "parameter") signature = signature.Replace("SolicitudEnvioCorreoDto?", "string");
        if (mutation == "return") signature = signature.Replace("Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>", "Task<int>");
        if (mutation == "missing") name = "MetodoInventado";
        Assert.False(HasMethod(owner, name, signature), $"{owner.FullName}.{name}: la mutación {mutation} debía fallar");
    }

    private sealed class OverloadFixture
    {
        public int Send(int value) => value;
        public string Send(string value) => value;
    }

    [Fact]
    public void Compiler_metadata_distinguishes_overloads()
    {
        Assert.True(HasMethod(typeof(OverloadFixture), "Send", "Send(value: int): int"));
        Assert.True(HasMethod(typeof(OverloadFixture), "Send", "Send(value: string): string"));
        Assert.False(HasMethod(typeof(OverloadFixture), "Send", "Send(value: int): string"));
    }

    [Theory]
    [InlineData("SCRUM-244-controlador-correo")]
    [InlineData("SCRUM-245-mensaje-cola")]
    public async Task Required_diagrams_match_compiled_symbols_and_mermaid_grammar(string scope)
    {
        var Docs = Path.Combine(Root, "Docs/Email/Despacho/Core", scope);
        var path = Path.Combine(Docs, "diagram-contract.json");
        var sources = JsonSerializer.Deserialize<Source[]>(File.ReadAllText(Path.Combine(Docs, "review-scope.json")), Json)!;
        var actual = new List<Symbol>();
        foreach (var source in sources)
        {
            var type = Resolve(source.Type);
            var sourcePath = Path.GetFullPath(Path.Combine(SatelliteRoot, source.Repo, source.File));
            var trees = Directory.GetFiles(Path.GetDirectoryName(sourcePath)!, "*.cs").Select(f => (File: f, Root: CSharpSyntaxTree.ParseText(File.ReadAllText(f)).GetRoot())).ToArray();
            Assert.True(trees.Where(t => t.File == sourcePath).Any(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Any(d => Declares(d, type))), $"{source.File}: {source.Type}: tipo/namespace ausente del archivo declarado");
            string SourceOf(MethodBase method)
            {
                var declaration = trees.SelectMany(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Where(d => Declares(d, type))
                    .SelectMany(d => d.Members.OfType<BaseMethodDeclarationSyntax>()).Where(d => d.ParameterList.Parameters.Select(p => p.Identifier.ValueText).SequenceEqual(method.GetParameters().Select(p => p.Name)))
                    .Where(d => method is ConstructorInfo ? d is ConstructorDeclarationSyntax : d is MethodDeclarationSyntax m && m.Identifier.ValueText == method.Name && (m.TypeParameterList?.Parameters.Count ?? 0) == method.GetGenericArguments().Length)
                    .Select(d => t.File)).Distinct().ToArray();
                if (declaration.Length == 0 && method is ConstructorInfo && method.GetParameters().Length == 0) return source.File; // implicit default constructor
                if (declaration.Length == 0 && method is ConstructorInfo && trees.Any(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Any(d => Declares(d, type) && d.ParameterList?.Parameters.Select(p => p.Identifier.ValueText).SequenceEqual(method.GetParameters().Select(p => p.Name)) == true))) return source.File;
                Assert.True(declaration.Length == 1, $"{source.File}: {type.FullName}.{method.Name}: declaración fuente ambigua/ausente");
                return Path.GetRelativePath(Path.Combine(SatelliteRoot, source.Repo), declaration.Single()).Replace('\\', '/');
            }
            // Linked API sources compile into this test assembly; other types come from their real project references.
            Assert.True(File.Exists(Path.GetFullPath(Path.Combine(SatelliteRoot, source.Repo, source.File))), $"{source.Repo}/{source.File}: {source.Type}: archivo fuente ausente");
            actual.Add(new(source.Type, source.Repo, source.File, source.Type, "type", type.Name, source.Type));
            foreach (var method in type.GetMethods(Declared).Where(m => !m.IsSpecialName && !m.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + MethodSignature(method), source.Repo, SourceOf(method), source.Type, "method", method.Name, MethodSignature(method), scope.StartsWith("SCRUM-245") ? ClrIdentity(method) : null));
            foreach (var ctor in type.GetConstructors(Declared).Where(c => !c.IsStatic && !c.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + MethodSignature(ctor), source.Repo, SourceOf(ctor), source.Type, "constructor", ".ctor", MethodSignature(ctor), scope.StartsWith("SCRUM-245") ? ClrIdentity(ctor) : null));
            foreach (var property in type.GetProperties(Declared).Where(p => !p.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + property.Name, source.Repo, source.File, source.Type, "property", property.Name, PropertySignature(property), scope.StartsWith("SCRUM-245") ? source.Type + "::" + property.Name + ":" + ClrType(property.PropertyType) : null));
            foreach (var tree in trees)
                foreach (var local in tree.Root.DescendantNodes().OfType<LocalFunctionStatementSyntax>().Where(l => l.Ancestors().OfType<TypeDeclarationSyntax>().First().Identifier.ValueText == type.Name.Split('`')[0]))
                {
                    var owner = local.Ancestors().OfType<MethodDeclarationSyntax>().First().Identifier.ValueText;
                    var signature = owner + "." + local.Identifier.ValueText + "(" + string.Join(", ", local.ParameterList.Parameters.Select(p => p.Identifier.ValueText + ": " + p.Type)) + "): " + local.ReturnType;
                    actual.Add(new(source.Type + "|" + signature, source.Repo, Path.GetRelativePath(Path.Combine(SatelliteRoot, source.Repo), tree.File).Replace('\\', '/'), source.Type, "function", local.Identifier.ValueText, signature));
                }
        }
        if (Environment.GetEnvironmentVariable("SCRUM244_EXPORT_SYMBOLS") == "1" && scope.StartsWith("SCRUM-244"))
        {
            File.WriteAllText(Path.Combine(Root, ".tmp/scrum244-compiled-symbols.json"), JsonSerializer.Serialize(actual, Json));
            return; // Explicit inventory generation only; this is not a validation pass. See 05-Pruebas.md.
        }
        if (Environment.GetEnvironmentVariable("SCRUM245_EXPORT_SYMBOLS") == "1" && scope.StartsWith("SCRUM-245"))
        {
            File.WriteAllText(Path.Combine(Root, ".tmp/scrum245-compiled-symbols.json"), JsonSerializer.Serialize(actual, Json));
            return; // Generation only; subsequently run without this environment variable to validate.
        }
        var contract = JsonSerializer.Deserialize<Contract>(File.ReadAllText(path), Json)!;
        contract = contract with { Symbols = EmailDocumentationComposition.Componer(contract.Symbols, scope.StartsWith("SCRUM-245") ? "compiled245" : "compiled244") };
        var errors = new List<string>();
        foreach (var relation in contract.Relations)
        {
            var from = Resolve(relation.From);
            var to = Resolve(relation.To);
            var valid = relation.Kind == "implements" ? to.IsInterface && to.IsAssignableFrom(from)
                : relation.Kind == "base" ? from.BaseType == to
                : relation.Kind == "constructor" && from.GetConstructors(Declared).Any(c => c.GetParameters().Any(p => p.ParameterType == to));
            if (!valid) errors.Add($"diagram-contract.json: {relation.From} -> {relation.To}: relación {relation.Kind} inexistente");
        }
        var endpoint = typeof(ControladorCorreo).GetMethod("EnviarAsync")!;
        Assert.Equal("api/correo", typeof(ControladorCorreo).GetCustomAttribute<Microsoft.AspNetCore.Mvc.RouteAttribute>()?.Template);
        Assert.Equal("enviar", endpoint.GetCustomAttribute<Microsoft.AspNetCore.Mvc.HttpPostAttribute>()?.Template);
        Assert.NotNull(typeof(ControladorCorreo).GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
        Assert.NotNull(typeof(ControladorCorreo).GetCustomAttribute<Microsoft.AspNetCore.Mvc.ApiControllerAttribute>());
        Assert.Equal(512_000L, endpoint.GetCustomAttributesData().Single(a => a.AttributeType == typeof(Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute)).ConstructorArguments[0].Value);
        foreach (var source in sources)
            if (!contract.Sources.Contains(source)) errors.Add($"{source.File}: {source.Type}: alcance no incluido en contrato");
        foreach (var source in contract.Sources)
            if (!sources.Contains(source)) errors.Add($"{source.File}: {source.Type}: fuente del contrato fuera del alcance explícito");
        foreach (var expected in contract.Symbols)
        {
            if (!actual.Contains(expected))
            {
                errors.Add($"{expected.File}: {expected.Type}.{expected.Name}: referencia/firma inconsistente: {expected.Signature}");
                continue;
            }
            if (expected.Kind == "method" && !HasMethod(Resolve(expected.Type), expected.Name, expected.Signature)) errors.Add($"{expected.File}: {expected.Type}.{expected.Name}: sobrecarga/propietario no coincide con metadatos compilados");
        }
        foreach (var symbol in actual)
            if (!contract.Symbols.Contains(symbol)) errors.Add($"{symbol.File}: {symbol.Type}.{symbol.Name}: miembro implementado sin inventariar: {symbol.Signature}");
        var required = scope.StartsWith("SCRUM-245")
            ? new[] { "01-Casos-De-Uso.md", "02-Secuencia.md", "03-Estados.md", "04-Clases.md", "05-Flujo-Tecnico-Completo.md", "06-Recuperacion.md", "07-Proveedores.md", "08-Configuracion.md", "05-Flujo-Tecnico-Completo.txt" }
            : new[] { "01-Casos-De-Uso.md", "02-Secuencia.md", "03-Estados.md", "04-Clases.md", "05-Flujo-Tecnico-Completo.md", "06-Flujo-Series-Instrumento.md", "07-Flujo-Tecnico-ASCII.txt" };
        foreach (var file in required)
            if (!contract.Diagrams.Any(d => d.File == "Diagramas/" + file) || !File.Exists(Path.Combine(Docs, "Diagramas", file))) errors.Add($"Diagramas/{file}: diagrama requerido ausente del disco o inventario");
        // Check the actual owner/overload, not a textual method-name match. Signature includes parameter names,
        // order, nullable annotations, generic arguments, ref/out, optionality and return type.
        var inventory = EmailDocumentationComposition.AgregarInventario(File.ReadAllText(Path.Combine(Docs, "07-Inventario-Tecnico.md")));
        foreach (var symbol in contract.Symbols)
            if (!inventory.Contains(symbol.Signature.Replace("|", "&#124;"), StringComparison.Ordinal)) errors.Add($"07-Inventario-Tecnico.md: {symbol.Id}: firma omitida del inventario");
        if (scope.StartsWith("SCRUM-245"))
            foreach (var symbol in contract.Symbols)
                if (!inventory.Split('\n').Any(line => line.StartsWith('|') && line.Contains(symbol.Repo, StringComparison.Ordinal)
                    && line.Contains(symbol.File, StringComparison.Ordinal) && line.Contains(symbol.Type, StringComparison.Ordinal)
                    && line.Contains(symbol.Signature.Replace("|", "&#124;"), StringComparison.Ordinal)))
                    errors.Add($"07-Inventario-Tecnico.md: {symbol.Id}: fila de inventario sin repositorio/archivo/propietario/firma correspondientes");
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("Tools/documentation-tests/validate-diagrams.mjs");
        start.ArgumentList.Add(Docs);
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(entireProcessTree: true); throw new TimeoutException("Mermaid: tiempo de espera agotado"); }
        Assert.True(process.ExitCode == 0, await output + await error);
    }
}
