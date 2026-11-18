using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Email.Queue;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email.Queue;

internal static class NativeEmailApiChecks
{
    public static async Task RunAsync(string root, string testConnection, string snapshots, string reference,
        IConfiguration configuration, IRepositorioCorreo repository, IProcesadorMensajeCorreo worker,
        List<NativeEmailAttachmentChecks.Check> checks, Dictionary<string, object?> report, Func<Task<string>> prepareDifferent,
        Func<Task<string>> prepareWorkflow)
    {
        var apiRoot = Path.GetFullPath(Path.Combine(root, "..", "DocuArchi.Api"));
        var dll = Path.Combine(apiRoot, "bin/Debug/net10.0/DocuArchi.Api.dll");
        if (!File.Exists(dll)) throw new InvalidOperationException("API_BUILD_REQUIRED");
        using var reservation = new TcpListener(IPAddress.Loopback, 5022);
        int port;
        try { reservation.Start(); port = 5022; reservation.Stop(); }
        catch (SocketException)
        {
            using var alternate = new TcpListener(IPAddress.Loopback, 0); alternate.Start();
            port = ((IPEndPoint)alternate.LocalEndpoint).Port; alternate.Stop();
        }
        var runtime = Path.GetFullPath(Path.Combine(snapshots, "..", "api-runtime"));
        Directory.CreateDirectory(runtime);
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        const string issuer = "scrum246-native-isolated-fixture";
        var start = new ProcessStartInfo("dotnet") { WorkingDirectory = apiRoot, UseShellExecute = false,
            CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        start.ArgumentList.Add(dll); start.ArgumentList.Add("--urls"); start.ArgumentList.Add("http://localhost:" + port);
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
        start.Environment["DOTNET_ENVIRONMENT"] = "Production";
        start.Environment["ASPNETCORE_HTTPS_PORT"] = "";
        start.Environment["ASPNETCORE_HTTPS_PORTS"] = "";
        start.Environment["Jwt__Key"] = key;
        start.Environment["Jwt__Issuer"] = issuer;
        start.Environment["Jwt__Audience"] = issuer;
        start.Environment.Remove("DOCUARCHI_EMAIL_CONFIG_FILE");
        start.Environment["PermissionTest__Secret"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        start.Environment["DbEngine"] = "mysql";
        foreach (var alias in configuration.GetSection("ConnectionStrings").GetChildren().Select(c => c.Key).Where(k => k.StartsWith("mysqlconnection_", StringComparison.OrdinalIgnoreCase)))
            start.Environment["ConnectionStrings__" + alias] = testConnection;
        start.Environment["ConnectionStrings__mysqlconnection_native"] = testConnection;
        start.Environment["ConnectionStrings__OdbcServices"] = "";
        start.Environment["ConnectionStrings__OdbcServicesGestor"] = "";
        start.Environment["EmailDispatch__DefaultDbAlias"] = "native";
        start.Environment["EmailDispatch__AcceptedSourceDbAliases__0"] = "WF";
        start.Environment["EmailDispatch__EnableDispatchService"] = "true";
        start.Environment["EmailDispatch__Broker__UseAzureServiceBus"] = "false";
        start.Environment["EmailDispatch__Broker__ConnectionString"] = "";
        start.Environment["EmailDispatch__AzureAcs__ConnectionString"] = "";
        start.Environment["EmailDispatch__AzureAcs__AccessKey"] = "";
        start.Environment["EmailDispatch__Attachments__Enabled"] = "true";
        start.Environment["EmailDispatch__Attachments__StorageRoot"] = snapshots;
        start.Environment["EmailDispatch__Attachments__Scanner__Provider"] = "Disabled";
        start.Environment["DocumentProcessing__OcrWorker__Enabled"] = "false";
        start.Environment["DocumentProcessing__OfficeWorker__Enabled"] = "false";
        start.Environment["RuntimePaths__Root"] = runtime;
        foreach (var folder in new[] { "Temp", "Uploads", "Avatars", "Exports", "Logs" })
            start.Environment["StoragePaths__" + folder] = Path.Combine(runtime, folder);
        start.Environment["DataProtection__KeysPath"] = Path.Combine(runtime, "keys");
        start.Environment["RuntimePaths__DataProtectionKeys"] = Path.Combine(runtime, "keys");
        using var process = Process.Start(start) ?? throw new InvalidOperationException("API_START_FAILED");
        // Output is drained but never printed or included in public evidence.
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        report["ownedApiBaseUrl"] = "http://localhost:" + port;
        report["ownedApiAuthentication"] = "ephemeral_fixture_key_no_real_identity_or_login";
        report["ownedApiWorkersEnabled"] = false;
        try
        {
            using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) {
                BaseAddress = new Uri("http://localhost:" + port), Timeout = TimeSpan.FromSeconds(10) };
            var ready = false;
            var deadline = DateTime.UtcNow.AddSeconds(35);
            while (DateTime.UtcNow < deadline && !process.HasExited)
            {
                try { using var ping = await client.GetAsync("/"); ready = true; break; }
                catch (HttpRequestException) { await Task.Delay(250); }
            }
            Ensure(ready && !process.HasExited, "API_START_NOT_CONFIRMED");
            var operation = Guid.NewGuid().ToString("N");
            SolicitudEnvioCorreoDto Request(string? file, string suffix = "") => new() { CodigoProceso = "TEST", EntidadNegocio = "document", IdEntidadNegocio = "123",
                CorrelationId = "http-" + operation + suffix, IdempotencyKey = "http-" + operation + suffix, Subject = "Synthetic isolated API test",
                TextBody = "No external delivery", To = [new() { Email = "recipient@example.invalid" }], Adjuntos = file is null ? [] : [file] };
            using var unauthorized = await client.PostAsJsonAsync("/api/correo/enviar", Request(reference));
            Ensure(unauthorized.StatusCode == HttpStatusCode.Unauthorized, "EXPECTED_HTTP_401");
            checks.Add(new("owned_api_unauthenticated_request", "passed", "HTTP_401"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(key, issuer));
            using var empty = await client.PostAsJsonAsync("/api/correo/enviar", Request(null, "-empty"));
            Ensure(empty.StatusCode == HttpStatusCode.OK, "EMPTY_HTTP_REQUEST_FAILED");
            checks.Add(new("owned_api_without_attachments", "passed", "HTTP_200"));
            using var sent = await client.PostAsJsonAsync("/api/correo/enviar", Request(reference));
            report["ownedApiDispatchStatus"] = (int)sent.StatusCode;
            Ensure(sent.StatusCode == HttpStatusCode.OK, "EXPECTED_HTTP_200");
            var first = await sent.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>();
            Ensure(first?.success == true && first.data.IdEmailOutbox > 0, "HTTP_PERSISTENCE_NOT_CONFIRMED");
            checks.Add(new("owned_api_authenticated_attachment_dispatch", "passed", "HTTP_200"));
            using var replay = await client.PostAsJsonAsync("/api/correo/enviar", Request(reference));
            var repeated = await replay.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>();
            Ensure(replay.StatusCode == HttpStatusCode.OK && repeated?.success == true && repeated.data.FueIdempotente
                && repeated.data.IdEmailOutbox == first!.data.IdEmailOutbox, "HTTP_REPLAY_CHANGED_OPERATION");
            checks.Add(new("owned_api_idempotent_replay", "passed", "HTTP_200"));
            using var conflict = await client.PostAsJsonAsync("/api/correo/enviar", Request(await prepareDifferent()));
            Ensure(conflict.StatusCode == HttpStatusCode.Conflict, "CHANGED_ATTACHMENT_HTTP_NOT_CONFLICTED");
            checks.Add(new("owned_api_different_attachment_conflict", "passed", "HTTP_409"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(key, issuer, 10));
            using var forbidden = await client.PostAsJsonAsync("/api/correo/enviar", Request(reference, "-wrong-user"));
            Ensure(forbidden.StatusCode == HttpStatusCode.Forbidden, "WRONG_USER_REFERENCE_WAS_ACCEPTED");
            checks.Add(new("owned_api_wrong_user_reference_rejected", "passed", "HTTP_403"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(key, issuer));
            var stored = await repository.ObtenerOutboxPorIdAsync(checked((int)first!.data.IdEmailOutbox), "native");
            Ensure(stored.success && stored.data?.CantidadAdjuntos == 1, "HTTP_MANIFEST_NOT_STORED");
            var outcome = await worker.ProcesarAsync(new EmailQueueMessageV1 { IdEmailOutbox = first.data.IdEmailOutbox,
                MessageId = first.data.MessageId, CorrelationId = first.data.CorrelationId, ProveedorEnvio = first.data.ProveedorEnvio }, 1, "native", default);
            Ensure(outcome.Confirmar, "HTTP_EMAIL_NOT_PROCESSED");
            checks.Add(new("owned_api_to_native_repository_and_worker", "passed"));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(key, issuer, sourceAlias: "WFR"));
            using var unknownSource = await client.PostAsJsonAsync("/api/correo/enviar", Request(null, "-unconfigured-source"));
            Ensure(unknownSource.StatusCode == HttpStatusCode.BadRequest, "UNCONFIGURED_SOURCE_WAS_ACCEPTED");
            checks.Add(new("owned_api_unconfigured_source_rejected", "passed", "HTTP_400"));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(key, issuer, sourceAlias: "WF"));
            using var crossSource = await client.PostAsJsonAsync("/api/correo/enviar", Request(reference, "-cross-source"));
            Ensure(crossSource.StatusCode == HttpStatusCode.Forbidden, "CROSS_SOURCE_ATTACHMENT_WAS_ACCEPTED");
            checks.Add(new("owned_api_cross_source_attachment_rejected", "passed", "HTTP_403"));

            var workflowReference = await prepareWorkflow();
            using var workflowRequest = await client.PostAsJsonAsync("/api/correo/enviar", Request(workflowReference, "-wf"));
            Ensure(workflowRequest.StatusCode == HttpStatusCode.OK, "WORKFLOW_CENTRAL_DISPATCH_FAILED");
            var workflowResult = await workflowRequest.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>();
            Ensure(workflowResult?.success == true, "WORKFLOW_PERSISTENCE_NOT_CONFIRMED");
            var workflowStored = await repository.ObtenerOutboxPorIdAsync(checked((int)workflowResult!.data.IdEmailOutbox), "native");
            Ensure(workflowStored.success && workflowStored.data?.CantidadAdjuntos == 1, "WORKFLOW_MANIFEST_NOT_CENTRALIZED");
            var workflowOutcome = await worker.ProcesarAsync(new EmailQueueMessageV1 { IdEmailOutbox = workflowResult.data.IdEmailOutbox,
                MessageId = workflowResult.data.MessageId, CorrelationId = workflowResult.data.CorrelationId,
                ProveedorEnvio = workflowResult.data.ProveedorEnvio }, 1, "native", default);
            Ensure(workflowOutcome.Confirmar, "WORKFLOW_CENTRAL_WORKER_FAILED");
            checks.Add(new("owned_api_workflow_to_central_repository_and_worker", "passed", "HTTP_200"));
        }
        finally
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            using var stopped = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await process.WaitForExitAsync(stopped.Token);
            await Task.WhenAll(stdout, stderr);
            var diagnostics = (await stdout) + (await stderr);
            // Export only fixed diagnostic categories, never captured application output.
            report["ownedApiDiagnosticCategories"] = new[] { "OptionsValidationException", "UnauthorizedAccessException",
                "DirectoryNotFoundException", "AddressInUseException", "PermissionTest", "EmailAttachmentOptions",
                "EmailQueueOptions", "DllNotFoundException", "FileNotFoundException" }
                .Where(category => diagnostics.Contains(category, StringComparison.Ordinal)).ToArray();
            report["ownedApiExitCode"] = process.ExitCode;
            report["ownedApiStopped"] = process.HasExited;
        }
    }

    private static void Ensure(bool condition, string code) { if (!condition) throw new InvalidOperationException(code); }
    private static string Token(string key, string issuer, int user = 9, string sourceAlias = "native")
    {
        static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var header = Encode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var payload = Encode(JsonSerializer.SerializeToUtf8Bytes(new { iss = issuer, aud = issuer, sub = user.ToString(), uid = user.ToString(), usuarioid = user.ToString(),
            emp = "2", defaulalias = sourceAlias, login = "synthetic-fixture", exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds() }));
        var message = header + "." + payload;
        return message + "." + Encode(HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.ASCII.GetBytes(message)));
    }
}
