extern alias DocuArchiApi;

using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.Services.Service.Workflow.Terminar;
using MySql.Data.MySqlClient;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

[AttributeUsage(AttributeTargets.Method)]
public sealed class Scrum488DockerTheoryAttribute : TheoryAttribute
{
    public Scrum488DockerTheoryAttribute()
    {
        if (Environment.GetEnvironmentVariable("RUN_SCRUM488_DOCKER") != "1")
            Skip = "Opt-in Docker requerido; una omision no acredita esta matriz.";
    }
}

// Datos y JWT sinteticos; API, autenticacion Bearer, servicios, repositorios y MySQL reales.
// Solo se desactivan trabajos de fondo ajenos al GET. No hay dobles de dominio ni de datos.
public sealed class RadicationCompletionPolicyDockerTests
{
    private const long RecordId = 50001;
    private const string PublicTask = "WORKFLOW_TASK_NOT_ACTIVE";
    private const string PublicManaged = "WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE";
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    [Scrum488DockerTheory]
    [InlineData("sin-vinculo", 409, PublicTask, "RADICATION_TASK_LINK_MISSING", null)]
    [InlineData("sin-vinculo-gestionado", 409, PublicTask, "RADICATION_TASK_LINK_MISSING", null)]
    [InlineData("lookup-vacio", 409, PublicTask, "WORKFLOW_TASK_LOOKUP_EMPTY", null)]
    [InlineData("lookup-ambiguo", 409, PublicTask, "WORKFLOW_TASK_LOOKUP_AMBIGUOUS", null)]
    [InlineData("identidad-ausente", 409, PublicTask, "WORKFLOW_IDENTITY_UNAVAILABLE", null)]
    [InlineData("identidad-invalida", 409, PublicTask, "WORKFLOW_IDENTITY_CONFIGURATION_INVALID", null)]
    [InlineData("relacion-radicador-invalida", 403, "RADICACION_COMPLETION_ACCESS_DENIED", "RADICATION_IDENTITY_RELATION_INVALID", null)]
    [InlineData("propietario-ajeno", 409, PublicTask, "WORKFLOW_TASK_OWNER_DENIED", null)]
    [InlineData("asignacion-inconsistente", 409, PublicTask, "WORKFLOW_TASK_OWNER_INCONSISTENT", null)]
    [InlineData("respuesta-requerida", 503, PublicManaged, "WORKFLOW_MANAGED_RESPONSE_REQUIRED", null)]
    [InlineData("respuesta-ambigua", 503, PublicManaged, "WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS", null)]
    [InlineData("respuesta-incompatible", 503, PublicManaged, "WORKFLOW_MANAGED_RESPONSE_MISMATCH", null)]
    [InlineData("respuesta-incompleta", 503, PublicManaged, "WORKFLOW_MANAGED_RESPONSE_INCOMPLETE", null)]
    [InlineData("aprobacion-pendiente", 503, PublicManaged, "WORKFLOW_MANAGED_APPROVAL_PENDING", null)]
    [InlineData("destino-invalido", 503, PublicManaged, "WORKFLOW_MANAGED_DESTINATION_INVALID", null)]
    [InlineData("lectura-proveedor", 404, "RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE", "WORKFLOW_RADICACION_PREPARATION_QUERY_FAILED", null)]
    [InlineData("manual-ruta", 200, null, null, "WorkflowConnectorSelection")]
    [InlineData("manual-flujo", 200, null, null, "WorkflowConnectorSelection")]
    [InlineData("gestionado", 200, null, null, "WorkflowManagedDestination")]
    [InlineData("cierre-directo", 200, null, null, "CloseRadication")]
    [InlineData("sin-token", 401, null, null, null)]
    [InlineData("identificador-invalido", 400, "RADICACION_COMPLETION_POLICY_NOT_CONFIGURED", "RADICATION_STATE_ID_INVALID", null)]
    [InlineData("bandera-apagada", 503, "RADICACION_COMPLETION_POLICY_DISABLED", "RADICATION_POLICY_FEATURE_DISABLED", null)]
    [InlineData("registro-ausente", 404, "RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE", "RADICATION_RECORD_NOT_FOUND", null)]
    public async Task ProductionDocker_ConservaContratoCausaYDatos(
        string caso, int expectedHttp, string? expectedPublic, string? expectedTechnical, string? expectedMode)
    {
        var root = Environment.GetEnvironmentVariable("SCRUM488_SOURCE_ROOT") ?? "/workspace/DocuArchiCore";
        var results = Environment.GetEnvironmentVariable("SCRUM488_RESULTS") ?? "/results/docker";
        Directory.CreateDirectory(Path.Combine(results, "cases"));
        var schema = "scrum488_" + Guid.NewGuid().ToString("N");
        var owner = Guid.NewGuid().ToString("N");
        var runtime = Path.Combine("/artifacts/runtime", schema);
        var result = new CaseResult { Case = caso, ExpectedHttp = expectedHttp, ExpectedPublicCode = expectedPublic, ExpectedTechnicalCode = expectedTechnical };
        var stage = "container-preconditions";
        DockerApi? factory = null;
        MySqlConnectionStringBuilder? admin = null;
        var schemaCreated = false;
        try
        {
            Assert.True(OperatingSystem.IsLinux() && File.Exists("/.dockerenv"));
            admin = new MySqlConnectionStringBuilder(Environment.GetEnvironmentVariable("SCRUM488_DOCKER_MYSQL"));
            Assert.Equal("mysql", admin.Server);
            Assert.Equal("scrum488_bootstrap", admin.Database);
            admin.Pooling = false;
            stage = "create-owned-schema";
            await using (var bootstrap = new MySqlConnection(admin.ConnectionString))
            {
                await bootstrap.OpenAsync();
                await bootstrap.ExecuteAsync($"CREATE DATABASE `{schema}` CHARACTER SET utf8mb4");
                schemaCreated = true;
            }
            var isolated = new MySqlConnectionStringBuilder(admin.ConnectionString) { Database = schema };
            await using var database = new MySqlConnection(isolated.ConnectionString);
            await database.OpenAsync();
            await database.ExecuteAsync("CREATE TABLE scrum488_owner (marker VARCHAR(32) PRIMARY KEY)");
            await database.ExecuteAsync("INSERT INTO scrum488_owner VALUES (@owner)", new { owner });
            stage = "seed-synthetic-fixture";
            foreach (var command in SchemaSql.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                await database.ExecuteAsync(command);
            await PrepareCase(database, caso);
            var before = await Snapshot(database);
            stage = "start-real-api-production";
            factory = new DockerApi(root, runtime, isolated.ConnectionString, caso == "bandera-apagada");
            factory.UseKestrel(0);
            using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
            var server = factory.Services.GetRequiredService<IServer>();
            client.BaseAddress = new Uri(server.Features.Get<IServerAddressesFeature>()!.Addresses.Single());
            result.Environment = factory.Services.GetRequiredService<IHostEnvironment>().EnvironmentName;
            Assert.Equal("Production", result.Environment);
            var token = factory.IssueSyntheticToken();
            if (caso != "sin-token") client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            stage = "serialized-http-contract";
            var id = caso == "identificador-invalido" ? 0 : caso == "registro-ausente" ? RecordId + 1 : RecordId;
            using var response = await client.GetAsync($"/api/radicacion/estados/{id}/politica-terminacion");
            result.ActualHttp = (int)response.StatusCode;
            var body = await response.Content.ReadAsStringAsync();
            // Observe the actual codes before assertions so failures retain individual diagnostics.
            if (!string.IsNullOrWhiteSpace(body))
            {
                using var observed = JsonDocument.Parse(body);
                if (expectedHttp != 200)
                {
                    result.PublicCode = observed.RootElement.TryGetProperty("errors", out var errors) && errors.GetArrayLength() > 0
                        ? errors[0].GetProperty("Code").GetString() : null;
                    result.UserMessage = errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0
                        ? errors[0].GetProperty("UserMessage").GetString() : null;
                    if (observed.RootElement.TryGetProperty("meta", out var meta) && meta.ValueKind == JsonValueKind.Object
                        && meta.TryGetProperty("Metadata", out var metadata) && metadata.ValueKind == JsonValueKind.Object)
                        result.TechnicalCode = metadata.GetProperty("TechnicalCode").GetString();
                }
            }
            Assert.Equal(expectedHttp, result.ActualHttp);
            if (expectedHttp != 401)
            {
                using var parsed = JsonDocument.Parse(body);
                var responseRoot = parsed.RootElement;
                var meta = responseRoot.GetProperty("meta");
                result.RequestId = meta.GetProperty("RequestId").GetString();
                Assert.False(string.IsNullOrWhiteSpace(result.RequestId));
                Assert.Contains(":", result.RequestId!);
                var log = factory.Log.Entries.LastOrDefault(x => Equals(x.GetValueOrDefault("RequestId"), result.RequestId));
                Assert.NotNull(log);
                Assert.Equal(meta.GetProperty("Status").GetString(), log!["MetaStatus"]);
                Assert.True(Convert.ToInt64(log["DurationMs"]) >= 0);
                if (expectedHttp == 200)
                {
                    Assert.True(responseRoot.GetProperty("success").GetBoolean());
                    var data = responseRoot.GetProperty("data");
                    result.Mode = data.GetProperty("Mode").GetString();
                    Assert.Equal(expectedMode, result.Mode);
                    if (caso is "manual-ruta" or "manual-flujo")
                    {
                        var workflow = data.GetProperty("Workflow");
                        Assert.Equal("123", workflow.GetProperty("TaskId").GetString());
                        Assert.Equal(90001, workflow.GetProperty("TokenVersion").GetInt64());
                        Assert.Equal("/api/workflow/tareas/123/transiciones", workflow.GetProperty("TransitionsPreviewUri").GetString());
                    }
                    if (caso == "gestionado")
                    {
                        var workflow = data.GetProperty("Workflow");
                        var preview = workflow.GetProperty("ManagedDestinationPreview");
                        var previewToken = preview.GetProperty("PreviewToken").GetString()!;
                        Assert.False(string.IsNullOrWhiteSpace(previewToken));
                        Assert.False(string.IsNullOrWhiteSpace(preview.GetProperty("DestinationLabel").GetString()));
                        var validator = factory.Services.GetRequiredService<IManagedDestinationPreviewTokenService>();
                        Assert.True(validator.Validate(previewToken).IsValid);
                        Assert.Equal(90001, workflow.GetProperty("TokenVersion").GetInt64());
                        result.ManagedTokenValidated = true;
                    }
                    if (caso == "cierre-directo")
                        Assert.Equal("/api/radicacion/estados/50001/cierre", data.GetProperty("NextAction").GetProperty("CommandUri").GetString());
                }
                else
                {
                    Assert.False(responseRoot.GetProperty("success").GetBoolean());
                    Assert.Equal(JsonValueKind.Null, responseRoot.GetProperty("data").ValueKind);
                    Assert.Equal(expectedPublic, result.PublicCode);
                    Assert.Equal(expectedTechnical, result.TechnicalCode);
                    Assert.Equal(ObtenerMensajeUsuarioEsperado(caso), result.UserMessage);
                    var metadata = meta.GetProperty("Metadata");
                    Assert.Equal(metadata.GetProperty("Stage").GetString(), log["Stage"]);
                    Assert.Equal(metadata.GetProperty("Operation").GetString(), log["Operation"]);
                    Assert.Equal(result.PublicCode, log["ErrorCode"]);
                    Assert.Contains(result.RequestId!, responseRoot.GetProperty("message").GetString());
                    var detail = metadata.GetProperty("TechnicalDetail").GetString()!;
                    Assert.Contains("(motivo:", detail);
                    foreach (var forbidden in new[] { "SELECT ", "MySqlException", "StackTrace", "Password=", schema, "/workspace/" })
                    {
                        Assert.DoesNotContain(forbidden, detail, StringComparison.OrdinalIgnoreCase);
                        Assert.DoesNotContain(forbidden, result.UserMessage!, StringComparison.OrdinalIgnoreCase);
                    }
                    if (caso == "lectura-proveedor") Assert.Contains("objeto requerido", detail);
                }
                Assert.DoesNotContain(token, body);
                result.LogCorrelated = true;
            }
            stage = "database-snapshot";
            var after = await Snapshot(database);
            result.BeforeDigest = before;
            result.AfterDigest = after;
            Assert.Equal(before, after);
            result.DatabaseUnchanged = true;
            result.Status = "passed";
        }
        catch (Exception error)
        {
            result.Failure = new { stage, type = error.GetType().Name, site = error.TargetSite?.DeclaringType?.Name + "." + error.TargetSite?.Name, parameter = (error as ArgumentException)?.ParamName };
            Assert.Fail($"SCRUM-488 Docker: {caso}; etapa={stage}; tipo={error.GetType().Name}. Consultar el resultado individual sanitizado.");
        }
        finally
        {
            if (factory is not null) { await factory.DisposeAsync(); result.HostDisposed = true; }
            if (Directory.Exists(runtime))
            {
                Assert.Equal("/artifacts/runtime", Path.GetDirectoryName(Path.GetFullPath(runtime)));
                Assert.Equal(schema, Path.GetFileName(runtime));
                Assert.False((File.GetAttributes(runtime) & FileAttributes.ReparsePoint) != 0);
                Directory.Delete(runtime, true);
            }
            result.RuntimeRemoved = !Directory.Exists(runtime);
            if (schemaCreated && admin is not null)
            {
                Assert.Matches("^scrum488_[a-f0-9]{32}$", schema);
                var isolated = new MySqlConnectionStringBuilder(admin.ConnectionString) { Database = schema };
                await using (var check = new MySqlConnection(isolated.ConnectionString))
                {
                    await check.OpenAsync();
                    Assert.Equal(owner, await check.ExecuteScalarAsync<string>("SELECT marker FROM scrum488_owner"));
                }
                await using var bootstrap = new MySqlConnection(admin.ConnectionString);
                await bootstrap.OpenAsync();
                await bootstrap.ExecuteAsync($"DROP DATABASE `{schema}`");
                result.SchemaRemoved = true;
            }
            result.CheckedAtUtc = DateTime.UtcNow;
            File.WriteAllText(Path.Combine(results, "cases", caso + ".json"), JsonSerializer.Serialize(result, Json));
        }
    }

    // Textos esperados del contrato de usuario, independientes de la implementación de la fábrica.
    internal static string ObtenerMensajeUsuarioEsperado(string caso) => caso switch
    {
        "sin-vinculo" or "sin-vinculo-gestionado" or "task-link" => "El radicado no tiene una tarea Workflow vinculada. Solicite revisar el vínculo antes de continuar.",
        "lookup-vacio" or "lookup-empty" => "No se encontró un estado de la tarea disponible para continuar. Actualice la lista y vuelva a consultar.",
        "lookup-ambiguo" or "lookup-ambiguous" => "Se encontraron varios estados disponibles para la misma tarea. Solicite revisar la asignación antes de continuar.",
        "identidad-ausente" => "No fue posible validar su vínculo de usuario con Workflow. Solicite revisar la configuración de acceso.",
        "identidad-invalida" => "La configuración de su usuario no permite autorizar esta tarea. Solicite revisar su relación con Workflow.",
        "relacion-radicador-invalida" or "identity-relation" => "Su usuario no tiene una relación válida con Radicación. Solicite revisar la configuración de acceso.",
        "propietario-ajeno" or "owner-wf" => "La tarea no está asignada a su usuario. Actualice la lista o consulte al responsable de la asignación.",
        "asignacion-inconsistente" => "La tarea tiene una asignación de usuario inconsistente. Solicite revisar la asignación antes de continuar.",
        "respuesta-requerida" or "response-required" => "No se encontró la respuesta requerida para continuar con este radicado. Complete la respuesta y vuelva a consultar.",
        "respuesta-ambigua" or "response-ambiguous" => "Se encontró más de una respuesta asociada al radicado. Solicite revisar cuál corresponde antes de continuar.",
        "respuesta-incompatible" => "La respuesta no corresponde al contexto de esta tarea. Solicite revisar sus vínculos antes de continuar.",
        "respuesta-incompleta" or "response-incomplete" => "La respuesta está incompleta. Revise que esté confirmada y tenga completos los datos requeridos antes de continuar.",
        "aprobacion-pendiente" or "approval" => "La respuesta tiene una aprobación pendiente. Una vez aprobada, vuelva a consultar para continuar.",
        "destino-invalido" or "destination" => "No se encontró un destino disponible para enviar la respuesta a gestión. Solicite revisar la asignación del responsable.",
        "lectura-proveedor" => "No fue posible consultar la información necesaria para continuar. Solicite a soporte revisar la configuración del sistema.",
        "identificador-invalido" or "invalid-id" => "No se identificó un radicado válido para consultar sus acciones. Seleccione nuevamente el documento.",
        "bandera-apagada" or "disabled" => "La consulta de acciones del radicado está deshabilitada. Consulte con el administrador si necesita continuar.",
        "registro-ausente" or "missing" => "El radicado solicitado no está disponible para esta consulta. Actualice la lista y seleccione nuevamente el radicado.",
        "claim" => "No fue posible validar la información de su sesión para esta consulta. Inicie sesión nuevamente.",
        "identity-missing" => "No fue posible validar su usuario para consultar este radicado. Solicite revisar la configuración de acceso.",
        "identity-failed" => "No fue posible consultar la configuración de su usuario. Intente nuevamente y, si el problema persiste, contacte a soporte.",
        "ambiguous" => "No fue posible identificar un único registro para este radicado. Solicite revisar el registro antes de continuar.",
        "failed" or "unknown" => "No fue posible leer los datos del radicado. Intente nuevamente y, si el problema persiste, contacte a soporte.",
        "timeout" => "La consulta tardó más de lo esperado. Vuelva a consultar y, si el problema persiste, contacte a soporte.",
        "inactive" => "Este radicado no está en un estado que permita continuar. Actualice la lista y revise su estado actual.",
        "owner-da" => "Este radicado no está disponible para su usuario. Actualice la lista o solicite una revisión de acceso.",
        "configuration" => "Falta la configuración necesaria para continuar con este radicado. Solicite revisar su tipo documental y plantilla.",
        "conflict" => "La configuración del radicado y su tipo documental no coincide. Solicite revisarla antes de continuar.",
        "unexpected" => "No fue posible consultar las acciones del radicado por un problema del sistema. Intente nuevamente.",
        _ => throw new ArgumentOutOfRangeException(nameof(caso))
    };

    private static async Task PrepareCase(MySqlConnection db, string caso)
    {
        var managed = caso.StartsWith("respuesta-") || caso is "sin-vinculo-gestionado" or "aprobacion-pendiente" or "destino-invalido" or "gestionado";
        if (managed) await db.ExecuteAsync("UPDATE tipo_doc_entrante SET requiere_respuesta=1");
        var sql = caso switch
        {
            "sin-vinculo" or "sin-vinculo-gestionado" => "UPDATE ra_rad_estados_modulo_radicacion SET id_tarea_workflow=0",
            "lookup-vacio" => "UPDATE estados_tarea_workflow SET FECHA_SELECCION=NULL",
            "lookup-ambiguo" => "INSERT INTO estados_tarea_workflow SELECT 90002,Inicio_Tareas_Workflow_id_Tarea,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,Id_Actividad,Id_Usuario,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,ESTADO_RECUPERACION_FLUJO_TRABAJO,ESTADO_ACTIVIDA_MODULO_RAD,ESTADO_PRIORIDAD,FECHA_SELECCION,FECHA_FIN,ESTADO_TAREA FROM estados_tarea_workflow",
            "identidad-ausente" => "DELETE FROM usuario_workflow",
            "identidad-invalida" => "UPDATE usuario_workflow SET Grupos_Workflow_Id_Grupo=0",
            "relacion-radicador-invalida" => "UPDATE remit_dest_interno SET Relacion_Id_Usuario_Radicacion=0",
            "propietario-ajeno" => "UPDATE estados_tarea_workflow SET Id_Usuario=12",
            "asignacion-inconsistente" => "UPDATE estados_tarea_workflow SET ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=12",
            "respuesta-requerida" => "DELETE FROM ra_respuesta_radicado",
            "respuesta-ambigua" => "INSERT INTO ra_respuesta_radicado SELECT 60002,RADICADO,ID_TAREA_WF,ID_RUTA_WF,ID_REMIT_DEST_INT,FECHA_RESPUETA,RADICADO_RESPUESTA,ID_IMAGEN_RESPUESTA,GABINETE_RESPUESTA,MEDIO_ENVIO,EMPRESA_ENVIO,GUIA_ENVIO,FECHA_ENVIO,ESTADO_RESPUESTA,ESTADO_APROBACION,FECHA_REGISTRO_APROBACION,ID_SOLICITUDES_APROBACION_RESP,ID_TIPO_DOC_RESPUESTA FROM ra_respuesta_radicado",
            "respuesta-incompatible" => "UPDATE ra_respuesta_radicado SET ID_TAREA_WF=999",
            "respuesta-incompleta" => "UPDATE ra_respuesta_radicado SET FECHA_RESPUETA=NULL",
            "aprobacion-pendiente" => "INSERT INTO ra_cd_solicitudes_aprobacion VALUES (70001,60001,NULL)",
            "destino-invalido" => "UPDATE remit_dest_interno SET Relacion_Workflow=0",
            "lectura-proveedor" => "RENAME TABLE ra_rad_estados_modulo_radicacion TO policy_source_unavailable",
            "manual-flujo" => "UPDATE estados_tarea_workflow SET ID_FLUJO_TRABAJO=7,ID_ACTIVIDAD_FLUJO_TRABAJO=8,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=11",
            "cierre-directo" => "UPDATE tipo_doc_entrante SET util_tipo_modulo_envio=3",
            _ => null
        };
        if (sql is not null) await db.ExecuteAsync(sql);
    }

    private static async Task<string> Snapshot(MySqlConnection db)
    {
        var tables = (await db.QueryAsync<string>("SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_NAME")).ToArray();
        var rows = new List<object>();
        foreach (var table in tables)
        {
            Assert.Matches("^[a-z0-9_]+$", table);
            rows.Add(new { table, data = (await db.QueryAsync($"SELECT * FROM `{table}` ORDER BY 1")).ToArray() });
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(rows)))).ToLowerInvariant();
    }

    private sealed class DockerApi(string root, string runtime, string connection, bool disabled) : WebApplicationFactory<DocuArchiApi::Program>
    {
        private readonly string key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        internal DockerLog Log { get; } = new();
        internal string IssueSyntheticToken()
        {
            var token = new JwtSecurityToken("SCRUM488.Docker", "SCRUM488.Docker",
                [new("usuarioid", "10"), new("defaulalias", "DA"), new("defaulaliaswf", "WF"), new("login", "SYNTHETIC")],
                DateTime.UtcNow.AddSeconds(-10), DateTime.UtcNow.AddMinutes(5),
                new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseContentRoot(Path.GetFullPath(Path.Combine(root, "../DocuArchi.Api"))).UseEnvironment(Environments.Production);
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_DA"] = connection,
                ["ConnectionStrings:MySqlConnection_WF"] = connection, ["ConnectionStrings:MySqlConnection_WFR"] = connection,
                ["Jwt:Key"] = key, ["Jwt:Issuer"] = "SCRUM488.Docker", ["Jwt:Audience"] = "SCRUM488.Docker",
                ["FeatureFlags:RADICACION_TERMINATION_POLICY"] = disabled ? "false" : "true",
                ["RuntimePaths:Root"] = runtime, ["StoragePaths:Logs"] = Path.Combine(runtime, "logs"),
                ["StoragePaths:Temp"] = Path.Combine(runtime, "temp"), ["DataProtection:KeysPath"] = Path.Combine(runtime, "keys"),
                ["EmailDispatch:Broker:UseAzureServiceBus"] = "false", ["EmailDispatch:EnableDispatchService"] = "false",
                ["DocumentProcessing:OcrWorker:Enabled"] = "false", ["DocumentProcessing:OfficeWorker:Enabled"] = "false",
                ["WorkflowTermination:ManagedDestinationPreviewToken:TimeToLive"] = "00:05:00",
                ["WorkflowTermination:ManagedDestinationPreviewToken:SharedKeyRingConfirmed"] = "true"
            }));
            builder.ConfigureLogging(logging => { logging.ClearProviders(); logging.AddProvider(Log); });
            builder.ConfigureTestServices(services =>
            {
                var jobs = new[] { "ServicioInicioRecuperacionTipologia", "StorageUploadCleanupHostedService", "OcrWorkerHostedService", "OfficeWorkerHostedService", "EmailDispatchWorkerHostedService", "EmailOutboxRecoveryWorker" };
                foreach (var descriptor in services.Where(x => x.ServiceType == typeof(IHostedService) && jobs.Contains(x.ImplementationType?.Name)).ToArray()) services.Remove(descriptor);
            });
        }
    }

    private sealed class DockerLog : ILoggerProvider
    {
        internal ConcurrentQueue<Dictionary<string, object?>> Entries { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Capture(categoryName, Entries);
        public void Dispose() { }
        private sealed class Capture(string category, ConcurrentQueue<Dictionary<string, object?>> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => category.EndsWith("RadicationCompletionPolicyController");
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> formatter)
            {
                if (IsEnabled(level) && state is IEnumerable<KeyValuePair<string, object?>> fields) entries.Enqueue(fields.ToDictionary(x => x.Key, x => x.Value));
            }
        }
    }

    private sealed class CaseResult
    {
        public string Case { get; init; } = "";
        public string Status { get; set; } = "failed";
        public int ExpectedHttp { get; init; }
        public int? ActualHttp { get; set; }
        public string? ExpectedPublicCode { get; init; }
        public string? ExpectedTechnicalCode { get; init; }
        public string? PublicCode { get; set; }
        public string? UserMessage { get; set; }
        public string? TechnicalCode { get; set; }
        public string? Mode { get; set; }
        public string? Environment { get; set; }
        public string? RequestId { get; set; }
        public string? BeforeDigest { get; set; }
        public string? AfterDigest { get; set; }
        public bool DatabaseUnchanged { get; set; }
        public bool LogCorrelated { get; set; }
        public bool ManagedTokenValidated { get; set; }
        public bool SchemaRemoved { get; set; }
        public bool HostDisposed { get; set; }
        public bool RuntimeRemoved { get; set; }
        public object? Failure { get; set; }
        public DateTime CheckedAtUtc { get; set; }
        public string DataOrigin => "Synthetic fixtures in an owned Docker schema; no business records copied";
        public string Authentication => "Synthetic signed JWT; real JwtBearer validation; no login E2E claim";
        public int DomainOrDataDoubles => 0;
    }

    private const string SchemaSql = """
        CREATE TABLE remit_dest_interno (id_Remit_Dest_Int INT PRIMARY KEY,Relacion_Id_Usuario_Radicacion INT,Relacion_Workflow INT);
        INSERT INTO remit_dest_interno VALUES (10,55,11);
        CREATE TABLE tipo_doc_entrante (id_Tipo_Doc_Entrante INT PRIMARY KEY,system_plantilla_radicado_id_plantilla INT,util_tipo_modulo_envio INT,requiere_respuesta INT);
        INSERT INTO tipo_doc_entrante VALUES (9,100,2,0);
        CREATE TABLE ra_rad_estados_modulo_radicacion (id_estado_radicado BIGINT PRIMARY KEY,id_usuario_radicado INT,system_plantilla_radicado_id_Plantilla INT,tipo_doc_entrante_id_Tipo_Doc_Entrante INT,estado INT,id_tarea_workflow BIGINT,consecutivo_radicado VARCHAR(64));
        INSERT INTO ra_rad_estados_modulo_radicacion VALUES (50001,55,100,9,0,123,'SCRUM488-SYNTHETIC');
        CREATE TABLE system_plantilla_radicado (id_Plantilla INT PRIMARY KEY,Nombre_Plantilla_Radicado VARCHAR(100));
        INSERT INTO system_plantilla_radicado VALUES (100,'scrum488_synthetic_template');
        CREATE TABLE usuario_workflow (idU_suario INT PRIMARY KEY,Relacion_Gestion INT,Grupos_Workflow_Id_Grupo INT,Grupos_Workflow_Rutas_Workflow_id_Ruta INT,Nombre_Usuario VARCHAR(100),ESTADO_USUARIO INT);
        INSERT INTO usuario_workflow VALUES (11,10,2,3,'Synthetic actor',1);
        CREATE TABLE rutas_workflow (ID_RUTA INT PRIMARY KEY,NOMBRE_RUTA VARCHAR(100));
        INSERT INTO rutas_workflow VALUES (3,'synthetic_route');
        CREATE TABLE listado_actividades_workflow (ID_ACTIVIDAD INT PRIMARY KEY,RUTAS_WORKFLOW_ID_RUTA INT,NOMBRE_ACTIVIDAD VARCHAR(100));
        INSERT INTO listado_actividades_workflow VALUES (4,3,'Synthetic source'),(5,3,'Synthetic destination');
        CREATE TABLE grupos_workflow (ID_GRUPO INT PRIMARY KEY,ID_ACTIVIDAD INT,Rutas_Workflow_id_Ruta INT);
        INSERT INTO grupos_workflow VALUES (2,5,3);
        CREATE TABLE inicio_tareas_workflow (id_Tarea BIGINT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,id_dat_ext INT);
        INSERT INTO inicio_tareas_workflow VALUES (123,3,1);
        CREATE TABLE estados_tarea_workflow (id_Estado BIGINT PRIMARY KEY,Inicio_Tareas_Workflow_id_Tarea BIGINT,Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INT,Id_Actividad INT,Id_Usuario INT,ID_FLUJO_TRABAJO INT,ID_ACTIVIDAD_FLUJO_TRABAJO INT,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO INT,ESTADO_RECUPERACION_FLUJO_TRABAJO INT,ESTADO_ACTIVIDA_MODULO_RAD INT,ESTADO_PRIORIDAD INT,FECHA_SELECCION DATETIME NULL,FECHA_FIN DATETIME NULL,ESTADO_TAREA INT);
        INSERT INTO estados_tarea_workflow VALUES (90001,123,3,4,11,0,0,0,0,1,0,'2026-01-01 00:00:00',NULL,0);
        CREATE TABLE ra_respuesta_radicado (ID_RESPUESTA_RADICADO BIGINT PRIMARY KEY,RADICADO VARCHAR(64),ID_TAREA_WF BIGINT,ID_RUTA_WF INT,ID_REMIT_DEST_INT INT,FECHA_RESPUETA DATETIME NULL,RADICADO_RESPUESTA VARCHAR(64),ID_IMAGEN_RESPUESTA BIGINT,GABINETE_RESPUESTA VARCHAR(100),MEDIO_ENVIO VARCHAR(32),EMPRESA_ENVIO VARCHAR(100),GUIA_ENVIO VARCHAR(100),FECHA_ENVIO DATETIME NULL,ESTADO_RESPUESTA INT,ESTADO_APROBACION INT NULL,FECHA_REGISTRO_APROBACION DATETIME NULL,ID_SOLICITUDES_APROBACION_RESP INT NULL,ID_TIPO_DOC_RESPUESTA INT);
        INSERT INTO ra_respuesta_radicado VALUES (60001,'SCRUM488-SYNTHETIC',123,3,10,'2026-01-01 00:00:00','SCRUM488-RESPONSE',1,'synthetic_cabinet','ELECTRONICO',NULL,NULL,NULL,2,NULL,NULL,NULL,3);
        CREATE TABLE ra_cd_solicitudes_aprobacion (ID_SOLICITUDES_APROBACION BIGINT PRIMARY KEY,Ra_Respuesta_Radicado_ID_RESPUESTA_RADICADO BIGINT,FECHA_REGISTRO_APROBACION DATETIME NULL);
        """;
}
