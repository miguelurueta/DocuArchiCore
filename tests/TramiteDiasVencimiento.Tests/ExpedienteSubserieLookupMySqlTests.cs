using System.Data;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteSubserieLookupMySqlTests
{
    [DockerRequiredFact]
    public async Task Lookup_ResuelveNombreFisico_ConservaFiltros_YPermiteNull()
    {
        await using var container = new MySqlBuilder()
            .WithImage("mysql:8.0")
            .WithDatabase("scrum427_test")
            .WithUsername("root")
            .WithPassword("isolated-test-only")
            .Build();
        await container.StartAsync();

        await using var connection = new MySqlConnection(container.GetConnectionString());
        await connection.OpenAsync();
        foreach (var file in new[] { "schema.sql", "seed.sql" })
        {
            await using var command = connection.CreateCommand();
            command.CommandText = await File.ReadAllTextAsync(Path.Combine(
                AppContext.BaseDirectory, "Database", "ExpedienteSubserieLookup", file));
            await command.ExecuteNonQueryAsync();
        }

        // Verify that the fixture exposes the real spelling and rejects the old identifier.
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT NOMBRE_SUB_SERIE AS Name FROM subseries_documentales";
            var error = await Assert.ThrowsAsync<MySqlException>(() => command.ExecuteScalarAsync());
            Assert.Equal(1054, error.Number);
        }

        var factory = new TestConnectionFactory(container.GetConnectionString());
        var transactional = new Mock<IDapperCrudTransactionalEngine>(MockBehavior.Strict);
        var repository = new ExpedienteWriteRepository(
            new DapperCrudEngine(factory), transactional.Object, factory);
        Task<ExpedienteCreateLookup?> Lookup(int? subserie) =>
            repository.ResolveLookupAsync(1, 1, 1, 1, null, 1, 1, 1,
                subserie, null, 1, 1, "da", CancellationToken.None);

        var valid = await Lookup(1);
        Assert.NotNull(valid);
        Assert.Equal("Subserie valida", valid.SubSerie);
        Assert.Equal("Serie", valid.Serie);
        Assert.Equal("Autor", valid.Autor);

        var withoutSubserie = await Lookup(null);
        Assert.NotNull(withoutSubserie);
        Assert.Null(withoutSubserie.SubSerie);
        Assert.Equal(valid.Serie, withoutSubserie.Serie);

        // Wrong series, wrong instrument, inactive, non-public and nonexistent.
        foreach (var id in new[] { 2, 3, 4, 5, 99 })
            Assert.Null(await Lookup(id));

        transactional.VerifyNoOtherCalls();
    }

    private sealed class TestConnectionFactory(string connectionString) : IDbConnectionFactory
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
