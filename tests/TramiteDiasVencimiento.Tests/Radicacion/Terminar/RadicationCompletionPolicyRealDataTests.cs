extern alias DocuArchiApi;

using System.Data;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dapper;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

[AttributeUsage(AttributeTargets.Method)]
public sealed class Scrum488RealDataFactAttribute : FactAttribute
{
    public Scrum488RealDataFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("RUN_SCRUM488_REAL_DATA") != "1")
            Skip = "Requiere opt-in de datos reales; omitido no acredita E2E.";
    }
}

// API completa sobre Kestrel, JWT/servicios/repositorios/proveedor reales. Ningún doble ni fixture/clon.
// Solo se retiran jobs de mantenimiento ajenos al GET, para impedir escrituras documentales al arrancar.
public sealed class RadicationCompletionPolicyRealDataTests
{
    private static readonly string Root = FindRoot();
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private const string Projection = "r.id_estado_radicado AS Id,COALESCE(r.id_tarea_workflow,0) AS TaskId,r.estado AS State,r.id_usuario_radicado AS Owner,r.system_plantilla_radicado_id_Plantilla AS Template,COALESCE(r.tipo_doc_entrante_id_Tipo_Doc_Entrante,0) AS DocumentType,COALESCE(t.system_plantilla_radicado_id_plantilla,0) AS DocumentTemplate,COALESCE(t.util_tipo_modulo_envio,0) AS Module,COALESCE(t.requiere_respuesta,0) AS RequiresResponse";
    private const string FromRecord = " FROM ra_rad_estados_modulo_radicacion r LEFT JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante ";
    private const string OperationalFilter = " AND UPPER(COALESCE(r.consecutivo_radicado,'')) NOT REGEXP '^(SCRUM|E2E|TEST|PRUEBA|FIXTURE)' ";
    private static string Digest(object value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value)))).ToLowerInvariant();

    [Scrum488RealDataFact]
    public async Task ProductionKestrel_DatosExistentes_ConsultaPoliticaYConservaEstado()
    {
        var report = new RealReport();
        var stage = "startup";
        var path = Path.Combine(Root, "Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/evidencias/live-real-data.json");
        await using var factory = new RealFactory();
        try
        {
            factory.UseKestrel(0);
            using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
            var server = factory.Services.GetRequiredService<Microsoft.AspNetCore.Hosting.Server.IServer>();
            var addresses = (Microsoft.AspNetCore.Hosting.Server.Features.IServerAddressesFeature)server.Features[typeof(Microsoft.AspNetCore.Hosting.Server.Features.IServerAddressesFeature)]!;
            client.BaseAddress = new Uri(addresses.Addresses.Single());
            report.HttpEndpoint = client.BaseAddress.ToString();
            client.Timeout = TimeSpan.FromSeconds(45);
            report.Environment = factory.Services.GetRequiredService<IHostEnvironment>().EnvironmentName;
            Assert.Equal("Production", report.Environment);
            Assert.NotEmpty(factory.DisabledJobs);
            report.DisabledJobs = factory.DisabledJobs;
            stage = "real-login";
            var credentials = Credentials();
            using var login = await client.PostAsJsonAsync("/api/accout/ValidaUserAplicacion", new { IdEmpresa = 2, IdModulo = 12, User = credentials.User, Password = credentials.Password });
            stage = "real-login-http-" + (int)login.StatusCode;
            var loginBody = await login.Content.ReadAsStringAsync();
            var markers = new[] { "módulo", "empresa", "validación", "usuario", "contraseña", "conexión", "alias", "2FA" }.Where(x => loginBody.Contains(x, StringComparison.OrdinalIgnoreCase)).ToArray();
            report.Login = new { http = (int)login.StatusCode, controlledMarkers = markers };
            Assert.Equal(200, (int)login.StatusCode);
            using var loginJson = JsonDocument.Parse(loginBody);
            var token = Property(Property(loginJson.RootElement, "data"), "token").GetString();
            Assert.False(string.IsNullOrWhiteSpace(token));
            var encoded = token!.Split('.')[1].Replace('-', '+').Replace('_', '/');
            encoded = encoded.PadRight((encoded.Length + 3) / 4 * 4, '=');
            using var claims = JsonDocument.Parse(Convert.FromBase64String(encoded));
            var user = int.Parse(Claim(claims.RootElement, "usuarioid") ?? Claim(claims.RootElement, "uid") ?? "0");
            var daAlias = Claim(claims.RootElement, "defaulalias")!;
            var wfAlias = Claim(claims.RootElement, "defaulaliaswf")!;
            Assert.True(user > 0 && !string.IsNullOrWhiteSpace(daAlias) && !string.IsNullOrWhiteSpace(wfAlias));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var connections = factory.Services.GetRequiredService<IDbConnectionFactory>();
            using var da = await connections.GetOpenConnectionAsync(daAlias);
            using var wf = await connections.GetOpenConnectionAsync(wfAlias);
            stage = "read-only-discovery";
            var identities = (await da.QueryAsync<int>("SELECT Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE id_Remit_Dest_Int=@user LIMIT 2", new { user }, commandTimeout: 20)).ToArray();
            Assert.Single(identities);
            var radicator = identities[0]; Assert.True(radicator > 0);
            var selected = new Dictionary<long, ProbeRecord>();
            var predicates = new[] {
                "r.estado=0 AND t.util_tipo_modulo_envio=2 AND COALESCE(t.requiere_respuesta,0)<>1 AND COALESCE(r.id_tarea_workflow,0)<=0",
                "r.estado=0 AND t.util_tipo_modulo_envio=2 AND COALESCE(t.requiere_respuesta,0)<>1 AND r.id_tarea_workflow>0",
                "r.estado=0 AND t.util_tipo_modulo_envio=2 AND t.requiere_respuesta=1 AND r.id_tarea_workflow>0",
                "r.estado=0 AND t.util_tipo_modulo_envio=3",
                "r.estado<>0"
            };
            foreach (var predicate in predicates)
            {
                var matching = await da.ExecuteScalarAsync<long>("SELECT COUNT(*)" + FromRecord + " WHERE r.id_usuario_radicado=@radicator AND r.id_estado_radicado NOT IN (271,1070,1071)" + OperationalFilter + " AND (" + predicate + ")", new { radicator }, commandTimeout: 20);
                report.Discovery.Add(new { category = report.Discovery.Count + 1, matches = matching });
                var rows = await da.QueryAsync<ProbeRecord>("SELECT " + Projection + FromRecord + " WHERE r.id_usuario_radicado=@radicator AND r.id_estado_radicado NOT IN (271,1070,1071)" + OperationalFilter + " AND (" + predicate + ") ORDER BY r.id_estado_radicado DESC LIMIT 3", new { radicator }, commandTimeout: 20);
                foreach (var row in rows) selected.TryAdd(row.Id, row);
            }
            Assert.NotEmpty(selected);
            var foreign = await da.QueryFirstOrDefaultAsync<ProbeRecord>("SELECT " + Projection + FromRecord + " WHERE r.id_usuario_radicado<>@radicator AND r.id_estado_radicado NOT IN (271,1070,1071)" + OperationalFilter + " ORDER BY r.id_estado_radicado DESC LIMIT 1", new { radicator }, commandTimeout: 20);
            if (foreign is not null) selected.TryAdd(foreign.Id, foreign);
            var wfIdentity = (await wf.QueryAsync<IdentityRow>("SELECT idU_suario AS UserId,Grupos_Workflow_Id_Grupo AS GroupId,Grupos_Workflow_Rutas_Workflow_id_Ruta AS RouteId FROM usuario_workflow WHERE Relacion_Gestion=@user LIMIT 2", new { user }, commandTimeout: 20)).ToArray();

            foreach (var record in selected.Values)
            {
                stage = "record-" + (report.Scenarios.Count + 1);
                var before = await Snapshot(da, wf, record);
                var expected = await Expected(da, wf, record, radicator, wfIdentity);
                using var response = await client.GetAsync($"/api/radicacion/estados/{record.Id}/politica-terminacion");
                var body = await response.Content.ReadAsStringAsync();
                using var parsed = JsonDocument.Parse(body);
                var root = parsed.RootElement;
                var meta = Property(root, "meta");
                var requestId = Property(meta, "RequestId").GetString()!;
                Assert.False(string.IsNullOrWhiteSpace(requestId));
                var http = (int)response.StatusCode;
                Assert.NotEqual(500, http);
                if (expected.Status != 0) Assert.Equal(expected.Status, http);
                string? technical = null, publicCode = null, mode = null;
                if (http == 200)
                {
                    Assert.True(Property(root, "success").GetBoolean());
                    var data = Property(root, "data"); mode = Property(data, "Mode").GetString();
                    Assert.Equal(record.Module == 3 ? "CloseRadication" : record.RequiresResponse == 1 ? "WorkflowManagedDestination" : "WorkflowConnectorSelection", mode);
                    if (record.Module == 2)
                    {
                        var workflow = Property(data, "Workflow");
                        Assert.Equal(record.TaskId.ToString(), Property(workflow, "TaskId").GetString());
                        Assert.True(Property(workflow, "TokenVersion").GetInt64() > 0);
                        if (record.RequiresResponse != 1)
                            Assert.Equal($"/api/workflow/tareas/{record.TaskId}/transiciones", Property(workflow, "TransitionsPreviewUri").GetString());
                        else
                        {
                            var preview = Property(workflow, "ManagedDestinationPreview");
                            Assert.False(string.IsNullOrWhiteSpace(Property(preview, "PreviewToken").GetString()));
                            Assert.False(string.IsNullOrWhiteSpace(Property(preview, "DestinationLabel").GetString()));
                        }
                    }
                }
                else
                {
                    Assert.False(Property(root, "success").GetBoolean());
                    var error = Property(root, "errors")[0];
                    publicCode = Property(error, "Code").GetString();
                    var descriptor = RadicationCompletionPolicyErrorCatalog.Get(publicCode!);
                    Assert.Equal(descriptor.HttpStatus, http);
                    Assert.Equal(descriptor.TechnicalMessage, Property(error, "Message").GetString());
                    var userMessage = Property(error, "UserMessage").GetString();
                    Assert.False(string.IsNullOrWhiteSpace(userMessage));
                    Assert.Contains(requestId, Property(root, "message").GetString());
                    var metadata = Property(meta, "Metadata");
                    technical = Property(metadata, "TechnicalCode").GetString();
                    if (technical == "RADICATION_RECORD_NOT_ACTIVE")
                        Assert.Equal(RadicationCompletionPolicyDockerTests.ObtenerMensajeUsuarioEsperado("inactive"), userMessage);
                    if (technical == "RADICATION_RECORD_OWNER_DENIED")
                        Assert.Equal(RadicationCompletionPolicyDockerTests.ObtenerMensajeUsuarioEsperado("owner-da"), userMessage);
                    if (expected.TechnicalCode is not null) Assert.Equal(expected.TechnicalCode, technical);
                    var detail = Property(metadata, "TechnicalDetail").GetString()!;
                    Assert.Contains("(motivo:", detail); Assert.InRange(detail.Length, 20, 512);
                    Assert.DoesNotContain(credentials.Password, body); Assert.DoesNotContain(token, body);
                    foreach (var forbidden in new[] { "MySqlException", "StackTrace", "SELECT ", "Password=", "C:\\" }) Assert.DoesNotContain(forbidden, detail);
                }
                var after = await Snapshot(da, wf, record);
                Assert.Equal(before, after);
                var entry = factory.Log.Entries.LastOrDefault(x => x.Category.EndsWith("RadicationCompletionPolicyController") && Equals(x.Fields.GetValueOrDefault("RequestId"), requestId));
                Assert.NotNull(entry);
                foreach (var field in new[] { "Stage", "Operation", "MetaStatus", "DurationMs", "UsuarioId" }) Assert.True(entry!.Fields.ContainsKey(field));
                Assert.Equal(user, entry!.Fields["UsuarioId"]);
                Assert.Equal(Property(meta, "Status").GetString(), entry.Fields["MetaStatus"]);
                Assert.True(Convert.ToInt64(entry.Fields["DurationMs"]) >= 0);
                if (publicCode is not null)
                {
                    Assert.Equal(publicCode, entry.Fields["ErrorCode"]);
                    var metadata = Property(meta, "Metadata");
                    Assert.Equal(Property(metadata, "Stage").GetString(), entry.Fields["Stage"]);
                    Assert.Equal(Property(metadata, "Operation").GetString(), entry.Fields["Operation"]);
                }
                Assert.DoesNotContain(token, entry.Message); Assert.DoesNotContain(credentials.Password, entry.Message);
                report.Scenarios.Add(new { recordReference = Digest(record.Id)[..16], module = record.Module, requiresResponse = record.RequiresResponse == 1, http, publicCode, technicalCode = technical, mode, requestId, realHostIdHasColon = requestId.Contains(':'), unchangedObservedFields = true, beforeDigest = before, afterDigest = after, correlated = true, oracle = expected.Oracle });
                Save(path, report);
            }

            stage = "boundary-controls";
            var firstId = selected.Keys.First();
            client.DefaultRequestHeaders.Authorization = null;
            using (var anonymous = await client.GetAsync($"/api/radicacion/estados/{firstId}/politica-terminacion")) Assert.Equal(401, (int)anonymous.StatusCode);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using (var invalid = await client.GetAsync("/api/radicacion/estados/0/politica-terminacion")) Assert.Equal(400, (int)invalid.StatusCode);
            var absentId = await da.ExecuteScalarAsync<long>("SELECT COALESCE(MAX(id_estado_radicado),0)+1 FROM ra_rad_estados_modulo_radicacion", commandTimeout: 20);
            while (absentId is 271 or 1070 or 1071) absentId++;
            using (var absent = await client.GetAsync($"/api/radicacion/estados/{absentId}/politica-terminacion"))
            {
                Assert.Equal(404, (int)absent.StatusCode);
                using var body = JsonDocument.Parse(await absent.Content.ReadAsStringAsync());
                Assert.Equal("RADICATION_RECORD_NOT_FOUND", Property(Property(Property(body.RootElement, "meta"), "Metadata"), "TechnicalCode").GetString());
            }
            var configuration = factory.Services.GetRequiredService<IConfiguration>();
            configuration["FeatureFlags:RADICACION_TERMINATION_POLICY"] = "false";
            try { using var disabled = await client.GetAsync($"/api/radicacion/estados/{firstId}/politica-terminacion"); Assert.Equal(503, (int)disabled.StatusCode); }
            finally { configuration["FeatureFlags:RADICACION_TERMINATION_POLICY"] = "true"; }
            report.BoundaryControls = new[] { "401 sin token", "400 ID inválido", "404 ID ausente confirmado por SQL", "503 bandera del host propio apagada en memoria" };
            report.ExecutionStatus = "passed";
            report.AcceptanceStatus = "partial_actual_data_only";
            report.Pending = new[] { "Matriz final de cobertura por condiciones realmente observadas; no atribuir escenarios ausentes.", "No se provocan fallos de proveedor ni se alteran identidades/respuestas/aprobaciones en bases reales." };
        }
        catch (Exception exception)
        {
            report.ExecutionStatus = "failed"; report.Failure = new { stage, type = exception.GetType().Name };
            throw new InvalidOperationException("SCRUM488_REAL_DATA_FAILED stage=" + stage + "; type=" + exception.GetType().Name);
        }
        finally
        {
            await factory.DisposeAsync();
            report.StartupErrors = factory.Exceptions.Errors.ToArray();
            report.OwnHostDisposed = true;
            var owned = Path.GetFullPath(factory.Runtime);
            var expectedParent = Path.GetFullPath(Path.Combine(Root, ".tmp"));
            if (!string.Equals(Path.GetDirectoryName(owned), expectedParent, StringComparison.OrdinalIgnoreCase)
                || !System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(owned), "^scrum488-real-[0-9a-f]{32}$"))
                throw new InvalidOperationException("OWN_RUNTIME_SCOPE_INVALID");
            if (Directory.Exists(owned))
            {
                if ((File.GetAttributes(owned) & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException("OWN_RUNTIME_LINK_REJECTED");
                Directory.Delete(owned, recursive: true);
            }
            report.OwnRuntimeRemoved = true;
            Save(path, report);
        }
    }

    private static async Task<(int Status, string? TechnicalCode, string Oracle)> Expected(IDbConnection da, IDbConnection wf, ProbeRecord row, int radicator, IdentityRow[] identity)
    {
        if (row.Owner != radicator) return (403, "RADICATION_RECORD_OWNER_DENIED", "SQL propietario DA distinto");
        if (row.State != 0) return (404, "RADICATION_RECORD_NOT_ACTIVE", "SQL estado DA no seleccionable");
        if (row.Template <= 0 || row.DocumentType <= 0 || row.DocumentTemplate <= 0) return (400, "RADICATION_POLICY_CONFIGURATION_INVALID", "SQL configuración requerida incompleta");
        if (row.Template != row.DocumentTemplate) return (409, "RADICATION_POLICY_CONFIGURATION_INVALID", "SQL plantillas incompatibles");
        if (row.Module == 3) return (200, null, "SQL módulo 3 configurado");
        if (row.Module != 2) return (400, "RADICATION_POLICY_CONFIGURATION_INVALID", "SQL módulo no soportado");
        if (row.TaskId <= 0) return (409, "RADICATION_TASK_LINK_MISSING", "SQL vínculo Workflow no positivo");
        var rejected = row.RequiresResponse == 1 ? 503 : 409;
        if (identity.Length == 0) return (rejected, "WORKFLOW_IDENTITY_UNAVAILABLE", "SQL identidad Workflow ausente");
        if (identity.Length != 1 || identity[0].GroupId <= 0 || identity[0].RouteId <= 0) return (rejected, "WORKFLOW_IDENTITY_CONFIGURATION_INVALID", "SQL identidad Workflow no utilizable");
        var manual = row.RequiresResponse != 1;
        var tasks = (await wf.QueryAsync<TaskRow>("SELECT etw.id_Estado AS StateId,COALESCE(etw.Id_Usuario,0) AS UserId,COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,0) AS FlowUserId FROM estados_tarea_workflow etw INNER JOIN rutas_workflow rw ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta INNER JOIN listado_actividades_workflow law ON law.ID_ACTIVIDAD=etw.Id_Actividad AND law.RUTAS_WORKFLOW_ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta " + (manual ? "INNER JOIN inicio_tareas_workflow itw ON itw.id_Tarea=etw.Inicio_Tareas_Workflow_id_Tarea AND itw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta " : "") + "WHERE etw.Inicio_Tareas_Workflow_id_Tarea=@TaskId AND etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0 " + (manual ? "AND etw.FECHA_SELECCION IS NOT NULL " : "") + "ORDER BY etw.id_Estado DESC LIMIT 2", new { row.TaskId }, commandTimeout: 20)).ToArray();
        if (tasks.Length != 1) return (409, tasks.Length == 0 ? "WORKFLOW_TASK_LOOKUP_EMPTY" : "WORKFLOW_TASK_LOOKUP_AMBIGUOUS", "SQL lookup filtrado vacío/ambiguo");
        var task = tasks[0];
        if (task.FlowUserId > 0 && task.UserId > 0 && task.FlowUserId != task.UserId || task.FlowUserId <= 0 && task.UserId <= 0) return (rejected, "WORKFLOW_TASK_OWNER_INCONSISTENT", "SQL asignación efectiva inconsistente");
        if ((task.FlowUserId > 0 ? task.FlowUserId : task.UserId) != identity[0].UserId) return (rejected, "WORKFLOW_TASK_OWNER_DENIED", "SQL propietario efectivo distinto");
        var links = (await da.QueryAsync<long>("SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_tarea_workflow=@TaskId AND estado=0 LIMIT 2", new { row.TaskId }, commandTimeout: 20)).ToArray();
        if (links.Length != 1 || links[0] != row.Id) return (409, null, "SQL vínculo DA/WF ausente, ambiguo o incompatible");
        if (manual) return (200, null, "SQL identidad, tarea seleccionada, propietario y vínculo DA/WF válidos");
        return (0, null, "Lecturas previas válidas; comprobar decisión autoritativa real de vínculo/preparación sin simular respuesta");
    }

    private static async Task<string> Snapshot(IDbConnection da, IDbConnection wf, ProbeRecord record)
    {
        var current = await da.QueryAsync<ProbeRecord>("SELECT " + Projection + FromRecord + " WHERE r.id_estado_radicado=@Id", new { record.Id }, commandTimeout: 20);
        var tasks = record.TaskId <= 0 ? Array.Empty<object>() : (await wf.QueryAsync("SELECT id_Estado,Id_Usuario,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,ESTADO_TAREA,FECHA_SELECCION,FECHA_FIN FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=@TaskId ORDER BY id_Estado", new { record.TaskId }, commandTimeout: 20)).Cast<object>().ToArray();
        var responses = record.TaskId <= 0 ? Array.Empty<object>() : (await da.QueryAsync("SELECT ID_RESPUESTA_RADICADO,ID_TAREA_WF,ID_RUTA_WF,ID_REMIT_DEST_INT,FECHA_RESPUETA,ESTADO_RESPUESTA,ESTADO_APROBACION,FECHA_REGISTRO_APROBACION,ID_SOLICITUDES_APROBACION_RESP FROM ra_respuesta_radicado WHERE ID_TAREA_WF=@TaskId ORDER BY ID_RESPUESTA_RADICADO", new { record.TaskId }, commandTimeout: 20)).Cast<object>().ToArray();
        return Digest(new { records = current, tasks, responses });
    }

    private static JsonElement Property(JsonElement element, string name) => element.EnumerateObject().First(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;
    private static string? Claim(JsonElement claims, string name)
    {
        var value = claims.EnumerateObject().FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;
        return value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString() : null;
    }
    private static (string User, string Password) Credentials()
    {
        var values = File.ReadAllLines(Path.Combine(Root, "Tools/e2e-agent/.env")).Where(line => !line.TrimStart().StartsWith('#') && line.Contains('=')).Select(line => line.Split('=', 2)).ToDictionary(x => x[0].Trim(), x => x[1].Trim().Trim('"', '\''));
        return (Environment.GetEnvironmentVariable("E2E_USER") ?? values["E2E_USER"], Environment.GetEnvironmentVariable("E2E_PASSWORD") ?? values["E2E_PASSWORD"]);
    }
    private static void Save(string path, RealReport report) => File.WriteAllText(path, JsonSerializer.Serialize(report, Json) + Environment.NewLine);
    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "DocuArchiCore.csproj"))
                && File.Exists(Path.Combine(directory.FullName, "openspec/context/repo-catalog.json"))
                && (Directory.Exists(Path.Combine(directory.FullName, ".git")) || File.Exists(Path.Combine(directory.FullName, ".git")))) return directory.FullName;
        throw new InvalidOperationException("CORE_ROOT_UNAVAILABLE");
    }
    private sealed class ProbeRecord { public long Id { get; set; } public long TaskId { get; set; } public int State { get; set; } public int Owner { get; set; } public int Template { get; set; } public int DocumentType { get; set; } public int DocumentTemplate { get; set; } public int Module { get; set; } public int RequiresResponse { get; set; } }
    private sealed class IdentityRow { public int UserId { get; set; } public int GroupId { get; set; } public int RouteId { get; set; } }
    private sealed class TaskRow { public long StateId { get; set; } public int UserId { get; set; } public int FlowUserId { get; set; } }
    private sealed class RealReport
    {
        public string IssueKey { get; } = "SCRUM-488";
        public string ExecutedAtUtc { get; } = DateTime.UtcNow.ToString("o");
        public string ExecutionStatus { get; set; } = "running";
        public string AcceptanceStatus { get; set; } = "pending";
        public string Transport { get; } = "Kestrel real, sin dobles; JWT y SQL reales";
        public string Data { get; } = "Registros existentes; consultas SELECT; sin crear/clonar/actualizar filas ni ejecutar terminación";
        public string Authentication { get; } = "Login y validación JWT reales de la API; clave criptográfica efímera solo del host propio, sin modificar configuración de la aplicación existente";
        public string Environment { get; set; } = "";
        public List<string> DisabledJobs { get; set; } = [];
        public List<object> Scenarios { get; } = [];
        public List<object> Discovery { get; } = [];
        public string[] BoundaryControls { get; set; } = [];
        public string[] Pending { get; set; } = [];
        public object? Failure { get; set; }
        public object? Login { get; set; }
        public string? HttpEndpoint { get; set; }
        public object[] StartupErrors { get; set; } = [];
        public bool OwnHostDisposed { get; set; }
        public bool OwnRuntimeRemoved { get; set; }
    }
    private sealed class RealFactory : WebApplicationFactory<DocuArchiApi::Program>
    {
        internal Scrum488LogProvider Log { get; } = new();
        internal ExceptionProvider Exceptions { get; } = new();
        internal List<string> DisabledJobs { get; } = [];
        private readonly string runtime = Path.Combine(Root, ".tmp", "scrum488-real-" + Guid.NewGuid().ToString("N"));
        internal string Runtime => runtime;
        private readonly string signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Production);
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddJsonFile(Path.GetFullPath(Path.Combine(Root, "../DocuArchi.Api/appsettings.Development.json")), optional: false, reloadOnChange: false);
                // La API local mantiene las conexiones operativas en Core; mismo patrón existente de SCRUM-503.
                configuration.AddJsonFile(Path.Combine(Root, "appsettings.json"), optional: false, reloadOnChange: false);
                configuration.AddJsonFile(Path.Combine(Root, "appsettings.Development.json"), optional: false, reloadOnChange: false);
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DbEngine"] = "mysql", ["FeatureFlags:RADICACION_TERMINATION_POLICY"] = "true",
                    ["Jwt:Key"] = signingKey, ["Jwt:Issuer"] = "DocuArchi.SCRUM488.ReadOnlyProbe", ["Jwt:Audience"] = "DocuArchi.SCRUM488.ReadOnlyProbe",
                    ["RuntimePaths:Root"] = runtime, ["StoragePaths:Logs"] = Path.Combine(runtime, "logs"), ["StoragePaths:Temp"] = Path.Combine(runtime, "uploads"),
                    ["DataProtection:KeysPath"] = Path.Combine(runtime, "keys"), ["EmailDispatch:Broker:UseAzureServiceBus"] = "false",
                    ["EmailDispatch:EnableDispatchService"] = "false", ["DocumentProcessing:OcrWorker:Enabled"] = "false", ["DocumentProcessing:OfficeWorker:Enabled"] = "false"
                });
            });
            builder.ConfigureLogging(logging =>
            {
                logging.ClearProviders(); logging.AddProvider(Log); logging.AddProvider(Exceptions);
                logging.AddFilter<Scrum488LogProvider>((category, level) => level >= LogLevel.Information && (category?.EndsWith("RadicationCompletionPolicyController") == true || category?.EndsWith("WorkflowTerminationPolicyGateway") == true));
                logging.AddFilter<ExceptionProvider>((_, level) => level >= LogLevel.Error);
            });
            builder.ConfigureTestServices(services =>
            {
                var jobs = new[] { "StorageUploadCleanupHostedService", "OcrWorkerHostedService", "OfficeWorkerHostedService", "EmailDispatchWorkerHostedService", "EmailOutboxRecoveryWorker", "ServicioInicioRecuperacionTipologia" };
                foreach (var descriptor in services.Where(x => x.ServiceType == typeof(IHostedService) && jobs.Contains(x.ImplementationType?.Name)).ToArray())
                {
                    DisabledJobs.Add(descriptor.ImplementationType!.Name); services.Remove(descriptor);
                }
            });
        }
    }
    private sealed class ExceptionProvider : ILoggerProvider
    {
        internal System.Collections.Concurrent.ConcurrentQueue<object> Errors { get; } = new();
        public ILogger CreateLogger(string categoryName) => new ExceptionLogger(categoryName, Errors);
        public void Dispose() { }
        private sealed class ExceptionLogger(string category, System.Collections.Concurrent.ConcurrentQueue<object> errors) : ILogger
        {
            public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                for (var current = exception; current is not null; current = current.InnerException)
                    errors.Enqueue(new { category, type = current.GetType().Name, site = current.TargetSite?.DeclaringType?.Name + "." + current.TargetSite?.Name,
                        knownCategory = new[] { "Multiple constructors", "Unable to resolve service", "No service for type", "Access denied", "Timeout", "Connection", "certificate" }.FirstOrDefault(x => current.Message.Contains(x, StringComparison.OrdinalIgnoreCase)) });
            }
        }
    }
}
