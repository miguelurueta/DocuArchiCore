using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class MySqlWorkflowDatabaseDialectTests
{
    private readonly MySqlWorkflowDatabaseDialect _dialect = new();

    [Fact]
    public void ExposesSafeMySqlAtomicPrimitives()
    {
        Assert.Equal("mysql", _dialect.EngineName);
        Assert.Equal("`wf`.`estados_tarea_workflow`", _dialect.QuoteQualifiedName("wf", "estados_tarea_workflow"));
        Assert.Contains("FOR UPDATE", _dialect.ActiveTaskLockSql);
        Assert.Contains("LAST_INSERT_ID", _dialect.GeneratedIdentitySql);
        Assert.Throws<ArgumentException>(() => _dialect.QuoteIdentifier("wf`unsafe"));
    }

    [Fact]
    public async Task ReadMetadataAsync_RejectsConnectionFromAnotherProvider()
    {
        var connection = new Mock<IDbConnection>(MockBehavior.Strict).Object;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _dialect.ReadMetadataAsync(connection, null!, CancellationToken.None));
    }

    [Fact]
    public void AllowsDifferentSchemasOnSameMySqlInstance()
    {
        var result = _dialect.CreateUnverifiedTopology(
            new TrustedWorkflowTopologyRequest("WF", "DA", true),
            "Server=db01;Port=3306;Database=workflow;User Id=test",
            "Server=DB01;Port=3306;Database=radicacion;User Id=test");

        Assert.True(result.IsEligible);
        Assert.Equal("workflow", result.Topology!.WorkflowSchema);
        Assert.Equal("radicacion", result.Topology.RadicacionSchema);
    }
}
