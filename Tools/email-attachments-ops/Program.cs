using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MiApp.Services.Service.Email.Attachments;
using MySql.Data.MySqlClient;

// Default: read-only inventory. Explicit native-test mode creates/drops only its own isolated local database.
// Never print configuration text, connection strings, tokens or exception messages.
var result = new Dictionary<string, object?>();
try
{
    var configFiles = new List<string>();
    string? alias = null;
    var checkDatabase = false;
    var checkScanner = false;
    var runNativeTests = false;
    var checkAzure = false;
    var prepareLocalEmail = false;
    var sendLocalEmail = false;
    var inspectLocalEmail = false;
    var diagnoseLocalEmail = false;
    var prepareAcsDiagnostic = false;
    var sendAcsDiagnostic = false;
    var diagnoseAzureNetwork = false;
    var inspectAcsManagement = false;
    var correctAcsSender = false;
    var sendCorrectedAcs = false;
    var prepareCorrectedAcs = false;
    var prepareAttachment = false;
    var sendAttachment = false;
    var inspectAttachment = false;
    var planWorkerBroker = false;
    var runWorkerBroker = false;
    var sendLargeAttachment = false;
    var inspectLargeAttachment = false;
    var sendDecree = false;
    var inspectDecree = false;
    var httpE2e = false;
    for (var index = 0; index < args.Length; index++)
    {
        if (args[index] == "--config" && index + 1 < args.Length) configFiles.Add(Path.GetFullPath(args[++index]));
        else if (args[index] == "--alias" && index + 1 < args.Length) alias = args[++index];
        else if (args[index] == "--check-db") checkDatabase = true;
        else if (args[index] == "--check-scanner") checkScanner = true;
        else if (args[index] == "--check-azure") checkAzure = true;
        else if (args[index] == "--prepare-local-email-test") prepareLocalEmail = true;
        else if (args[index] == "--send-local-email-test") sendLocalEmail = true;
        else if (args[index] == "--inspect-local-email-test") inspectLocalEmail = true;
        else if (args[index] == "--diagnose-local-email-test") diagnoseLocalEmail = true;
        else if (args[index] == "--prepare-local-acs-diagnostic") prepareAcsDiagnostic = true;
        else if (args[index] == "--send-local-acs-diagnostic") sendAcsDiagnostic = true;
        else if (args[index] == "--diagnose-azure-network") diagnoseAzureNetwork = true;
        else if (args[index] == "--inspect-acs-management") inspectAcsManagement = true;
        else if (args[index] == "--correct-local-acs-sender") correctAcsSender = true;
        else if (args[index] == "--send-corrected-local-acs-test") sendCorrectedAcs = true;
        else if (args[index] == "--prepare-corrected-local-acs-test") prepareCorrectedAcs = true;
        else if (args[index] == "--prepare-local-attachment-test") prepareAttachment = true;
        else if (args[index] == "--send-local-attachment-test") sendAttachment = true;
        else if (args[index] == "--send-local-large-attachment-test") sendLargeAttachment = true;
        else if (args[index] == "--send-local-decreto-test") sendDecree = true;
        else if (args[index] == "--inspect-local-decreto-test") inspectDecree = true;
        else if (args[index] == "--run-local-http-e2e") httpE2e = true;
        else if (args[index] == "--inspect-local-large-attachment-test") inspectLargeAttachment = true;
        else if (args[index] == "--inspect-local-attachment-test") inspectAttachment = true;
        else if (args[index] == "--plan-worker-broker-tests") planWorkerBroker = true;
        else if (args[index] == "--run-worker-broker-tests") runWorkerBroker = true;
        else if (args[index] == "--run-isolated-native-tests") runNativeTests = true;
        else throw new ArgumentException();
    }
    if (configFiles.Count == 0) throw new ArgumentException();
    var builder = new ConfigurationBuilder();
    foreach (var path in configFiles) builder.AddJsonFile(path, optional: false, reloadOnChange: false);
    var config = builder.AddEnvironmentVariables().Build();
    if (httpE2e)
    {
        if (args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => a is not ("--config" or "--run-local-http-e2e"))) throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, true, diagnosticRun: true, correctedRun: true, attachmentRun: true, httpE2eRun: true);
    }
    if (inspectDecree)
    {
        if (args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => a is not ("--config" or "--inspect-local-decreto-test"))) throw new ArgumentException();
        return await AttachmentTrialInspection.RunAsync(config, decreeAttachment: true);
    }
    if (sendDecree)
    {
        if (args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => a is not ("--config" or "--send-local-decreto-test"))) throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, true, diagnosticRun: true, correctedRun: true, attachmentRun: true, decreeAttachmentRun: true);
    }
    if (inspectLargeAttachment)
    {
        if (args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => a is not ("--config" or "--inspect-local-large-attachment-test"))) throw new ArgumentException();
        return await AttachmentTrialInspection.RunAsync(config, largeAttachment: true);
    }
    if (sendLargeAttachment)
    {
        if (args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => a is not ("--config" or "--send-local-large-attachment-test"))) throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, true, diagnosticRun: true, correctedRun: true, attachmentRun: true, largeAttachmentRun: true);
    }
    if (planWorkerBroker || runWorkerBroker)
    {
        var allowed = new[] { "--config", "--plan-worker-broker-tests", "--run-worker-broker-tests" };
        if (planWorkerBroker && runWorkerBroker || args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).Any(a => !allowed.Contains(a))) throw new ArgumentException();
        return await Scrum246WorkerBrokerChecks.RunAsync(config, runWorkerBroker);
    }
    if (inspectAttachment)
    {
        if (prepareAttachment || sendAttachment || correctAcsSender || sendCorrectedAcs || prepareCorrectedAcs
            || inspectAcsManagement || diagnoseAzureNetwork || prepareAcsDiagnostic || sendAcsDiagnostic || diagnoseLocalEmail
            || inspectLocalEmail || prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await AttachmentTrialInspection.RunAsync(config);
    }
    if (prepareAttachment || sendAttachment)
    {
        if (prepareAttachment && sendAttachment || correctAcsSender || sendCorrectedAcs || prepareCorrectedAcs
            || inspectAcsManagement || diagnoseAzureNetwork || prepareAcsDiagnostic || sendAcsDiagnostic || diagnoseLocalEmail
            || inspectLocalEmail || prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, sendAttachment, diagnosticRun: true, correctedRun: true, attachmentRun: true);
    }
    if (correctAcsSender || sendCorrectedAcs || prepareCorrectedAcs)
    {
        if ((correctAcsSender ? 1 : 0) + (sendCorrectedAcs ? 1 : 0) + (prepareCorrectedAcs ? 1 : 0) != 1
            || inspectAcsManagement || diagnoseAzureNetwork || prepareAcsDiagnostic || sendAcsDiagnostic || diagnoseLocalEmail
            || inspectLocalEmail || prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        if (correctAcsSender) return await CorrectAcsLocalSender.RunAsync(config);
        return await LocalRealEmailTest.RunAsync(config, sendCorrectedAcs, diagnosticRun: true, correctedRun: true);
    }
    if (inspectAcsManagement)
    {
        if (diagnoseAzureNetwork || prepareAcsDiagnostic || sendAcsDiagnostic || diagnoseLocalEmail || inspectLocalEmail
            || prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await AcsManagementInspection.RunAsync(config);
    }
    if (diagnoseAzureNetwork)
    {
        if (prepareAcsDiagnostic || sendAcsDiagnostic || diagnoseLocalEmail || inspectLocalEmail || prepareLocalEmail
            || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await AzureNetworkDiagnostic.RunAsync(config);
    }
    if (prepareAcsDiagnostic || sendAcsDiagnostic)
    {
        if (prepareAcsDiagnostic && sendAcsDiagnostic || diagnoseLocalEmail || inspectLocalEmail || prepareLocalEmail
            || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, sendAcsDiagnostic, diagnosticRun: true);
    }
    if (diagnoseLocalEmail)
    {
        if (inspectLocalEmail || prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase)
            throw new ArgumentException();
        return await LocalEmailFailureDiagnostic.RunAsync(config);
    }
    if (inspectLocalEmail)
    {
        if (prepareLocalEmail || sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase)
            throw new ArgumentException();
        return await LocalRealEmailTest.InspectAsync(config);
    }
    if (prepareLocalEmail || sendLocalEmail)
    {
        if (prepareLocalEmail && sendLocalEmail || checkAzure || runNativeTests || checkScanner || checkDatabase)
            throw new ArgumentException();
        return await LocalRealEmailTest.RunAsync(config, sendLocalEmail);
    }
    if (checkAzure)
    {
        if (runNativeTests || checkScanner || checkDatabase) throw new ArgumentException();
        return await AzureEmailPreflight.RunAsync(config);
    }
    if (runNativeTests)
    {
        if (string.IsNullOrWhiteSpace(alias)) throw new ArgumentException();
        return await NativeEmailAttachmentChecks.RunAsync(config, alias);
    }
    var attachments = config.GetSection("EmailDispatch:Attachments").Get<EmailAttachmentOptions>() ?? new();
    var scanner = config.GetSection("EmailDispatch:Attachments:Scanner").Get<EmailAttachmentScannerOptions>() ?? new();
    var root = attachments.StorageRoot;
    var fullyQualified = !string.IsNullOrWhiteSpace(root) && Path.IsPathFullyQualified(root);
    var storageExists = fullyQualified && Directory.Exists(root);
    var protectedRoots = new[] { config["StoragePaths:Temp"], config["StoragePaths:Uploads"], Path.GetTempPath(),
        Path.Combine(Path.GetDirectoryName(configFiles[0])!, "wwwroot") }.Where(p => !string.IsNullOrWhiteSpace(p));
    var separate = fullyQualified && !protectedRoots.Any(p => IsWithin(root, p!));
    result["mode"] = "read_only";
    result["configurationFilesRead"] = configFiles.Count;
    result["databaseEngine"] = config["DbEngine"];
    result["connectionAliases"] = config.GetSection("ConnectionStrings").GetChildren().Select(c => c.Key).ToArray();
    result["attachmentsEnabled"] = attachments.Enabled;
    result["storageConfigured"] = fullyQualified;
    result["storageExists"] = storageExists;
    result["storageOutsideKnownTemporaryUploadAndWebRoots"] = separate;
    result["sharedStorageAndBackupVerified"] = false;
    result["scannerProvider"] = scanner.Provider is "Disabled" or "ClamD" ? scanner.Provider : "Unrecognized";
    result["scannerConfigurationValid"] = scanner.IsValid();
    result["scannerActualScanVerified"] = false;
    result["brokerEnabled"] = config.GetValue<bool>("EmailDispatch:Broker:UseAzureServiceBus");
    result["brokerCredentialsPresent"] = !string.IsNullOrWhiteSpace(config["EmailDispatch:Broker:ConnectionString"]);
    result["azureEmailCredentialsPresent"] = !string.IsNullOrWhiteSpace(config["EmailDispatch:AzureAcs:ConnectionString"])
        || (!string.IsNullOrWhiteSpace(config["EmailDispatch:AzureAcs:Endpoint"]) && !string.IsNullOrWhiteSpace(config["EmailDispatch:AzureAcs:AccessKey"]));
    result["allConsumersUpdatedVerified"] = false;
    result["businessSourceAdaptersVerified"] = false;
    result["retentionDays"] = config.GetValue<int?>("EmailDispatch:Attachments:RetentionDays");
    result["automaticCleanupEnabled"] = false;
    result["readyToActivate"] = false;
    if (checkScanner)
    {
        result["scannerActualScanVerified"] = await LocalEmailScannerChecks.CheckAsync(attachments, scanner);
        result["malwareDetectionVerified"] = await LocalEmailScannerChecks.CheckDetectionAsync(scanner);
    }
    if (checkDatabase)
    {
        if (string.IsNullOrWhiteSpace(alias)) throw new ArgumentException();
        var connectionString = config.GetConnectionString("mysqlconnection_" + alias);
        if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(timeout.Token);
        using var versionQuery = new MySqlCommand("SELECT VERSION()", connection);
        var versionText = Convert.ToString(await versionQuery.ExecuteScalarAsync(timeout.Token)) ?? "";
        var numeric = versionText.Split('-')[0];
        result["databaseAliasChecked"] = alias;
        result["mysqlVersion"] = numeric.All(c => char.IsDigit(c) || c == '.') ? numeric : "Unrecognized";
        result["mysqlCheckConstraintsSupported"] = !versionText.Contains("MariaDB", StringComparison.OrdinalIgnoreCase)
            && Version.TryParse(numeric, out var version) && version >= new Version(8, 0, 16);
        using var schemaQuery = new MySqlCommand("""
            SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND
            ((TABLE_NAME = 'ra_email_outbox' AND COLUMN_NAME IN ('id_email_outbox','cantidad_adjuntos','hash_manifiesto_adjuntos'))
             OR TABLE_NAME = 'ra_email_outbox_adjunto')
            ORDER BY TABLE_NAME, ORDINAL_POSITION
            """, connection);
        var columns = new List<object>();
        await using var reader = await schemaQuery.ExecuteReaderAsync(timeout.Token);
        while (await reader.ReadAsync(timeout.Token))
            columns.Add(new { Table = reader.GetString(0), Column = reader.GetString(1), Type = reader.GetString(2) });
        result["emailSchemaColumns"] = columns;
    }
    Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
    return 0;
}
catch (Exception error)
{
    var code = error switch
    {
        MySqlException sql => "EMAIL_PREFLIGHT_MYSQL_" + sql.Number,
        OperationCanceledException => "EMAIL_PREFLIGHT_TIMEOUT",
        ArgumentException => "EMAIL_PREFLIGHT_ARGUMENTS_INVALID",
        _ => "EMAIL_PREFLIGHT_CONFIGURATION_UNAVAILABLE"
    };
    Console.WriteLine(JsonSerializer.Serialize(new { success = false, code, changesApplied = false }));
    return 1;
}

static bool IsWithin(string candidate, string root)
{
    var target = Path.GetFullPath(candidate).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    var parent = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    return target.Equals(parent, comparison) || target.StartsWith(parent + Path.DirectorySeparatorChar, comparison);
}
