using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

internal static class CorrectAcsLocalSender
{
    public static async Task<int> RunAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "correct_owned_local_sender_from_arm_plan",
            ["outboxRowsModified"] = 0, ["azureResourceWrites"] = 0, ["emailsSubmitted"] = 0 };
        try
        {
            if (!File.Exists("DocuArchiCore.csproj")) throw new ArgumentException();
            using var plan = JsonDocument.Parse(await File.ReadAllTextAsync(".local/email-tests/acs-sender-correction-plan.json"));
            var root = plan.RootElement;
            if (root.GetProperty("source").GetString() != "linked_domain_fromSenderDomain_and_senderUsername") throw new ArgumentException();
            var oldSender = root.GetProperty("oldSender").GetString()!;
            var newSender = root.GetProperty("newSender").GetString()!;
            var expectedHost = root.GetProperty("verifiedAgainstEndpoint").GetString();
            var endpoint = config["EmailDispatch:AzureAcs:ConnectionString"]!.Split(';')
                .First(p => p.StartsWith("endpoint=", StringComparison.OrdinalIgnoreCase)).Split('=', 2)[1];
            if (new Uri(endpoint).Host != expectedHost || !MailAddress.TryCreate(newSender, out var parsed)
                || parsed.Address != newSender || newSender.Any(char.IsControl)) throw new ArgumentException();
            var profilePath = Path.GetFullPath(".local/email-tests/email.local.json");
            var profileText = await File.ReadAllTextAsync(profilePath);
            var profile = JsonNode.Parse(profileText)!;
            var current = profile["EmailDispatch"]!["Testing"]!["SenderEmail"]!.GetValue<string>();
            if (!string.Equals(current, oldSender, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(current, newSender, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException();
            var connection = config.GetConnectionString("MySqlConnection_email_local")!;
            var settings = new MySqlConnectionStringBuilder(connection);
            if (settings.Database != "email_s246_local" || settings.Port != 33460
                || !(settings.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || IPAddress.TryParse(settings.Server, out var ip) && IPAddress.IsLoopback(ip))) throw new ArgumentException();
            var backup = ".local/email-tests/backups/acs-sender-correction";
            Directory.CreateDirectory(backup);
            var backupFile = Path.Combine(backup, "email.local.before.json");
            if (!File.Exists(backupFile)) await File.WriteAllTextAsync(backupFile, profileText);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            await using var db = new MySqlConnection(connection);
            await db.OpenAsync(deadline.Token);
            using var transaction = db.BeginTransaction();
            using (var count = new MySqlCommand("SELECT COUNT(*) FROM ra_email_configuracion_empresa WHERE id_empresa=2 AND estado=1 AND (from_email=@old OR from_email=@new)", db, transaction))
            {
                count.Parameters.AddWithValue("@old", oldSender); count.Parameters.AddWithValue("@new", newSender);
                if (Convert.ToInt64(await count.ExecuteScalarAsync(deadline.Token)) != 1) throw new InvalidOperationException();
            }
            using (var update = new MySqlCommand("UPDATE ra_email_configuracion_empresa SET from_email=@new WHERE id_empresa=2 AND from_email=@old AND estado=1", db, transaction))
            {
                update.Parameters.AddWithValue("@old", oldSender); update.Parameters.AddWithValue("@new", newSender);
                await update.ExecuteNonQueryAsync(deadline.Token);
            }
            transaction.Commit();
            profile["EmailDispatch"]!["Testing"]!["SenderEmail"] = newSender;
            await File.WriteAllTextAsync(profilePath, profile.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            report["companyTwoSenderCorrected"] = true;
            report["privateProfileSenderCorrected"] = true;
            report["privateProfileBackupSaved"] = true;
            report["correctionConfirmedByLinkedDomainAndUsername"] = true;
            return 0;
        }
        catch { report["code"] = "ACS_LOCAL_SENDER_CORRECTION_NOT_VERIFIED"; return 1; }
        finally
        {
            report["checkedAtUtc"] = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(".local/email-tests/acs-sender-correction-result.json", json);
            Console.WriteLine(json);
        }
    }
}
