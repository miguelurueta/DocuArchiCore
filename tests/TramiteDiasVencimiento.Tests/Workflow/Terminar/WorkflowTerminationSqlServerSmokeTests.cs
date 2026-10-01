using Dapper;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationSqlServerSmokeTests
{
    [DockerRequiredFact]
    public async Task SqlServer2022ContainerAcceptsConnection()
    {
        await using var container = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();
        await container.StartAsync();
        await using var connection = new SqlConnection(container.GetConnectionString());
        await connection.OpenAsync();
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT 1;"));
    }
}
