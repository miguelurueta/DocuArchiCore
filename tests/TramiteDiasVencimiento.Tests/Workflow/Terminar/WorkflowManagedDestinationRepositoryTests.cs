using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using System.Data;
using System.Reflection;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowManagedDestinationRepositoryTests
{
    [Fact]
    public async Task ResolveRadicacionAsync_RejectsAmbiguousTrustedRows()
    {
        var crud = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        crud.Setup(value => value.GetAllAsync<WorkflowManagedRadicacionRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(value => captured = value)
            .ReturnsAsync(new QueryResult<WorkflowManagedRadicacionRow>
            {
                Success = true,
                Data =
                [
                    new(801, 501, 0, 41, "plantilla_segura", "RAD-001"),
                    new(802, 501, 0, 41, "plantilla_segura", "RAD-001")
                ]
            });
        var repository = new WorkflowManagedDestinationRepository(crud.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveRadicacionAsync(801, 501, 41, "RAD", CancellationToken.None);

        Assert.Equal(WorkflowManagedRepositoryStatus.Ambiguous, result.Status);
        Assert.Equal(2, captured!.Limit);
        Assert.Equal(801L, captured.Filters!["id_estado_radicado"]);
        Assert.Equal(501L, captured.Filters["id_tarea_workflow"]);
        Assert.Equal(41, captured.Filters["system_plantilla_radicado_id_Plantilla"]);
        Assert.Equal(0, captured.Filters["estado"]);
    }

    [Fact]
    public async Task ResolveDestinationAsync_RejectsMissingResponseResponsibleBeforeQuery()
    {
        var crud = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repository = new WorkflowManagedDestinationRepository(crud.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveDestinationAsync(
            0, 22, "RAD", "WF", CancellationToken.None);

        Assert.Equal(WorkflowManagedRepositoryStatus.Missing, result.Status);
        crud.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveResponseAsync_UsesTrustedTaskAndRadicadoWithDefensiveLimit()
    {
        var crud = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        crud.Setup(value => value.GetAllAsync<WorkflowManagedResponseRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(value => captured = value)
            .ReturnsAsync(new QueryResult<WorkflowManagedResponseRow> { Success = true, Data = [] });
        var repository = new WorkflowManagedDestinationRepository(crud.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveResponseAsync(19, "RAD-001", "RAD", CancellationToken.None);

        Assert.Equal(WorkflowManagedRepositoryStatus.Missing, result.Status);
        Assert.Equal(2, captured!.Limit);
        Assert.False(captured.Filters!.ContainsKey("ID_TAREA_WF"));
        Assert.Equal("RAD-001", captured.Filters["RADICADO"]);
        Assert.Contains("ID_RUTA_WF AS WorkflowRouteId", captured.RawSelect);
        Assert.Contains("ID_REMIT_DEST_INT AS InternalResponsibleId", captured.RawSelect);
    }

    [Theory]
    [InlineData(1, WorkflowManagedRepositoryStatus.Ready)]
    [InlineData(2, WorkflowManagedRepositoryStatus.Ambiguous)]
    public async Task ResolveResponseAsync_RequiresExactCardinality(
        int count,
        WorkflowManagedRepositoryStatus expected)
    {
        var rows = Enumerable.Range(1, count)
            .Select(index => new WorkflowManagedResponseRow(
                20 + index, "RAD-001", 19, 81, DateTime.UtcNow, "SAL-001", 101,
                "RESPUESTAS", "ELECTRONICO", null, null, null, 2, null, null, null, 5))
            .ToArray();
        var crud = new Mock<IDapperCrudEngine>();
        crud.Setup(value => value.GetAllAsync<WorkflowManagedResponseRow>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowManagedResponseRow> { Success = true, Data = rows });
        var repository = new WorkflowManagedDestinationRepository(crud.Object, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveResponseAsync(19, "RAD-001", "RAD", CancellationToken.None);

        Assert.Equal(expected, result.Status);
    }

    [Fact]
    public async Task HasPendingApprovalAsync_FiltersOnlyByTrustedResponseId()
    {
        var crud = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        crud.Setup(value => value.GetAllAsync<WorkflowManagedPendingApprovalRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(value => captured = value)
            .ReturnsAsync(new QueryResult<WorkflowManagedPendingApprovalRow> { Success = true, Data = [] });
        var repository = new WorkflowManagedDestinationRepository(crud.Object, new MySqlWorkflowDatabaseDialect());

        await repository.HasPendingApprovalAsync(23, "RAD", CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal(23L, captured!.Filters!["Ra_Respuesta_Radicado_ID_RESPUESTA_RADICADO"]);
        Assert.DoesNotContain(captured.Filters.Keys, key => key.Contains("usuario", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("FECHA_REGISTRO_APROBACION IS NULL", captured.RawConditions!.Single());
    }

    [Fact]
    public async Task ResolveDestinationAsync_UsesExactTrustedHopAcrossSeparatedAliases()
    {
        var engine = new DestinationQueryEngine();
        var repository = new WorkflowManagedDestinationRepository(
            engine, new MySqlWorkflowDatabaseDialect());

        var result = await repository.ResolveDestinationAsync(
            81, 22, "RAD", "WF", CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal(81, result.Value!.InternalResponsibleId);
        Assert.Equal(91, result.Value.WorkflowUserId);
        Assert.Equal(12, result.Value.WorkflowGroupId);
        Assert.Equal(44, result.Value.ActivityId);
        Assert.Equal(["RAD", "WF", "WF"], engine.Queries.Select(value => value.DefaultAlias));
        Assert.All(engine.Queries, query => Assert.Equal(2, query.Limit));
        Assert.Equal(81, engine.Queries[0].Filters!["id_Remit_Dest_Int"]);
        Assert.Equal(1, engine.Queries[1].Filters!["ESTADO_USUARIO"]);
        Assert.Equal(12, engine.Queries[2].Filters!["ID_GRUPO"]);
        Assert.Equal(22, engine.Queries[2].RawParameters!["ManagedRouteId"]);
        Assert.Equal("AND grupo.Rutas_Workflow_id_Ruta = @ManagedRouteId", engine.Queries[2].RawConditions!.Single());
        Assert.Equal(12, result.Value.WorkflowGroupId);
        var contract = string.Join(" ", engine.Queries.Select(query =>
            $"{query.RawSelect} {string.Join(' ', query.Joins ?? [])} {string.Join(' ', query.Filters?.Keys.Cast<string>() ?? Enumerable.Empty<string>())}"));
        Assert.DoesNotContain("Destinatario_Externo_id_Dest_Ext", contract, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Relacion_Gestion", contract, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Remit_Dest_Interno_id_Remit_Dest_Int", contract, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Relacion_Workflow", contract, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class DestinationQueryEngine : IDapperCrudEngine
    {
        public List<QueryOptions> Queries { get; } = [];

        public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
        {
            Queries.Add(option);
            var row = (T)Activator.CreateInstance(typeof(T), nonPublic: true)!;
            if (option.TableName.Contains("remit_dest_interno", StringComparison.OrdinalIgnoreCase))
                Set(row, "WorkflowUserId", 91);
            else if (option.TableName.Contains("usuario_workflow", StringComparison.OrdinalIgnoreCase))
            {
                Set(row, "WorkflowUserId", 91);
                Set(row, "WorkflowGroupId", 12);
                Set(row, "WorkflowUserName", "Gestora");
            }
            else
            {
                Set(row, "ActivityId", 44);
                Set(row, "ActivityName", "Gestión");
            }
            return Task.FromResult(new QueryResult<T> { Success = true, Data = [row] });
        }

        private static void Set<T>(T row, string property, object value) where T : class =>
            typeof(T).GetProperty(property, BindingFlags.Public | BindingFlags.Instance)!.SetValue(row, value);

        public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions o, IDbConnection c, IDbTransaction t, bool f) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions o, T e, string u, IDbConnection c, IDbTransaction t, bool r = true, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions o, IDbConnection c, IDbTransaction t, string u) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertAsync<T>(QueryOptions o, T e, string u, bool r = true) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions o, string u, bool r = false, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions o, T e, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions o, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions o, IDbConnection c, IDbTransaction t) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions o) => throw new NotSupportedException();
        public QueryOptions CreateQuery() => new();
    }
}
