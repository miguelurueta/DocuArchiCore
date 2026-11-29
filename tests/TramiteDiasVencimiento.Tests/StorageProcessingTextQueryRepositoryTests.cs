using Dapper;
using MySql.Data.MySqlClient;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.Office;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingTextQueryRepositoryTests
{
    [StorageProcessingMySqlFact]
    public async Task Candidatos_son_ultima_intencion_por_documento_y_no_cruzan_ambito_o_gabinete()
    {
        await using var db = await DispatchDb.Create();
        var first = await db.Admit(1);
        await db.Admit(2);
        var newer = await db.Intents.RegisterAsync(first.Identity, "newer", "extract", "p", db.Policy.ProfileVersion!, "v1", "{}", "newer");
        await db.Intents.RegisterAsync(new(new(db.Scope.Alias, "other-scope"), "G", 1), "other", "extract", "p", db.Policy.ProfileVersion!, "v1", "{}", "other");
        await db.Intents.RegisterAsync(new(db.Scope, "H", 1), "cabinet", "extract", "p", db.Policy.ProfileVersion!, "v1", "{}", "cabinet");
        var repository = Repositorio(db);
        var rows = await repository.ConsultarCandidatosAsync(db.Scope, "G", null, 201);
        Assert.Equal(2, rows.Count);
        Assert.Equal(newer.Id, Assert.Single(rows, row => row.DocumentId == 1).IntentId);
        Assert.All(rows, row => Assert.Equal(db.Scope.ScopeKey, row.ScopeKey));
        Assert.All(rows, row => Assert.Equal("G", row.Cabinet));
        Assert.Single(await repository.ConsultarCandidatosAsync(db.Scope, "G", 1, 201));
    }

    [StorageProcessingMySqlFact]
    public async Task Fragmentos_ocr_se_acotan_por_identidad_artefacto_y_comodines_literales()
    {
        await using var db = await DispatchDb.Create();
        var item = await db.Admit(1);
        var claim = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "query-owner", 60, 1))!;
        var file = (await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10))[0];
        var dispatch = await db.Repository.CreateAsync(claim, file, db.Parent(item, file), db.Child(file), null);
        await db.Execute("UPDATE ra_ocr_job SET status='ready' WHERE id=@id", new { id = dispatch.OcrJobId });
        using var connection = new MySqlConnection(db.Connection); await connection.OpenAsync();
        var artifact = await connection.ExecuteScalarAsync<long>("""
            INSERT INTO ra_ocr_artifact(ocr_job_id,artifact_type,artifact_path,created_at)
            VALUES(@job,'plain_text','fixture-only',UTC_TIMESTAMP()); SELECT LAST_INSERT_ID();
            """, new { job = dispatch.OcrJobId });
        foreach (var itemText in new[] { (Index: 0, Text: "factura 100%_literal ! confirmado"), (Index: 1, Text: "factura 100xxliteral sin coincidencia exacta") })
            await db.Execute("INSERT INTO ra_ocr_text_chunk(ocr_job_id,artifact_id,chunk_index,chunk_text,chunk_hash,page_number,created_at) VALUES(@job,@artifact,@index,@text,@hash,1,UTC_TIMESTAMP())",
                new { job = dispatch.OcrJobId, artifact, index = itemText.Index, text = itemText.Text, hash = new string('a', 64) });
        var repository = Repositorio(db);
        Assert.Equal("ocr", dispatch.ProcessorType);
        Assert.Equal(2, await repository.ContarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, dispatch.ProcessorType));
        Assert.Single(await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, dispatch.ProcessorType, "100%_literal !", 100));
        Assert.Equal(2, await repository.ContarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OCR"));
        var literal = await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OCR", "100%_literal !", 100);
        Assert.Contains("100%_literal !", Assert.Single(literal).Text);
        Assert.Matches("^[a-f0-9]{64}$", literal[0].ReferenceKey);
        Assert.Empty(await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OCR", "' OR 1=1", 100));
        var other = new StorageProcessingIdentity(new(db.Scope.Alias, "other-scope"), "G", 1);
        Assert.Empty(await repository.ConsultarFragmentosAsync(other, item.Row.Id, file.Id, artifact, "OCR", null, 100));
        Assert.Equal(0, await repository.ContarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact + 100, "OCR"));
        await db.Execute("UPDATE ra_ocr_job SET status='failed' WHERE id=@id", new { id = dispatch.OcrJobId });
        Assert.Empty(await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OCR", null, 100));
    }

    [StorageProcessingMySqlFact]
    public async Task Fragmentos_office_usan_tablas_y_referencias_comunes_sin_sheetname_opcional()
    {
        await using var db = await DispatchDb.Create();
        await db.Execute("INSERT INTO ra_office_engine_config(id,engine_key,provider,display_name,created_at) VALUES(1000,'query-test','OpenXml','query test',UTC_TIMESTAMP())");
        await db.Execute("INSERT INTO ra_office_profile_config(id,profile_key,engine_config_id,file_extensions,created_at) VALUES(1000,'query-test',1000,'docx',UTC_TIMESTAMP())");
        var item = await db.Admit(1);
        var claim = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "office-query", 60, 1))!;
        var file = (await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10))[0];
        var office = new OfficeJob
        {
            OperationId = "office-query", StableSourceId = "office-query", InputFilePath = "fixture-only",
            InputFileHash = file.FileHash, InputFileSizeBytes = file.SizeBytes, ProfileConfigId = 1000,
            Status = "ready", Provider = "OpenXml", CreatedAt = DateTime.UtcNow
        };
        var parent = db.Parent(item, file); parent.ProcessorType = "OFFICE";
        var dispatch = await db.Repository.CreateAsync(claim, file, parent, null, office);
        using var connection = new MySqlConnection(db.Connection); await connection.OpenAsync();
        var artifact = await connection.ExecuteScalarAsync<long>("""
            INSERT INTO ra_office_artifact(office_job_id,artifact_type,artifact_path,created_at)
            VALUES(@job,'plain_text','fixture-only',UTC_TIMESTAMP()); SELECT LAST_INSERT_ID();
            """, new { job = dispatch.OfficeJobId });
        await db.Execute("INSERT INTO ra_office_text_chunk(office_job_id,artifact_id,chunk_index,chunk_text,created_at) VALUES(@job,@artifact,0,'cuenta de cobro de prueba',UTC_TIMESTAMP())", new { job = dispatch.OfficeJobId, artifact });
        var repository = Repositorio(db);
        Assert.Equal("office", dispatch.ProcessorType);
        Assert.Equal(1, await repository.ContarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, dispatch.ProcessorType));
        Assert.Single(await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, dispatch.ProcessorType, "cuenta", 100));
        Assert.Equal(1, await repository.ContarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OFFICE"));
        var result = Assert.Single(await repository.ConsultarFragmentosAsync(item.Identity, item.Row.Id, file.Id, artifact, "OFFICE", "cuenta", 100));
        Assert.Equal("OFFICE", result.Processor);
        Assert.Null(result.PageNumber);
        Assert.Equal(file.LogicalFileId, result.LogicalFileId);
    }

    private static StorageProcessingTextQueryRepository Repositorio(DispatchDb db)
    {
        var factory = new AgentContext430Fixture.LocalFactory(new() { ["da"] = db.Connection });
        return new(db.Store, new DapperCrudEngine(factory));
    }
}
