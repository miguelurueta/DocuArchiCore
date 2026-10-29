using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Crypto;
using MiApp.Services.Service.DateHelper;

internal static class AuthenticationAudit
{
    public static async Task<int> RunAsync()
    {
        var reportPath = Path.GetFullPath(Environment.GetEnvironmentVariable("SCRUM245_AUTH_AUDIT_REPORT") ?? "scrum245-auth-audit.json");
        var stage = "configuration";
        string? errorCode = null;
        var findings = new List<object>();
        var startedAt = DateTime.UtcNow;
        try
        {
            if (Environment.GetEnvironmentVariable("SCRUM245_AUTH_AUDIT") != "1") throw new ArgumentException();
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root is not null && !File.Exists(Path.Combine(root.FullName, "DocuArchiCore.csproj"))) root = root.Parent;
            if (root is null) throw new ArgumentException();
            var api = Path.GetFullPath(Path.Combine(root.FullName, "../DocuArchi.Api"));
            var config = new ConfigurationBuilder().SetBasePath(api).AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Development.json", optional: true).AddEnvironmentVariables().Build();
            var factory = new DbConnectionFactoryImpl(config, "DA");
            stage = "module_lookup";
            using var directory = await factory.GetOpenConnectionAsync("DA");
            // Fixed SELECT only. Never retrieve or output a submitted password or user identity.
            var module = await directory.QuerySingleOrDefaultAsync<ModuleInfo>(
                "SELECT ID_MODULO AS Id, EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA AS Company, ESTADO_MODULO AS Active, TIPO_MODULO AS Type, defaultDbAlias AS Alias FROM gestor_modulos WHERE ID_MODULO = @id AND EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA = @company",
                new { id = 12, company = 2 }, commandTimeout: 10);
            if (module is null) { errorCode = "MODULE_NOT_FOUND"; return 1; }
            var knownAlias = factory.GetAvailableAliases().FirstOrDefault(x => string.Equals(x, module.Alias, StringComparison.OrdinalIgnoreCase));
            if (knownAlias is null) { errorCode = "MODULE_DATABASE_ALIAS_NOT_CONFIGURED"; return 1; }
            findings.Add(new { module = module.Id, company = module.Company, active = module.Active == 1,
                moduleType = module.Type is "GESTOR DOCUMENTAL" or "WORKFLOW DOCUMENTAL" or "DOCUARCHI CONTENEDOR" ? module.Type : "UNRECOGNIZED",
                databaseAlias = knownAlias });
            stage = "configured_database_inspection";
            var aliases = factory.GetAvailableAliases().Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (var alias in aliases)
            {
                try
                {
                    using var db = await factory.GetOpenConnectionAsync(alias);
                    var tables = (await db.QueryAsync<string>(
                        "SELECT table_name FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name IN ('remit_dest_interno','usuario_workflow','usuarios')", commandTimeout: 10)).ToArray();
                    findings.Add(new { alias, connected = true, relevantTables = tables, selectedForModule12 = string.Equals(alias, module.Alias, StringComparison.OrdinalIgnoreCase) });
                }
                catch (Exception) { findings.Add(new { alias, connected = false, diagnostic = "CONNECTION_OR_READ_FAILED" }); }
            }
            stage = "cipher_format_audit";
            using var selected = await factory.GetOpenConnectionAsync(module.Alias);
            if (Environment.GetEnvironmentVariable("SCRUM245_OUTBOX_AUDIT") == "1")
            {
                stage = "outbox_deployment_state_review";
                var states = (await selected.QueryAsync<OutboxStateCounts>(
                    "SELECT estado_envio AS State, COUNT(*) AS Total, SUM(CASE WHEN COALESCE(last_attempt_at, created_at) < UTC_TIMESTAMP() - INTERVAL 900 SECOND THEN 1 ELSE 0 END) AS Expired FROM ra_email_outbox WHERE estado = 1 GROUP BY estado_envio ORDER BY estado_envio", commandTimeout: 10)).ToArray();
                var legacyKeys = await selected.ExecuteScalarAsync<long>(
                    "SELECT COUNT(*) FROM ra_email_idempotencia WHERE idempotency_key NOT LIKE 'email:empresa:%'", commandTimeout: 10);
                findings.Add(new { alias = knownAlias, defaultExpirySeconds = 900, activeOutboxByState = states,
                    historicalUnscopedKeys = legacyKeys, historicalRecordsChanged = false,
                    policy = "Expired ENVIANDO is quarantined for reconciliation; it is never automatically republished. Review older EN_COLA/REINTENTO/PUBLICANDO before enabling recovery in an existing database." });
                stage = "completed";
                return 0;
            }
            var targets = (Environment.GetEnvironmentVariable("SCRUM245_AUTH_AUDIT_USERS") ?? "")
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().Take(4).ToArray();
            if (targets.Length != 0)
            {
                stage = "targeted_account_validation";
                var helper = new CryptoHelper();
                var repository = new MiApp.Services.Service.Usuario.RemitDestInternoR(new EntidadBuilder(),
                    new MiApp.Repository.DataAccess.DapperCrudEngine(factory));
                foreach (var login in targets)
                {
                    var rows = (await selected.QueryAsync<TargetSample>(
                        "SELECT Id_Remit_Dest_Int AS Id, Login_Usuario AS Login, Estado_Usuario AS StateCode, Pasw_Encript AS Cipher, Fecha_Limite_Acceso AS AccessUntil FROM remit_dest_interno WHERE LOWER(Login_Usuario) = LOWER(@login) LIMIT 5",
                        new { login }, commandTimeout: 10)).ToArray();
                    var actual = await repository.SolicitaEstructuraUserGestion(login, module.Alias);
                    var stored = actual.data;
                    var direct = stored is null ? null : rows.SingleOrDefault(x => x.Id == stored.Id_Remit_Dest_Int);
                    var automatic = stored is null ? null : await helper.DecryptAutoAsync(stored.Pasw_Encript, "1234567890!");
                    var exact = stored is null ? null : await helper.DecryptOldAsync(stored.Pasw_Encript);
                    var dates = new DateHelper();
                    var today = await dates.FormateaFechaFrameAsync(DateTime.Now);
                    var until = stored?.Fecha_Limite_Acceso is DateTime endDate ? await dates.FormateaFechabBsdAsync(endDate) : null;
                    var expired = until is null ? null : await dates.EsFechaMenorAsync(until.Item1, today.Item1);
                    findings.Add(new { requestedLogin = login, caseInsensitiveMatches = rows.Length,
                        repositorySuccess = actual.success, accountFound = stored is not null,
                        exactLoginCaseMatch = stored is not null && string.Equals(stored.Login_Usuario, login, StringComparison.Ordinal),
                        accountActive = stored?.Estado_Usuario == 1,
                        cipherPresentInRepositoryModel = !string.IsNullOrWhiteSpace(stored?.Pasw_Encript),
                        cipherPresentInDirectSql = !string.IsNullOrWhiteSpace(direct?.Cipher),
                        repositoryCipherMatchesDirectSql = stored is not null && direct is not null && stored.Pasw_Encript == direct.Cipher,
                        automaticDecryptSuccess = automatic?.Success == true, exactLegacyDecryptSuccess = exact?.Success == true,
                        accessDateExpired = direct?.AccessUntil is DateTime accessDate && accessDate.Date < DateTime.Now.Date,
                        repositoryAccessDate = stored?.Fecha_Limite_Acceso?.ToString("yyyy-MM-dd"),
                        directSqlAccessDate = direct?.AccessUntil?.ToString("yyyy-MM-dd"),
                        serverDate = today.Item1,
                        actualDateHelperRejects = expired?.Item1 == true,
                        actualDateHelperSucceeded = expired is null || expired.Item2 == "YES",
                        passwordSubmitted = false, valuesReported = false });
                    if (automatic is not null) { automatic.Value = null; automatic.Error = null; }
                    if (exact is not null) { exact.Value = null; exact.Error = null; }
                }
                stage = "completed";
                return 0;
            }
            var total = await selected.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM remit_dest_interno", commandTimeout: 10);
            var samples = (await selected.QueryAsync<CipherSample>(
                "SELECT Estado_Usuario AS StateCode, Pasw_Encript AS Cipher FROM remit_dest_interno ORDER BY Login_Usuario LIMIT 200", commandTimeout: 10)).ToArray();
            var crypto = new CryptoHelper();
            var cohorts = new List<object>();
            foreach (var group in samples.GroupBy(x => x.StateCode))
            {
                var empty = 0; var malformed = 0; var autoWorks = 0; var exactWorks = 0; var variantOnly = 0; var unsupported = 0;
                foreach (var sample in group)
                {
                    var cipher = sample.Cipher;
                    if (string.IsNullOrWhiteSpace(cipher)) { empty++; continue; }
                    if (cipher.Length > 4096) { unsupported++; continue; }
                    try { _ = Convert.FromBase64String(cipher); } catch (FormatException) { malformed++; continue; }
                    var automatic = await crypto.DecryptAutoAsync(cipher, "1234567890!");
                    if (automatic.Success) autoWorks++;
                    automatic.Value = null; automatic.Error = null;
                    var exact = await crypto.DecryptOldAsync(cipher);
                    if (exact.Success) exactWorks++;
                    var exactSuccess = exact.Success;
                    exact.Value = null; exact.Error = null;
                    if (!exactSuccess)
                    {
                        var variant = await crypto.DecryptOldTryVariantsAsync(cipher);
                        if (variant.Success) variantOnly++;
                        else if (!automatic.Success) unsupported++;
                        variant.Value = null; variant.Error = null;
                    }
                }
                cohorts.Add(new { stateCode = group.Key, sampledAccounts = group.Count(), emptyCipher = empty,
                    invalidBase64 = malformed, automaticDecryptSuccess = autoWorks, exactLegacyDecryptSuccess = exactWorks,
                    alternateLegacyVariantOnly = variantOnly, unsupportedCipher = unsupported });
            }
            findings.Add(new { alias = knownAlias, totalAccounts = total, sampleLimit = 200, sampledAccounts = samples.Length,
                completeTableCoverage = samples.Length == total, cohorts,
                userNamesReported = false, encryptedValuesReported = false, plaintextReported = false });
            stage = "completed";
        }
        catch (ArgumentException) { errorCode = "AUDIT_CONFIGURATION_INVALID"; }
        catch (Exception) { errorCode = "AUTH_AUDIT_READ_FAILED"; }
        finally
        {
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            var report = new { issue = "SCRUM-245", startedAt, finishedAt = DateTime.UtcNow, stage,
                success = errorCode is null, errorCode, readOnly = true, findings,
                limitation = "Read-only audit; targeted mode reports only explicitly supplied logins. No submitted-password comparison, authentication or account modification." };
            await File.WriteAllTextAsync(reportPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
        return errorCode is null ? 0 : 1;
    }
    private sealed class ModuleInfo
    {
        public int Id { get; set; }
        public int Company { get; set; }
        public int Active { get; set; }
        public string Type { get; set; } = "";
        public string Alias { get; set; } = "";
    }
    private sealed class CipherSample
    {
        public int? StateCode { get; set; }
        public string? Cipher { get; set; }
    }
    private sealed class TargetSample
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public int? StateCode { get; set; }
        public string? Cipher { get; set; }
        public DateTime? AccessUntil { get; set; }
    }
    private sealed class OutboxStateCounts
    {
        public string State { get; set; } = "";
        public long Total { get; set; }
        public long Expired { get; set; }
    }
}
