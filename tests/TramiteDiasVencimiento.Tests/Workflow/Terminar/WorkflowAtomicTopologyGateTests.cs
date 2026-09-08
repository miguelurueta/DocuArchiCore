using Microsoft.Extensions.Configuration;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowAtomicTopologyGateTests
{
    [Fact]
    public async Task ResolveAsync_AcceptsTrustedAliasesOnTheSameMySqlInstance()
    {
        var metadata = CreateMetadataReader(new WorkflowTopologyMetadata(true, true, true, true));
        var gate = CreateGate(CreateConfiguration(), metadata.Object);

        var result = await gate.ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "DA", true), CancellationToken.None);

        Assert.True(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.None, result.Failure);
        Assert.NotNull(result.Topology);
        Assert.Equal("trusted_wf_schema", result.Topology!.WorkflowSchema);
        Assert.Equal("trusted_da_schema", result.Topology.RadicacionSchema);
        metadata.Verify(reader => reader.ReadAsync(It.IsAny<string>(), It.IsAny<MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("other-server", 3306)]
    [InlineData("trusted-server", 3307)]
    public async Task ResolveAsync_RejectsDifferentTrustedEndpoint(string radicacionServer, uint radicacionPort)
    {
        var metadata = CreateMetadataReader(new WorkflowTopologyMetadata(true, true, true, true));
        var gate = CreateGate(
            CreateConfiguration(radicacionServer: radicacionServer, radicacionPort: radicacionPort),
            metadata.Object);

        var result = await gate.ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "DA", true), CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.DifferentMySqlInstance, result.Failure);
        metadata.Verify(reader => reader.ReadAsync(It.IsAny<string>(), It.IsAny<MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveAsync_RejectsNonMySqlEngineBeforeMetadataLookup()
    {
        var metadata = CreateMetadataReader(new WorkflowTopologyMetadata(true, true, true, true));
        var gate = CreateGate(CreateConfiguration(dbEngine: "sqlserver"), metadata.Object);

        var result = await gate.ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "DA", true), CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.UnsupportedEngine, result.Failure);
        metadata.Verify(reader => reader.ReadAsync(It.IsAny<string>(), It.IsAny<MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveAsync_RejectsMissingCrossSchemaPrivilege()
    {
        var metadata = CreateMetadataReader(new WorkflowTopologyMetadata(true, true, false, true));
        var gate = CreateGate(CreateConfiguration(), metadata.Object);

        var result = await gate.ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "DA", true), CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.CrossSchemaPrivilegeUnavailable, result.Failure);
    }

    [Fact]
    public async Task ResolveAsync_RejectsMissingD05Contract()
    {
        var metadata = CreateMetadataReader(new WorkflowTopologyMetadata(true, true, true, false));
        var gate = CreateGate(CreateConfiguration(), metadata.Object);

        var result = await gate.ResolveAsync(new TrustedWorkflowTopologyRequest("WF", "DA", true), CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal(WorkflowTopologyFailure.SchemaContractUnavailable, result.Failure);
    }

    private static Mock<IWorkflowTopologyMetadataReader> CreateMetadataReader(WorkflowTopologyMetadata metadata)
    {
        var reader = new Mock<IWorkflowTopologyMetadataReader>();
        reader.Setup(value => value.ReadAsync(
                It.IsAny<string>(),
                It.IsAny<MiApp.Models.Models.Workflow.Terminar.WorkflowAtomicTopology>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(metadata);
        return reader;
    }

    private static WorkflowAtomicTopologyGate CreateGate(
        IConfiguration configuration,
        IWorkflowTopologyMetadataReader metadataReader) =>
        new(configuration, metadataReader, new MySqlWorkflowDatabaseDialect());

    private static IConfiguration CreateConfiguration(
        string dbEngine = "mysql",
        string radicacionServer = "trusted-server",
        uint radicacionPort = 3306)
    {
        var values = new Dictionary<string, string?>
        {
            ["DbEngine"] = dbEngine,
            ["ConnectionStrings:MySqlConnection_WF"] = "Server=trusted-server;Port=3306;Database=trusted_wf_schema;User Id=workflow_user;Password=not-a-secret;",
            ["ConnectionStrings:MySqlConnection_DA"] = $"Server={radicacionServer};Port={radicacionPort};Database=trusted_da_schema;User Id=workflow_user;Password=not-a-secret;"
        };

        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }
}
