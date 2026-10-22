using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

/// <summary>Real MySQL/Dapper/repository/use case/HTTP. Identity, scope and retention use explicit isolated context doubles.</summary>
public sealed class CrearExpedienteDiagnosticMySqlTests
{
    [DockerRequiredFact]
    public async Task RealMysql57_CausePropagationAndAtomicRollbackThroughProductionHttp()
    {
        await using var container=new MySqlBuilder().WithImage("mysql:5.7").WithDatabase("scrum426_diagnostics")
            .WithUsername("root").WithPassword("isolated-test-only").Build();
        await container.StartAsync();
        await using var db=new MySqlConnection(container.GetConnectionString());await db.OpenAsync();
        foreach(var file in new[]{"schema.sql","seed.sql","write-schema.sql"})
            await db.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"Database","ExpedienteSubserieLookup",file)));
        var factory=new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(container.GetConnectionString());
        var engine=new DapperCrudEngine(factory);var repository=new ExpedienteWriteRepository(engine,engine,factory);
        var fixture=new CrearExpedienteDiagnosticFixture();var initializer=new ExpedienteIndiceXmlInitializer();
        var xmlRoot=Path.Combine(Path.GetTempPath(),"scrum426-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(xmlRoot);
        await db.ExecuteAsync("UPDATE ra_ruta_expediente SET RUTA=@path",new{path=xmlRoot});
        fixture.Xml.Setup(x=>x.InitializeAsync(It.IsAny<ExpedienteWriteResult>(),It.IsAny<ExpedienteCreateLookup>(),It.IsAny<CancellationToken>()))
            .Returns((ExpedienteWriteResult result,ExpedienteCreateLookup lookup,CancellationToken token)=>initializer.InitializeAsync(result,lookup,token));
        fixture.Xml.Setup(x=>x.CompensateAsync(It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .Returns((string path,CancellationToken token)=>initializer.CompensateAsync(path,token));
        var(app,client)=await CrearExpedienteDiagnosticHttpTests.StartHostAsync(fixture,repository);
        await using var lifetime=app;using var http=client;
        async Task<(long Rows,long Logs,long Sequence)> Snapshot()=>
            (await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM expediente_archivo"),
             await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ra_log_expediente"),
             await db.ExecuteScalarAsync<long>("SELECT CONSECUTIVO_EXPEDIENTE FROM ra_consecutivo_expediente_archivo"));
        async Task Failure(string scenario,string expectedOperation,string expectedCode)
        {
            var before=await Snapshot();using var response=await client.PostAsJsonAsync("/api/gestion-expedientes",CrearExpedienteDiagnosticFixture.Request());
            Assert.Equal(HttpStatusCode.InternalServerError,response.StatusCode);
            var text=await response.Content.ReadAsStringAsync();Assert.DoesNotContain(xmlRoot,text);Assert.DoesNotContain("isolated-test-only",text);
            using var json=JsonDocument.Parse(text);var root=json.RootElement;var metadata=root.GetProperty("meta").GetProperty("Metadata");
            Assert.Equal("EXPEDIENTE_CREATE_FAILED",root.GetProperty("message").GetString());
            Assert.Equal(expectedOperation,metadata.GetProperty("Operation").GetString());Assert.Equal(expectedCode,metadata.GetProperty("TechnicalCode").GetString());
            var after=await Snapshot();Assert.Equal(before,after);
            Assert.Empty(Directory.EnumerateFiles(xmlRoot,"*.xml",SearchOption.AllDirectories));
            var requestId=root.GetProperty("meta").GetProperty("RequestId").GetString();
            var entry=Assert.Single(fixture.Capture.Entries.Where(x=>Equals(x.Fields.GetValueOrDefault("RequestId"),requestId)));
            Assert.Null(entry.Exception);Assert.Equal(expectedCode,entry.Fields["TechnicalCode"]);
            CrearExpedienteDiagnosticHttpTests.SaveEvidence($"mysql57-{scenario}.json",new{scenario,transport="Production HTTP + MySQL 5.7 + Dapper + real repository/use case",
                context="isolated identity/scope/retention doubles",response=root.Clone(),before=new{before.Rows,before.Logs,before.Sequence},after=new{after.Rows,after.Logs,after.Sequence}});
        }
        try
        {
            await db.ExecuteAsync("ALTER TABLE ra_tipo_expediente CHANGE NOMBRE_TIPO_EXPEDIENTE UNAVAILABLE_NAME VARCHAR(100)");
            var lookupFailure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>repository.ResolveLookupAsync(1,1,1,1,null,1,1,1,null,null,1,1,"da",CancellationToken.None));
            Assert.Equal(1054,Assert.IsType<MySqlException>(lookupFailure.InnerException).Number);
            await Failure("lookup","resolve-lookup","EXPEDIENTE_LOOKUP_FAILED");
            await db.ExecuteAsync("ALTER TABLE ra_tipo_expediente CHANGE UNAVAILABLE_NAME NOMBRE_TIPO_EXPEDIENTE VARCHAR(100)");

            await db.ExecuteAsync("ALTER TABLE ra_consecutivo_expediente_archivo CHANGE CONSECUTIVO_EXPEDIENTE UNAVAILABLE_SEQUENCE INT NOT NULL");
            var sequenceFailure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>CrearExpedienteDiagnosticTests.Write(repository));
            Assert.Equal("read-sequence",sequenceFailure.Operation);Assert.Equal(1054,Assert.IsType<MySqlException>(sequenceFailure.InnerException).Number);
            await db.ExecuteAsync("ALTER TABLE ra_consecutivo_expediente_archivo CHANGE UNAVAILABLE_SEQUENCE CONSECUTIVO_EXPEDIENTE INT NOT NULL");

            await db.ExecuteAsync("ALTER TABLE expediente_archivo MODIFY CODIGO_UNICO VARCHAR(2) NOT NULL");
            await Failure("insert","insert-expediente","EXPEDIENTE_INSERT_FAILED");
            await db.ExecuteAsync("ALTER TABLE expediente_archivo MODIFY CODIGO_UNICO VARCHAR(70) NOT NULL");

            await db.ExecuteAsync("ALTER TABLE ra_log_expediente MODIFY MODULO_REGISTRO VARCHAR(1)");
            await Failure("audit","insert-audit","EXPEDIENTE_LOG_FAILED");
            await db.ExecuteAsync("ALTER TABLE ra_log_expediente MODIFY MODULO_REGISTRO VARCHAR(45)");

            // A file blocks creation of the XML disk directory in this disposable test directory only.
            var blocker=Path.Combine(xmlRoot,"000000001");await File.WriteAllTextAsync(blocker,"isolated fixture");
            await Failure("xml","initialize-xml","EXPEDIENTE_XML_FAILED");File.Delete(blocker);

            using var success=await client.PostAsJsonAsync("/api/gestion-expedientes",CrearExpedienteDiagnosticFixture.Request());
            Assert.Equal(HttpStatusCode.Created,success.StatusCode);var snapshot=await Snapshot();
            Assert.Equal((1L,1L,41L),snapshot);Assert.Single(Directory.EnumerateFiles(xmlRoot,"*.xml",SearchOption.AllDirectories));
            CrearExpedienteDiagnosticHttpTests.SaveEvidence("mysql57-success-after-failures.json",new{status=201,rows=snapshot.Rows,logs=snapshot.Logs,sequence=snapshot.Sequence,xmlFiles=1});
        }
        finally
        {
            await app.StopAsync();
            // Resolved absolute target was created by this test under the OS temporary directory.
            var resolved=Path.GetFullPath(xmlRoot);var tempRoot=Path.GetFullPath(Path.GetTempPath());
            Assert.StartsWith(tempRoot,resolved);Assert.StartsWith("scrum426-",Path.GetFileName(resolved));
            if(Directory.Exists(resolved))Directory.Delete(resolved,true);
        }
    }
}
