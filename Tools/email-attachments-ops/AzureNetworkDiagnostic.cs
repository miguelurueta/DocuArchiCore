using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MiApp.Services.Service.Email.Queue;

internal static class AzureNetworkDiagnostic
{
    public static async Task<int> RunAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "azure_dns_http_read_only",
            ["emailsSubmitted"] = 0, ["startedAtUtc"] = DateTime.UtcNow,
            ["sandboxIdentity"] = Environment.UserName.StartsWith("CodexSandbox", StringComparison.OrdinalIgnoreCase) };
        foreach (var target in new[] { (Name: "broker", Connection: config["EmailDispatch:Broker:ConnectionString"], Key: "Endpoint"),
                     (Name: "acs", Connection: config["EmailDispatch:AzureAcs:ConnectionString"], Key: "endpoint") })
        {
            var parts = target.Connection!.Split(';').Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2).ToDictionary(p => p[0], p => p[1], StringComparer.OrdinalIgnoreCase);
            var uri = new Uri(parts[target.Key]);
            var result = new Dictionary<string, object?>();
            foreach (var family in new[] { AddressFamily.Unspecified, AddressFamily.InterNetwork })
            {
                try
                {
                    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(6));
                    var addresses = await Dns.GetHostAddressesAsync(uri.DnsSafeHost, family, deadline.Token);
                    result[family + "Resolved"] = addresses.Length > 0;
                    result[family + "AddressCount"] = addresses.Length;
                }
                catch (Exception error) { result[family + "Failure"] = EmailProviderFailureDiagnostic.FromException(error) with { Stage = "dns" }; }
            }
            try { result["syncDnsResolved"] = Dns.GetHostAddresses(uri.DnsSafeHost).Length > 0; }
            catch (Exception error) { result["syncDnsFailure"] = EmailProviderFailureDiagnostic.FromException(error) with { Stage = "dns_sync" }; }
            if (target.Name == "acs")
            {
                foreach (var direct in new[] { false, true })
                {
                    var name = direct ? "directHttp" : "defaultHttp";
                    try
                    {
                        using var handler = new HttpClientHandler { UseProxy = !direct, AllowAutoRedirect = false };
                        using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };
                        using var response = await http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                        result[name + "Status"] = (int)response.StatusCode;
                    }
                    catch (Exception error) { result[name + "Failure"] = EmailProviderFailureDiagnostic.FromException(error) with { Stage = name }; }
                }
            }
            report[target.Name] = result;
        }
        report["finishedAtUtc"] = DateTime.UtcNow;
        var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(".local/email-tests/azure-network-diagnostic.json", json);
        Console.WriteLine(json);
        return 0;
    }
}
