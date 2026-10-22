using System.Data;
using Dapper;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteSubserieLookupMySqlTests
{
    [DockerRequiredFact]
    public async Task Create_PersisteDescripciones_Duplicados_Fallback_YEditRenombra()
    {
        await using var container = new MySqlBuilder().WithImage("mysql:8.0")
            .WithDatabase("scrum427_write").WithUsername("root")
            .WithPassword("isolated-test-only").Build();
        await container.StartAsync();
        await using var connection = new MySqlConnection(container.GetConnectionString());
        await connection.OpenAsync();
        await connection.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(
            AppContext.BaseDirectory, "Database", "ExpedienteSubserieLookup", "write-schema.sql")));
        var factory = new TestConnectionFactory(container.GetConnectionString());
        var engine = new DapperCrudEngine(factory);
        var repository = new ExpedienteWriteRepository(engine, engine, factory);
        var xmlRoot = Path.Combine(Path.GetTempPath(), "scrum427-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(xmlRoot);
        try
        {
            var lookup = new ExpedienteCreateLookup("Tipo", 0, "Unidad", null, "Org", "Area",
                null, "Gestion", "Serie", null, 1, xmlRoot, "Autor", "Entidad");
            var initializer = new ExpedienteIndiceXmlInitializer();
            var names = new[] { "prueba2", "prueba2", "", "   ", new string('a', 70) };
            var created = new List<ExpedienteWriteResult>();
            foreach (var name in names)
            {
                var command = new ExpedienteWriteCommand(1, 1, "test", "127.0.0.1", name,
                    null, 1, 1, 1, 1, null, 1, 1, 1, null, DateTime.Today, null, 0,
                    null, null, null, null, null, lookup, "Tema A", "Asunto B",
                    "Observacion C", "Solicitante D", "ID E");
                var result = await repository.CreateAsync(command, "da",
                    (value, ct) => initializer.InitializeAsync(value, lookup, ct),
                    initializer.CompensateAsync, CancellationToken.None);
                created.Add(result);
                var row = await connection.QuerySingleAsync(
                    "SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=@id",
                    new { id = result.IdExpediente });
                Assert.Equal(string.IsNullOrWhiteSpace(name) ? $"{DateTime.UtcNow:yy}{result.Consecutivo:D8}" : name,
                    (string)row.CODIGO_UNICO);
                Assert.Equal("Tema A", (string)row.TEMA_EXPEDIENTE);
                Assert.Equal("Asunto B", (string)row.ASUNTO_EXPEDIENTE);
                Assert.Equal("Observacion C", (string)row.OBSERVACION_EXPEDIENTE);
                Assert.Equal("Solicitante D", (string)row.NOMBRE_PERSONA_EXPEDIENTE);
                Assert.Equal("ID E", (string)row.IDENTIFICACION_PERSONA_EXPEDIENTE);
                Assert.True(File.Exists(Path.Combine(xmlRoot, "000000001", $"{result.IdExpediente:D9}.xml")));
            }
            Assert.NotEqual(created[0].IdExpediente, created[1].IdExpediente);
            Assert.Equal(created[0].CodigoUnico, created[1].CodigoUnico);
            Assert.Equal(5, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_log_expediente"));
            Assert.Equal(45, await connection.ExecuteScalarAsync<int>("SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo"));

            var version = await connection.ExecuteScalarAsync<DateTime>(
                "SELECT fecha_registro FROM expediente_archivo WHERE ID_EXPEDIENTE=@id", new { id = created[0].IdExpediente });
            var edit = new ExpedienteEditCommand(created[0].IdExpediente, 1, 1, "test", "127.0.0.1",
                "No copiar a descripciones", null, 1, 1, 1, 1, null, 1, 1, 1, null,
                DateTime.Today, null, 2, null, null, null, version, null, null, lookup,
                CodigoUnico: created[0].CodigoUnico);
            Assert.True((await repository.UpdateAsync(edit, "da", CancellationToken.None)).Updated);
            var unchanged = await connection.QuerySingleAsync(
                "SELECT CODIGO_UNICO, TEMA_EXPEDIENTE, ASUNTO_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=@id",
                new { id = created[0].IdExpediente });
            Assert.Equal("No copiar a descripciones", (string)unchanged.CODIGO_UNICO);
            Assert.Equal("Tema A", (string)unchanged.TEMA_EXPEDIENTE);
            Assert.Equal("Asunto B", (string)unchanged.ASUNTO_EXPEDIENTE);
            Assert.Equal(1, await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM ra_log_expediente WHERE desc_op='EDITA UNIDAD'"));
        }
        finally
        {
            Directory.Delete(xmlRoot, recursive: true);
        }
    }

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

    internal sealed class TestConnectionFactory(string connectionString) : IDbConnectionFactory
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
