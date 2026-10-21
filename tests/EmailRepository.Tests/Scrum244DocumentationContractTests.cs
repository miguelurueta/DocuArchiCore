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
    private static string Docs => Path.Combine(Root, "Docs/Email/Despacho/Core/SCRUM-244-controlador-correo");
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
    private static string MethodSignature(MethodBase method)
    {
        var name = method is ConstructorInfo ? ".ctor" : method.Name;
        if (method.IsGenericMethod) name += "<" + string.Join(", ", method.GetGenericArguments().Select(t => t.Name)) + ">";
        var parameters = method.GetParameters().Select(p => (p.IsOut ? "out " : p.ParameterType.IsByRef ? "ref " : "") + p.Name + ": " + TypeName(p.ParameterType, Nullable.Create(p)) + (p.IsOptional ? " = default" : ""));
        var result = method is MethodInfo m ? TypeName(m.ReturnType, Nullable.Create(m.ReturnParameter)) : "No aplica";
        return name + "(" + string.Join(", ", parameters) + "): " + result;
    }
    private static string PropertySignature(PropertyInfo p) => p.Name + ": " + TypeName(p.PropertyType, Nullable.Create(p)) +
        "; " + (p.IsDefined(typeof(RequiredMemberAttribute)) ? "required; " : "") +
        string.Join(", ", p.GetCustomAttributesData().Where(a => a.AttributeType.Namespace == "System.ComponentModel.DataAnnotations").Select(a => a.AttributeType.Name.Replace("Attribute", "") + "(" + string.Join(",", a.ConstructorArguments.Select(x => x.Value)) + ")"));

    public sealed record Source(string Repo, string File, string Type, string Review);
    public sealed record Symbol(string Id, string Repo, string File, string Type, string Kind, string Name, string Signature);
    public sealed record Diagram(string File);
    public sealed record Relation(string From, string To, string Kind);
    public sealed record Contract(Source[] Sources, Symbol[] Symbols, Diagram[] Diagrams, Relation[] Relations);

    private static bool HasMethod(Type owner, string name, string signature) => owner.GetMethods(Declared)
        .Any(m => m.Name == name && MethodSignature(m) == signature);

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

    [Fact]
    public async Task Required_diagrams_match_compiled_symbols_and_mermaid_grammar()
    {
        var path = Path.Combine(Docs, "diagram-contract.json");
        var sources = JsonSerializer.Deserialize<Source[]>(File.ReadAllText(Path.Combine(Docs, "review-scope.json")), Json)!;
        var actual = new List<Symbol>();
        foreach (var source in sources)
        {
            var type = Resolve(source.Type);
            var sourcePath = Path.GetFullPath(Path.Combine(SatelliteRoot, source.Repo, source.File));
            var trees = Directory.GetFiles(Path.GetDirectoryName(sourcePath)!, "*.cs").Select(f => (File: f, Root: CSharpSyntaxTree.ParseText(File.ReadAllText(f)).GetRoot())).ToArray();
            Assert.True(trees.Where(t => t.File == sourcePath).Any(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Any(d => d.Identifier.ValueText == type.Name.Split('`')[0])), $"{source.File}: {source.Type}: tipo ausente del archivo declarado");
            string SourceOf(MethodBase method)
            {
                var declaration = trees.SelectMany(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Where(d => d.Identifier.ValueText == type.Name.Split('`')[0])
                    .SelectMany(d => d.Members.OfType<BaseMethodDeclarationSyntax>()).Where(d => d.ParameterList.Parameters.Select(p => p.Identifier.ValueText).SequenceEqual(method.GetParameters().Select(p => p.Name)))
                    .Where(d => method is ConstructorInfo ? d is ConstructorDeclarationSyntax : d is MethodDeclarationSyntax m && m.Identifier.ValueText == method.Name && (m.TypeParameterList?.Parameters.Count ?? 0) == method.GetGenericArguments().Length)
                    .Select(d => t.File)).Distinct().ToArray();
                if (declaration.Length == 0 && method is ConstructorInfo && method.GetParameters().Length == 0) return source.File; // implicit default constructor
                if (declaration.Length == 0 && method is ConstructorInfo && trees.Any(t => t.Root.DescendantNodes().OfType<TypeDeclarationSyntax>().Any(d => d.Identifier.ValueText == type.Name.Split('`')[0] && d.ParameterList?.Parameters.Select(p => p.Identifier.ValueText).SequenceEqual(method.GetParameters().Select(p => p.Name)) == true))) return source.File;
                Assert.True(declaration.Length == 1, $"{source.File}: {type.FullName}.{method.Name}: declaración fuente ambigua/ausente");
                return Path.GetRelativePath(Path.Combine(SatelliteRoot, source.Repo), declaration.Single()).Replace('\\', '/');
            }
            // Linked API sources compile into this test assembly; other types come from their real project references.
            Assert.True(File.Exists(Path.GetFullPath(Path.Combine(SatelliteRoot, source.Repo, source.File))), $"{source.Repo}/{source.File}: {source.Type}: archivo fuente ausente");
            actual.Add(new(source.Type, source.Repo, source.File, source.Type, "type", type.Name, source.Type));
            foreach (var method in type.GetMethods(Declared).Where(m => !m.IsSpecialName && !m.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + MethodSignature(method), source.Repo, SourceOf(method), source.Type, "method", method.Name, MethodSignature(method)));
            foreach (var ctor in type.GetConstructors(Declared).Where(c => !c.IsStatic && !c.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + MethodSignature(ctor), source.Repo, SourceOf(ctor), source.Type, "constructor", ".ctor", MethodSignature(ctor)));
            foreach (var property in type.GetProperties(Declared).Where(p => !p.IsDefined(typeof(CompilerGeneratedAttribute))))
                actual.Add(new(source.Type + "|" + property.Name, source.Repo, source.File, source.Type, "property", property.Name, PropertySignature(property)));
            foreach (var tree in trees)
                foreach (var local in tree.Root.DescendantNodes().OfType<LocalFunctionStatementSyntax>().Where(l => l.Ancestors().OfType<TypeDeclarationSyntax>().First().Identifier.ValueText == type.Name.Split('`')[0]))
                {
                    var owner = local.Ancestors().OfType<MethodDeclarationSyntax>().First().Identifier.ValueText;
                    var signature = owner + "." + local.Identifier.ValueText + "(" + string.Join(", ", local.ParameterList.Parameters.Select(p => p.Identifier.ValueText + ": " + p.Type)) + "): " + local.ReturnType;
                    actual.Add(new(source.Type + "|" + signature, source.Repo, Path.GetRelativePath(Path.Combine(SatelliteRoot, source.Repo), tree.File).Replace('\\', '/'), source.Type, "function", local.Identifier.ValueText, signature));
                }
        }
        if (Environment.GetEnvironmentVariable("SCRUM244_EXPORT_SYMBOLS") == "1")
        {
            File.WriteAllText(Path.Combine(Root, ".tmp/scrum244-compiled-symbols.json"), JsonSerializer.Serialize(actual, Json));
            return; // Explicit inventory generation only; this is not a validation pass. See 05-Pruebas.md.
        }
        var contract = JsonSerializer.Deserialize<Contract>(File.ReadAllText(path), Json)!;
        var errors = new List<string>();
        foreach (var relation in contract.Relations)
        {
            var from = Resolve(relation.From);
            var to = Resolve(relation.To);
            var valid = relation.Kind == "implements" ? to.IsAssignableFrom(from) : relation.Kind == "constructor" && from.GetConstructors().Any(c => c.GetParameters().Any(p => p.ParameterType == to));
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
        var required = new[] { "01-Casos-De-Uso.md", "02-Secuencia.md", "03-Estados.md", "04-Clases.md", "05-Flujo-Tecnico-Completo.md", "06-Flujo-Series-Instrumento.md", "07-Flujo-Tecnico-ASCII.txt" };
        foreach (var file in required)
            if (!contract.Diagrams.Any(d => d.File == "Diagramas/" + file) || !File.Exists(Path.Combine(Docs, "Diagramas", file))) errors.Add($"Diagramas/{file}: diagrama requerido ausente del disco o inventario");
        // Check the actual owner/overload, not a textual method-name match. Signature includes parameter names,
        // order, nullable annotations, generic arguments, ref/out, optionality and return type.
        var inventory = File.ReadAllText(Path.Combine(Docs, "07-Inventario-Tecnico.md"));
        foreach (var symbol in contract.Symbols)
            if (!inventory.Contains(symbol.Signature.Replace("|", "&#124;"), StringComparison.Ordinal)) errors.Add($"07-Inventario-Tecnico.md: {symbol.Id}: firma omitida del inventario");
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("Tools/documentation-tests/validate-diagrams.mjs");
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(entireProcessTree: true); throw new TimeoutException("Mermaid: tiempo de espera agotado"); }
        Assert.True(process.ExitCode == 0, await output + await error);
    }
}
