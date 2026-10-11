using System.Data;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteCycleContextMySqlIntegrationTests
{
    [DockerRequiredFact]
    public async Task Repository_FiltraCiclosRealesPorTipoTrdYTvd()
    {
        await using var container = new MySqlBuilder()
            .WithImage("mysql:8.0")
            .WithDatabase("docuarchi_test")
            .WithUsername("root")
            .WithPassword("root")
            .Build();
        await container.StartAsync();

        await using (var connection = new MySqlConnection(container.GetConnectionString()))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE ra_de_tipos_ciclos_archivo (
                    Id_tipos_ciclo_archivo INT NOT NULL PRIMARY KEY,
                    Nombre_Tipo_ciclo_archivo VARCHAR(100) NOT NULL,
                    estado_ciclo_archivo INT NOT NULL
                );
                INSERT INTO ra_de_tipos_ciclos_archivo VALUES
                    (4, 'Archivo de gestión TRD', 1),
                    (5, 'Archivo central TRD', 1),
                    (8, 'Archivo histórico TVD', 2);
                """;
            await command.ExecuteNonQueryAsync();
        }

        var repository = new InstrumentoArchivisticoCicloRepository(
            new DapperCrudEngine(new TestMySqlConnectionFactory(container.GetConnectionString())));

        var trd = await repository.ListCyclesAsync(1, "DA");
        var tvd = await repository.ListCyclesAsync(2, "DA");

        Assert.Equal([4, 5], trd.Select(x => x.IdCiclo).ToArray());
        Assert.Equal([8], tvd.Select(x => x.IdCiclo).ToArray());
        Assert.DoesNotContain(trd, x => x.IdCiclo == 8);
        Assert.DoesNotContain(tvd, x => x.IdCiclo is 4 or 5);
    }

    private sealed class TestMySqlConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public IDbConnection GetOpenConnection(string? dbAlias = null)
        {
            var connection = new MySqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public async Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null)
        {
            var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public string ProviderBsd() => "mysql";

        public IEnumerable<string> GetAvailableAliases() => ["da"];
    }
}
