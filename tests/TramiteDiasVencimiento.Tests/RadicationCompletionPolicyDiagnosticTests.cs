using System.Text.Json;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RadicationCompletionPolicyTests
{
    [Fact]
    public async Task Scrum488_VinculoAusente_ConservaContratoYNoConsultaGateway()
    {
        var service = BuildService(RegistroDiagnostico(), out _, out var gateway);
        var result = await service.GetAsync(99, 10, "DA", "WF", "0HNTEST:00000001", CancellationToken.None);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        Assert.Equal("RADICATION_TASK_LINK_MISSING", result.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("0HNTEST:00000001", result.meta.RequestId);
        Assert.Contains("0HNTEST:00000001", result.message);
        gateway.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, false, "RADICATION_RECORD_NOT_FOUND")]
    [InlineData(false, true, "RADICATION_RECORD_AMBIGUOUS")]
    [InlineData(true, false, "RADICATION_RECORD_READ_FAILED")]
    public async Task Scrum488_LecturasDistintas_NoSeConfundenNiCambian404(bool failed, bool ambiguous, string expected)
    {
        var service = BuildService(RegistroDiagnostico(), out var repository, out var gateway);
        repository.Setup(x => x.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", It.IsAny<DatabaseOperationDiagnostics>(), It.IsAny<CancellationToken>()))
            .Callback<long, string, DatabaseOperationDiagnostics, CancellationToken>((_, _, diagnostic, _) =>
            {
                if (failed) diagnostic.Capture("read-radication-policy", null);
            }).ReturnsAsync(new AppResponses<RadicationCompletionPolicyRecord>
            {
                success = false, data = null!, errors = [new AppError { Code = ambiguous ? "RADICACION_COMPLETION_POLICY_AMBIGUOUS" : "RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE" }]
            });
        var result = await service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None);
        Assert.Equal("RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE", Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.Equal(404, RadicationCompletionPolicyErrorCatalog.Get(Assert.IsType<AppError>(result.errors.Single()).Code).HttpStatus);
        Assert.Equal(expected, result.meta!.Metadata!["TechnicalCode"]);
        gateway.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Scrum488_CausaDatosAnidada_PreservaTimeoutSinTextoCrudo()
    {
        var service = BuildService(RegistroDiagnostico(), out var repository, out _);
        var poison = "private-sentinel SQL SELECT secret FROM tabla; Password=private-sentinel C:\\private\\secret";
        repository.Setup(x => x.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", It.IsAny<DatabaseOperationDiagnostics>(), It.IsAny<CancellationToken>()))
            .Callback<long, string, DatabaseOperationDiagnostics, CancellationToken>((_, _, diagnostic, _) => diagnostic.Capture("read-radication-policy", new InvalidOperationException(poison, new TimeoutException(poison))))
            .ReturnsAsync(new AppResponses<RadicationCompletionPolicyRecord> { success = false, data = null! });
        var result = await service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None);
        Assert.Equal("WORKFLOW_DEPENDENCY_TIMEOUT", result.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("read-radication-policy", result.meta.Metadata["Operation"]);
        Assert.Contains("tiempo de espera", (string)result.meta.Metadata["TechnicalDetail"]!);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(result));
    }

    [Theory]
    [InlineData(0, "RADICATION_IDENTITY_UNAVAILABLE")]
    [InlineData(1, "RADICATION_IDENTITY_RELATION_INVALID")]
    [InlineData(2, "RADICATION_IDENTITY_READ_FAILED")]
    public async Task Scrum488_IdentidadDiferenciaAusenciaRelacionYFallo(int scenario, string expected)
    {
        _ = BuildService(RegistroDiagnostico(), out var repository, out var gateway);
        var identity = new Mock<IRemitDestInternoR>();
        identity.Setup(x => x.SolicitaEstructuraIdUsuarioGestion(10, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<int, string, DatabaseOperationDiagnostics>((_, _, capture) => { if (scenario == 2) capture.Capture("read-da-user", null); })
            .ReturnsAsync(new AppResponses<RemitDestInterno> { success = scenario == 1, data = scenario == 1 ? CrearIdentidadDiagnostico(0) : null!, message = "private-sentinel" });
        var service = new RadicationCompletionPolicyService(identity.Object, repository.Object, gateway.Object);
        var result = await service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None);
        Assert.Equal("RADICACION_COMPLETION_ACCESS_DENIED", Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.Equal(expected, result.meta!.Metadata!["TechnicalCode"]);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(result));
        repository.VerifyNoOtherCalls();
        gateway.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Scrum488_RemapPublico_ConservaMotivoDePropietario()
    {
        var record = RegistroDiagnostico(); record.IdTareaWorkflow = 123;
        var service = BuildService(record, out _, out var gateway);
        var diagnostic = new RadicationCompletionPolicyDiagnostic(RadicationCompletionPolicyFailure.TaskOwnerDenied);
        gateway.Setup(x => x.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution { Success = false, ErrorCode = RadicationCompletionPolicyErrorCatalog.AccessDenied, Diagnostic = diagnostic });
        var result = await service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None);
        Assert.Equal("WORKFLOW_TASK_NOT_ACTIVE", Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.Equal("WORKFLOW_TASK_OWNER_DENIED", result.meta!.Metadata!["TechnicalCode"]);
    }

    [Theory]
    [InlineData(RadicationCompletionPolicyField.TaskId)]
    [InlineData(RadicationCompletionPolicyField.TokenVersion)]
    [InlineData(RadicationCompletionPolicyField.PolicyVersion)]
    [InlineData(RadicationCompletionPolicyField.DestinationLabel)]
    [InlineData(RadicationCompletionPolicyField.PreviewToken)]
    [InlineData(RadicationCompletionPolicyField.CommandUri)]
    public async Task Scrum488_ExitoGestionadoIncompleto_DescribeCampoSinPoliticaParcial(RadicationCompletionPolicyField missing)
    {
        var record = RegistroDiagnostico(); record.IdTareaWorkflow = 123; record.RequiereRespuesta = 1;
        var service = BuildService(record, out _, out var gateway);
        gateway.Setup(x => x.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = true, TaskId = missing == RadicationCompletionPolicyField.TaskId ? null : "123",
                TokenVersion = missing == RadicationCompletionPolicyField.TokenVersion ? 0 : 1,
                PolicyVersion = missing == RadicationCompletionPolicyField.PolicyVersion ? null : "1.0",
                DestinationLabel = missing == RadicationCompletionPolicyField.DestinationLabel ? null : "synthetic-destination",
                PreviewToken = missing == RadicationCompletionPolicyField.PreviewToken ? null : "synthetic-token",
                CommandUri = missing == RadicationCompletionPolicyField.CommandUri ? null : "/api/workflow/tareas/123/terminaciones"
            });
        var result = await service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None);
        Assert.False(result.success); Assert.Null(result.data);
        Assert.Equal("WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE", Assert.IsType<AppError>(result.errors!.Single()).Code);
        Assert.Equal("WORKFLOW_POLICY_RESULT_INCOMPLETE", result.meta!.Metadata!["TechnicalCode"]);
        Assert.Contains(missing.ToString(), (string)result.meta.Metadata["TechnicalDetail"]!);
        Assert.DoesNotContain("synthetic-token", JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task Scrum488_CancelacionDeLectura_NoSeConvierteEnError()
    {
        var service = BuildService(RegistroDiagnostico(), out var repository, out _);
        repository.Setup(x => x.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", It.IsAny<DatabaseOperationDiagnostics>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());
        await Assert.ThrowsAsync<OperationCanceledException>(() => service.GetAsync(99, 10, "DA", "WF", "same:request", CancellationToken.None));
    }

    private static RadicationCompletionPolicyRecord RegistroDiagnostico() => new()
    {
        IdEstadoRadicado = 99, IdUsuarioRadicador = 55, IdPlantilla = 100, IdTipoDocEntrante = 9,
        IdPlantillaTipoDocEntrante = 100, Estado = 0, UtilTipoModuloEnvio = 2
    };

    internal static RemitDestInterno CrearIdentidadDiagnostico(int relation = 55) => new()
    {
        Relacion_Id_Usuario_Radicacion = relation, Nombre_Remitente = string.Empty,
        Cargo_Remite = string.Empty, Login_Usuario = string.Empty, Pasw_Usuario = string.Empty,
        Correo_Electronico = string.Empty, Telefono_Usuario = string.Empty, Firma_Usuario = [],
        Pasw_Encript = string.Empty, Relacion_Workflow_Login = string.Empty,
        Relacion_Da_Login = string.Empty, Relacion_Login_Radicacion = string.Empty,
        Identificacion = string.Empty, Direccion = string.Empty, Relacion_Workflow_Login_Extend = string.Empty
    };
}

public sealed partial class RadicationCompletionPolicyRepositoryTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scrum488_CapturaFalloDelMotor_InclusoSinExcepcion(bool hasCause)
    {
        var engine = new Mock<IDapperCrudEngine>();
        var cause = hasCause ? new TimeoutException("private-sentinel") : null;
        var failed = new QueryResult<RadicationCompletionPolicyRecord> { Success = false };
        typeof(QueryResult<RadicationCompletionPolicyRecord>).GetProperty("Cause",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(failed, cause);
        engine.Setup(x => x.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>())).ReturnsAsync(failed);
        var capture = new DatabaseOperationDiagnostics();
        var result = await new RadicationCompletionPolicyRepository(engine.Object).ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", capture, CancellationToken.None);
        Assert.False(result.success); Assert.True(capture.Failed); Assert.Same(cause, capture.Cause);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task Scrum488_LecturaVacia_NoMarcaFalloDeDatos()
    {
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(x => x.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RadicationCompletionPolicyRecord> { Success = true, Data = [] });
        var capture = new DatabaseOperationDiagnostics();
        var result = await new RadicationCompletionPolicyRepository(engine.Object).ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", capture, CancellationToken.None);
        Assert.False(result.success); Assert.False(capture.Failed); Assert.Null(capture.Cause);
    }

    [Fact]
    public async Task Scrum488_ExcepcionYCancellation_PreservanSuSemantica()
    {
        var engine = new Mock<IDapperCrudEngine>();
        var cause = new InvalidOperationException("private-sentinel");
        engine.Setup(x => x.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>())).ThrowsAsync(cause);
        var capture = new DatabaseOperationDiagnostics();
        var repository = new RadicationCompletionPolicyRepository(engine.Object);
        var result = await repository.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", capture, CancellationToken.None);
        Assert.False(result.success); Assert.Same(cause, capture.Cause);
        engine.Setup(x => x.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>())).ThrowsAsync(new OperationCanceledException());
        var cancellationCapture = new DatabaseOperationDiagnostics();
        await Assert.ThrowsAsync<OperationCanceledException>(() => repository.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", cancellationCapture, CancellationToken.None));
        Assert.False(cancellationCapture.Failed);
    }
}
