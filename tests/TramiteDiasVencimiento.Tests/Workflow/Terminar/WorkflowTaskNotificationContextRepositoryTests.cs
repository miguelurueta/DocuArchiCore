using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskNotificationContextRepositoryTests
{
    [Fact]
    public async Task ResolveAsync_IndividualDestination_ProjectsOnlyTrustedPersistence()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowTaskNotificationStateRow
        {
            TaskId = 100,
            CreatedStateId = 205,
            RouteId = 22,
            ActivityId = 44,
            WorkflowUserId = 71,
            RouteName = "PQRS"
        });
        SetupMany(engine, captured,
            new WorkflowTaskNotificationFieldRow { FieldName = "RADICADO", IsRadicado = 1 },
            new WorkflowTaskNotificationFieldRow { FieldName = "TRAMITE", IsTramite = 1 },
            new WorkflowTaskNotificationFieldRow { FieldName = "BENEFICIARIO", IsBeneficiary = 1 });
        Setup(engine, captured, new WorkflowTaskNotificationDataRow
        {
            Radicado = " 2026-100 ",
            Tramite = " Solicitud ",
            Beneficiary = " Ciudadano "
        });
        var repository = new WorkflowTaskNotificationContextRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            new TrustedWorkflowTaskNotificationReference(100, 205, emailEnabled: true),
            "WF",
            CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal(100, result.Projection!.TaskId);
        Assert.Equal(205, result.Projection.CreatedStateId);
        Assert.Equal("2026-100", result.Projection.Radicado);
        Assert.Equal("Solicitud", result.Projection.Tramite);
        Assert.Equal("Ciudadano", result.Projection.Beneficiary);
        Assert.Equal(WorkflowTaskNotificationDestinationType.Individual,
            result.Projection.DestinationType);
        Assert.Equal(71, result.Projection.WorkflowUserId);
        Assert.Null(result.Projection.WorkflowGroupId);
        Assert.True(result.Projection.EmailEnabled);

        var stateQuery = captured[0];
        Assert.Equal(100L, stateQuery.Filters["etw.Inicio_Tareas_Workflow_id_Tarea"]);
        Assert.Equal(205L, stateQuery.Filters["etw.id_Estado"]);
        Assert.DoesNotContain(captured, query =>
            query.Filters.Keys.Any(key => key.Contains("email", StringComparison.OrdinalIgnoreCase)));
        Assert.Equal("DAT_ADIC_TARPQRS", captured[2].TableName);
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveAsync_GroupDestination_UsesTheSingleActivePersistedGroup()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowTaskNotificationStateRow
        {
            TaskId = 100,
            CreatedStateId = 205,
            RouteId = 22,
            ActivityId = 44,
            WorkflowUserId = null,
            RouteName = "PQRS"
        });
        SetupMany(engine, captured,
            new WorkflowTaskNotificationFieldRow { FieldName = "RADICADO", IsRadicado = 1 },
            new WorkflowTaskNotificationFieldRow { FieldName = "TRAMITE", IsTramite = 1 });
        Setup(engine, captured, new WorkflowTaskNotificationDataRow
        {
            Radicado = "2026-100",
            Tramite = "Solicitud"
        });
        Setup(engine, captured, new WorkflowTaskNotificationGroupRow
        {
            GroupId = 81,
            GroupName = " Gestión documental "
        });
        var repository = new WorkflowTaskNotificationContextRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            new TrustedWorkflowTaskNotificationReference(100, 205, emailEnabled: false),
            "WF",
            CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal(WorkflowTaskNotificationDestinationType.Group,
            result.Projection!.DestinationType);
        Assert.Equal(81, result.Projection.WorkflowGroupId);
        Assert.Equal("Gestión documental", result.Projection.DestinationName);
        Assert.Null(result.Projection.WorkflowUserId);
        Assert.False(result.Projection.EmailEnabled);
        var groupQuery = Assert.Single(captured, query => query.TableName == "grupos_workflow");
        Assert.Equal(22, groupQuery.Filters["Rutas_Workflow_id_Ruta"]);
        Assert.Equal(44, groupQuery.Filters["id_Actividad"]);
        Assert.Equal(1, groupQuery.Filters["Estado_Grupo"]);
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveAsync_InvalidDynamicIdentifier_FailsClosedBeforeDataRead()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowTaskNotificationStateRow
        {
            TaskId = 100,
            CreatedStateId = 205,
            RouteId = 22,
            ActivityId = 44,
            WorkflowUserId = 71,
            RouteName = "PQRS;DROP"
        });
        var repository = new WorkflowTaskNotificationContextRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            new TrustedWorkflowTaskNotificationReference(100, 205, emailEnabled: true),
            "WF",
            CancellationToken.None);

        Assert.Equal(WorkflowTaskNotificationProjectionStatus.InvalidConfiguration, result.Status);
        Assert.Single(captured);
        engine.VerifyAll();
    }

    [Fact]
    public void Models_RejectInvalidReferencesAndHttpRequestHasNoDestinationFacts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrustedWorkflowTaskNotificationReference(0, 205, true));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrustedWorkflowTaskNotificationReference(100, 0, true));

        var requestProperties = typeof(CompleteWorkflowTaskRequestDto)
            .GetProperties()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("WorkflowUserId", requestProperties);
        Assert.DoesNotContain("WorkflowGroupId", requestProperties);
        Assert.DoesNotContain("Radicado", requestProperties);
        Assert.DoesNotContain("Tramite", requestProperties);
        Assert.DoesNotContain("Beneficiary", requestProperties);
        Assert.DoesNotContain("EmailEnabled", requestProperties);
    }

    private static void Setup<T>(
        Mock<IDapperCrudEngine> engine,
        List<QueryOptions> captured,
        T row) where T : class => SetupMany(engine, captured, row);

    private static void SetupMany<T>(
        Mock<IDapperCrudEngine> engine,
        List<QueryOptions> captured,
        params T[] rows) where T : class
    {
        engine.Setup(value => value.GetAllAsync<T>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(captured.Add)
            .ReturnsAsync(new QueryResult<T> { Success = true, Data = rows.ToList() });
    }
}
