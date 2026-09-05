using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class SqlServerWorkflowDatabaseDialectTests
{
    private readonly SqlServerWorkflowDatabaseDialect _dialect = new();

    [Fact]
    public void QuotesQualifiedIdentifiers()
    {
        Assert.Equal("[wf].[inicio_tareas_workflow]", _dialect.QuoteQualifiedName("wf", "inicio_tareas_workflow"));
        Assert.Throws<ArgumentException>(() => _dialect.QuoteIdentifier("wf]drop"));
    }

    [Fact]
    public void ExposesSqlServerAtomicPrimitives()
    {
        Assert.Equal("sqlserver", _dialect.EngineName);
        Assert.Contains("UPDLOCK", _dialect.ActiveTaskLockSql);
        Assert.Contains("HOLDLOCK", _dialect.ActiveTaskLockSql);
        Assert.Contains("SCOPE_IDENTITY", _dialect.GeneratedIdentitySql);
    }

    [Fact]
    public void EndpointIdentityRequiresSameEngineHostAndPort()
    {
        var left = new WorkflowDatabaseEndpointIdentity("db01", 1433u, "sqlserver");
        Assert.True(left.IsSameInstance(new WorkflowDatabaseEndpointIdentity("DB01", 1433u, "SQLSERVER")));
        Assert.False(left.IsSameInstance(new WorkflowDatabaseEndpointIdentity("db01", 3306u, "sqlserver")));
        Assert.False(left.IsSameInstance(new WorkflowDatabaseEndpointIdentity("db01", 1433u, "mysql")));
    }

    [Fact]
    public void CreatesTopologyOnlyForSameSqlServerDatabase()
    {
        var request = new TrustedWorkflowTopologyRequest("WF", "DA", true);
        var result = _dialect.CreateUnverifiedTopology(request,
            "Server=db01;Database=docuarchi;Integrated Security=true;TrustServerCertificate=true",
            "Server=DB01;Database=DOCUARCHI;Integrated Security=true;TrustServerCertificate=true");

        Assert.True(result.IsEligible);
        Assert.Equal("wf", result.Topology!.WorkflowSchema);
        Assert.Equal("da", result.Topology.RadicacionSchema);
    }

    [Theory]
    [InlineData("Server=db02;Database=docuarchi;Integrated Security=true;TrustServerCertificate=true")]
    [InlineData("Server=db01;Database=otro_dominio;Integrated Security=true;TrustServerCertificate=true")]
    public void RejectsDifferentSqlServerTransactionDomain(string radicacionConnection)
    {
        var result = _dialect.CreateUnverifiedTopology(
            new TrustedWorkflowTopologyRequest("WF", "DA", true),
            "Server=db01;Database=docuarchi;Integrated Security=true;TrustServerCertificate=true",
            radicacionConnection);

        Assert.False(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.DifferentTransactionDomain, result.Failure);
    }
}
