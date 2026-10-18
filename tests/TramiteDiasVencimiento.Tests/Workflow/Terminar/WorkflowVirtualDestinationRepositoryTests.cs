using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowVirtualDestinationRepositoryTests
{
    [Fact]
    public async Task ResolveAsync_ResponsibleUser_MultiplexesWfAndDaAndResolvesExactDestination()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowVirtualRouteConfiguration("PQRS", "RADICADO"));
        Setup(engine, captured, new WorkflowVirtualRadicadoRow("2026-7"));
        Setup(engine, captured, new WorkflowVirtualRadicacionRegistryRow("ra_plantilla_pqrs"));
        Setup(engine, captured, new WorkflowVirtualManagementUserRow(31));
        Setup(engine, captured, new WorkflowVirtualUserRelationRow(41));
        Setup(engine, captured, new WorkflowVirtualUserGroupRow(51));
        Setup(engine, captured, new WorkflowVirtualGroupActivityRow(61));
        var repository = new WorkflowVirtualDestinationRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            WorkflowVirtualDestinationKind.ResponsibleUser,
            100, 22, "WF", "DA", CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal((41, 51, 61), (result.WorkflowUserId, result.WorkflowGroupId, result.ActivityId));
        Assert.Equal(["WF", "WF", "DA", "DA", "DA", "WF", "WF"],
            captured.Select(value => value.DefaultAlias).ToArray());
        Assert.Contains(captured, value => value.TableName == "DAT_ADIC_TARPQRS");
        Assert.Contains(captured, value => value.TableName == "remit_dest_interno");
        var responsibleRead = Assert.Single(captured, value =>
            value.TableName == "ra_plantilla_pqrs"
            && value.RawSelect?.Contains("ManagementUserId", StringComparison.Ordinal) == true);
        Assert.Equal(
            "Destinatario_Externo_id_Dest_Ext AS ManagementUserId",
            responsibleRead.RawSelect);
        Assert.DoesNotContain(captured, value =>
            value.RawSelect?.Contains(
                "Remit_Dest_Interno_id_Remit_Dest_Int AS ManagementUserId",
                StringComparison.Ordinal) == true);
        Assert.All(captured, value => Assert.Equal(2, value.Limit));
    }

    [Fact]
    public async Task ResolveAsync_ResponsibleUser_UsesInternalResponsibleWhenExternalIdAlsoMatchesWorkflowUser()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowVirtualRouteConfiguration("TARCONTABILIDADCCV", "RADICADO"));
        Setup(engine, captured, new WorkflowVirtualRadicadoRow("2000466703321"));
        Setup(engine, captured, new WorkflowVirtualRadicacionRegistryRow("RAD_GESTION"));
        // Real historical collision: external third-party 161 also resolves to Workflow 153,
        // while the authoritative internal responsible 136 must resolve to Workflow 139.
        Setup(engine, captured, new WorkflowVirtualManagementUserRow(Convert.ToUInt64(136)));
        Setup(engine, captured, new WorkflowVirtualUserRelationRow(Convert.ToUInt64(139)));
        Setup(engine, captured, new WorkflowVirtualUserGroupRow(Convert.ToUInt64(65)));
        Setup(engine, captured, new WorkflowVirtualGroupActivityRow(Convert.ToUInt64(130)));
        var repository = new WorkflowVirtualDestinationRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            WorkflowVirtualDestinationKind.ResponsibleUser,
            677, 9, "WF", "DA", CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal((139, 65, 130), (result.WorkflowUserId, result.WorkflowGroupId, result.ActivityId));
        Assert.Contains(captured, value =>
            value.RawSelect == "Destinatario_Externo_id_Dest_Ext AS ManagementUserId");
        var workflowRelation = Assert.Single(captured, value => value.TableName == "remit_dest_interno");
        Assert.Equal(136, workflowRelation.Filters!["id_Remit_Dest_Int"]);
        Assert.DoesNotContain(captured, value =>
            value.TableName == "remit_dest_interno"
            && Equals(value.Filters!["id_Remit_Dest_Int"], 161));
    }

    [Fact]
    public async Task ResolveAsync_FilingResponsible_RequiresRadicadorManagementRelationInDa()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowVirtualRouteConfiguration("PQRS", "RADICADO"));
        Setup(engine, captured, new WorkflowVirtualRadicadoRow("2026-8"));
        Setup(engine, captured, new WorkflowVirtualRadicacionRegistryRow("ra_plantilla_pqrs"));
        Setup(engine, captured, new WorkflowVirtualFilingUserRow(71));
        Setup(engine, captured, new WorkflowVirtualManagementUserRow(31));
        Setup(engine, captured, new WorkflowVirtualUserRelationRow(41));
        Setup(engine, captured, new WorkflowVirtualUserGroupRow(51));
        Setup(engine, captured, new WorkflowVirtualGroupActivityRow(61));
        var repository = new WorkflowVirtualDestinationRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            WorkflowVirtualDestinationKind.FilingResponsibleUser,
            100, 22, "WF", "DA", CancellationToken.None);

        Assert.True(result.IsReady);
        var radicadorRelation = Assert.Single(captured, value => value.TableName == "usuario_radicador");
        Assert.Equal("DA", radicadorRelation.DefaultAlias);
        Assert.Equal(71, radicadorRelation.Filters!["id_usuario"]);
    }

    [Fact]
    public async Task ResolveAsync_InvalidDynamicIdentifierFailsClosedBeforeDynamicRead()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        Setup(engine, captured, new WorkflowVirtualRouteConfiguration("PQRS;DROP", "RADICADO"));
        var repository = new WorkflowVirtualDestinationRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            WorkflowVirtualDestinationKind.ResponsibleUser,
            100, 22, "WF", "DA", CancellationToken.None);

        Assert.Equal(WorkflowVirtualDestinationStatus.InvalidConfiguration, result.Status);
        Assert.Single(captured);
    }

    [Fact]
    public async Task ResolveAsync_AmbiguousHopFailsClosed()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var captured = new List<QueryOptions>();
        SetupMany(engine, captured,
            new WorkflowVirtualRouteConfiguration("PQRS", "RADICADO"),
            new WorkflowVirtualRouteConfiguration("PQRS2", "RADICADO"));
        var repository = new WorkflowVirtualDestinationRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveAsync(
            WorkflowVirtualDestinationKind.ResponsibleUser,
            100, 22, "WF", "DA", CancellationToken.None);

        Assert.Equal(WorkflowVirtualDestinationStatus.Ambiguous, result.Status);
        Assert.Single(captured);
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
