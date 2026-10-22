using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.Extensions.Logging;
using Moq;

namespace TramiteDiasVencimiento.Tests;

internal sealed class CrearExpedienteDiagnosticFixture
{
    public Mock<ICurrentUserService> User { get; } = new();
    public Mock<IInstrumentoArchivisticoScopePolicy> Scope { get; } = new();
    public Mock<IInstrumentoArchivisticoRetencionRepository> Retention { get; } = new();
    public Mock<IExpedienteWriteRepository> Repository { get; } = new();
    public Mock<IExpedienteIndiceXmlInitializer> Xml { get; } = new();
    public CloseRadicationHttpTests.CaptureProvider Capture { get; } = new("CrearExpediente");

    public CrearExpedienteDiagnosticFixture()
    {
        User.Setup(x=>x.HasPermission(It.IsAny<string>())).Returns(true);
        User.Setup(x=>x.ResolveUsuarioIdOrThrow()).Returns(1);
        User.Setup(x=>x.ResolveAliasOrThrow()).Returns("da");
        User.Setup(x=>x.ResolveLoginOrThrow()).Returns("isolated-test");
        User.Setup(x=>x.GetClaimValue(It.IsAny<string>())).Returns("1");
        Scope.Setup(x=>x.ResolveAsync(It.IsAny<string>())).ReturnsAsync(new InstrumentoArchivisticoScope(true,null,"GLOBAL"));
        Retention.Setup(x=>x.GetInstrumentAsync(It.IsAny<int>(),It.IsAny<string>()))
            .ReturnsAsync(new InstrumentoRetencionInstrumentRow {IdInstrumento=1,IdTipoInstrumento=1,EstadoInstrumento=1});
        Retention.Setup(x=>x.GetSeriesRetentionAsync(It.IsAny<int>(),It.IsAny<int>(),It.IsAny<string>()))
            .ReturnsAsync(new InstrumentoRetencionConfigurationRow {IdSerie=1,TiempoRetencionGestion=1,TiempoRetencionCentral=2});
        Repository.Setup(x=>x.ResolveLookupAsync(It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),
            It.IsAny<int?>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int?>(),It.IsAny<int?>(),
            It.IsAny<int>(),It.IsAny<int>(),It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearExpedienteTests.BuildWriteCommand().Lookup);
        Repository.Setup(x=>x.CreateAsync(It.IsAny<ExpedienteWriteCommand>(),It.IsAny<string>(),
            It.IsAny<Func<ExpedienteWriteResult,CancellationToken,Task<string>>>(),
            It.IsAny<Func<string,CancellationToken,Task>>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExpedienteWriteResult(1,1,"26-1-1-1","name",1,"test-only"));
        Xml.Setup(x=>x.InitializeAsync(It.IsAny<ExpedienteWriteResult>(),It.IsAny<ExpedienteCreateLookup>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync("isolated-test.xml");
    }

    public CrearExpedienteUseCase Create(IExpedienteWriteRepository? repository=null, ILogger<CrearExpedienteUseCase>? logger=null)
    {
        logger ??= LoggerFactory.Create(builder=>builder.ClearProviders().AddProvider(Capture)).CreateLogger<CrearExpedienteUseCase>();
        return new(User.Object,Scope.Object,Retention.Object,repository??Repository.Object,Xml.Object,logger);
    }
    public static CrearExpedienteRequestDto Request() => new()
    {
        NombreExpediente="name",IdTipoExpediente=1,IdTipoUnidadDocumental=1,IdInstrumento=1,
        IdCiclo=1,IdOrganigrama=1,IdArea=1,IdSerie=1,FechaExtremaInicial=new DateTime(2026,10,21)
    };
}
