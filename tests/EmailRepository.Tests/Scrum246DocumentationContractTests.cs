using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.Repository.Repositorio.Email;
using Xunit;

namespace EmailRepository.Tests;

public sealed class Scrum246DocumentationDiagramsContractTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true, WriteIndented = true };
    private static readonly (Type Type, string Repo, string File)[] Sources = [
        (typeof(AzureServiceBusEmailConsumer), "MiApp.Services", "Service/Email/Queue/AzureServiceBusEmailConsumer.cs"),
        (typeof(ProcesadorMensajeCorreo).Assembly.GetType("MiApp.Services.Service.Email.Queue.EmailWorkerTelemetry")!, "MiApp.Services", "Service/Email/Queue/EmailWorkerTelemetry.cs"),
        (typeof(ProcesadorMensajeCorreo), "MiApp.Services", "Service/Email/Queue/ProcesadorMensajeCorreo.cs"),
        (typeof(EmailProviderFailureDiagnostic), "MiApp.Services", "Service/Email/Queue/EmailProviderFailureDiagnostic.cs"),
        (typeof(IProcesadorMensajeCorreo), "MiApp.Services", "Service/Email/Queue/ProcesadorMensajeCorreo.cs"),
        (typeof(EmailQueueOptions), "MiApp.Services", "Service/Email/Queue/EmailQueueOptions.cs"),
        (typeof(EmailDispatchWorkerHostedService), "MiApp.Services", "Service/Email/Queue/EmailDispatchWorkerHostedService.cs"),
        (typeof(EmailOutboxRecoveryService), "MiApp.Services", "Service/Email/Queue/EmailOutboxRecoveryService.cs"),
        (typeof(EmailOutboxRecoveryWorker), "MiApp.Services", "Service/Email/Queue/EmailOutboxRecoveryWorker.cs"),
        (typeof(EmailWorkerHealthCheck), "MiApp.Services", "Service/Email/Queue/EmailWorkerHealthCheck.cs"),
        (typeof(EmailWorkerStatus), "MiApp.Services", "Service/Email/Queue/EmailWorkerHealthCheck.cs"),
        (typeof(IEmailProvider), "MiApp.Services", "Service/Email/IEmailProvider.cs"),
        (typeof(EmailProviderResult), "MiApp.Services", "Service/Email/IEmailProvider.cs"),
        (typeof(IEmailProviderResolver), "MiApp.Services", "Service/Email/IEmailProvider.cs"),
        (typeof(AzureCommunicationServicesEmailProvider), "MiApp.Services", "Service/Email/AzureCommunicationServicesEmailProvider.cs"),
        (typeof(CertimailEmailProvider), "MiApp.Services", "Service/Email/CertimailEmailProvider.cs"),
        (typeof(EmailProviderResolver), "MiApp.Services", "Service/Email/CertimailEmailProvider.cs"),
        (typeof(MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1), "MiApp.DTOs", "DTOs/Email/Queue/EmailQueueMessageV1.cs"),
        (typeof(MiApp.Models.Models.Email.RaEmailOutbox), "MiApp.Models", "Models/Email/RaEmailOutbox.cs"),
        (typeof(IRepositorioCorreo), "MiApp.Repository", "Repositorio/Email/IRepositorioCorreo.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore), "MiApp.Services", "Service/Email/Attachments/FileEmailAttachmentStore.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore), "MiApp.Services", "Service/Email/Attachments/EmailAttachmentContracts.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider), "MiApp.Services", "Service/Email/Attachments/EmailAttachmentContracts.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.EmailAttachmentContent), "MiApp.Services", "Service/Email/Attachments/EmailAttachmentContracts.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions), "MiApp.Services", "Service/Email/Attachments/EmailAttachmentOptions.cs")
        ,(typeof(MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner), "MiApp.Services", "Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs")
        ,(typeof(MiApp.Models.Models.Email.RaEmailOutboxAdjunto), "MiApp.Models", "Models/Email/RaEmailOutboxAdjunto.cs")
    ];
    internal static string Root
    {
        get { var p = new DirectoryInfo(AppContext.BaseDirectory); while (p is not null && !File.Exists(Path.Combine(p.FullName, "DocuArchiCore.csproj"))) p = p.Parent; return p!.FullName; }
    }
    private static string Docs => Path.Combine(Root, "Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono");
    private static string SatelliteRoot => Environment.GetEnvironmentVariable("SCRUM244_SATELLITE_ROOT") ?? Path.GetFullPath(Path.Combine(Root, ".."));
    public sealed record Symbol(string Owner, string Repo, string File, string Kind, string Signature);
    private static Symbol[] Current()
    {
        var result = new List<Symbol>();
        foreach (var source in Sources)
        {
            var path = Path.GetFullPath(Path.Combine(SatelliteRoot, source.Repo, source.File));
            var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(path));
            Assert.Contains(tree.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>(), t => t.Identifier.ValueText == source.Type.Name
                && string.Join(".", t.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(n => n.Name.ToString())) == source.Type.Namespace);
            void Add(string kind, string signature) => result.Add(new(source.Type.FullName!, source.Repo, source.File, kind, signature));
            Add("type", source.Type.FullName!);
            foreach (var method in source.Type.GetMethods(Declared).Where(m => !m.IsSpecialName && !m.IsDefined(typeof(CompilerGeneratedAttribute)))) Add("method", Scrum244DocumentationDiagramsContractTests.MethodSignature(method));
            foreach (var ctor in source.Type.GetConstructors(Declared).Where(c => !c.IsStatic)) Add("constructor", Scrum244DocumentationDiagramsContractTests.MethodSignature(ctor));
            foreach (var property in source.Type.GetProperties(Declared)) Add("property", Scrum244DocumentationDiagramsContractTests.PropertySignature(property));
        }
        return result.ToArray();
    }
    private static List<string> Validate(Symbol[] expected)
    {
        var actual = Current(); var errors = new List<string>();
        foreach (var symbol in expected)
            if (!actual.Contains(symbol)) errors.Add($"{symbol.File}: {symbol.Owner}: firma o propietario inexistente: {symbol.Signature}");
        foreach (var symbol in actual)
            if (!expected.Contains(symbol)) errors.Add($"{symbol.File}: {symbol.Owner}: simbolo sin inventariar: {symbol.Signature}");
        return errors;
    }
    [Fact]
    public async Task WorkerDocumentationMatchesCompiledSignaturesAndMermaid()
    {
        var path = Path.Combine(Docs, "worker-symbols.json");
        if (Environment.GetEnvironmentVariable("SCRUM246_EXPORT_SYMBOLS") == "1")
        { File.WriteAllText(Path.Combine(Root, ".tmp/scrum246-compiled-symbols.json"), JsonSerializer.Serialize(Current(), Json)); return; }
        var symbols = JsonSerializer.Deserialize<Symbol[]>(File.ReadAllText(path), Json)!;
        symbols = EmailDocumentationComposition.Componer(symbols, "worker246");
        var errors = Validate(symbols);
        var inventory = EmailDocumentationComposition.AgregarInventario(File.ReadAllText(Path.Combine(Docs, "07-Inventario-Tecnico.md")));
        foreach (var symbol in symbols)
            if (!inventory.Split('\n').Any(l => l.Contains(symbol.Owner) && l.Contains(symbol.File) && l.Contains(symbol.Signature.Replace("|", "&#124;")))) errors.Add($"07-Inventario-Tecnico.md: {symbol.Owner}: firma omitida");
        Assert.True(errors.Count == 0, string.Join('\n', errors));
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root, RedirectStandardError = true, RedirectStandardOutput = true, UseShellExecute = false };
        start.ArgumentList.Add("Tools/documentation-tests/validate-worker-diagrams.mjs"); start.ArgumentList.Add(Docs);
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(); var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(true); throw; }
        Assert.True(process.ExitCode == 0, await output + await error);
    }
    [Theory]
    [InlineData("signature")]
    [InlineData("owner")]
    [InlineData("missing")]
    public void StructuralValidationRejectsWrongSignatureOwnerOrMissingSymbol(string defect)
    {
        var symbols = Current();
        symbols[0] = defect == "signature" ? symbols[0] with { Signature = "Missing()" }
            : defect == "owner" ? symbols[0] with { Owner = "Missing.Owner" } : symbols[0] with { File = "missing.cs" };
        Assert.NotEmpty(Validate(symbols));
    }
}
