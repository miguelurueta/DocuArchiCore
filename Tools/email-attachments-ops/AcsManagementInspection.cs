using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text.Json;
using Azure.Core;
using Microsoft.Extensions.Configuration;

// Existing developer identity only. No interactive login, keys, tokens or resource data in output.
internal static class AcsManagementInspection
{
    public static async Task<int> RunAsync(IConfiguration config)
    {
        var report = new Dictionary<string, object?> { ["mode"] = "acs_management_read_only",
            ["resourceWrites"] = 0, ["emailsSubmitted"] = 0, ["interactiveLoginRequested"] = false };
        try
        {
            var entries = config["EmailDispatch:AzureAcs:ConnectionString"]!.Split(';').Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2).ToDictionary(p => p[0], p => p[1], StringComparer.OrdinalIgnoreCase);
            var endpoint = new Uri(entries["endpoint"]);
            var resourceName = endpoint.DnsSafeHost.Split('.')[0];
            if (!System.Text.RegularExpressions.Regex.IsMatch(resourceName, "^[a-zA-Z0-9-]+$")) throw new ArgumentException();
            var domain = new MailAddress(config["EmailDispatch:Testing:SenderEmail"]!).Host;
            using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
            var ct = deadline.Token;
            var credentialType = Type.GetType("Azure.Identity.VisualStudioCredential, Azure.Identity", throwOnError: false);
            if (credentialType is null) { report["code"] = "ACS_MANAGEMENT_EXISTING_LOGIN_UNAVAILABLE"; return 1; }
            var credential = (TokenCredential)Activator.CreateInstance(credentialType)!;
            var token = await credential.GetTokenAsync(new TokenRequestContext(["https://management.azure.com/.default"]), ct);
            report["existingVisualStudioIdentityAvailable"] = true;
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
            async Task<JsonDocument> Get(string path)
            {
                using var response = await http.GetAsync("https://management.azure.com" + path, ct);
                if (!response.IsSuccessStatusCode)
                {
                    report["managementHttpStatus"] = (int)response.StatusCode;
                    throw new InvalidOperationException();
                }
                return JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            }
            async Task<JsonDocument> FindSubscriptions()
            {
                var original = await Get("/subscriptions?api-version=2022-12-01");
                if (original.RootElement.GetProperty("value").GetArrayLength() > 0) return original;
                using var directories = await Get("/tenants?api-version=2022-12-01");
                report["accessibleDirectoryCount"] = directories.RootElement.GetProperty("value").GetArrayLength();
                var optionsType = Type.GetType("Azure.Identity.VisualStudioCredentialOptions, Azure.Identity", false);
                if (optionsType is null) return original;
                foreach (var directory in directories.RootElement.GetProperty("value").EnumerateArray().Take(10))
                {
                    if (!directory.TryGetProperty("tenantId", out var id) || !Guid.TryParse(id.GetString(), out var tenant)) continue;
                    try
                    {
                        var options = Activator.CreateInstance(optionsType)!;
                        optionsType.GetProperty("TenantId")!.SetValue(options, tenant.ToString());
                        var tenantCredential = (TokenCredential)Activator.CreateInstance(credentialType, new[] { options })!;
                        var tenantToken = await tenantCredential.GetTokenAsync(new TokenRequestContext(["https://management.azure.com/.default"]), ct);
                        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tenantToken.Token);
                        var other = await Get("/subscriptions?api-version=2022-12-01");
                        if (other.RootElement.GetProperty("value").GetArrayLength() > 0)
                        {
                            original.Dispose();
                            report["existingDirectoryWithSubscriptionsSelected"] = true;
                            await File.WriteAllTextAsync(".local/email-tests/acs-management-selected-tenant.json", JsonSerializer.Serialize(new { tenantId = tenant.ToString() }), ct);
                            return other;
                        }
                        other.Dispose();
                    }
                    catch (OperationCanceledException) { throw; }
                    catch { /* An unavailable existing directory does not trigger interactive login. */ }
                }
                return original;
            }
            using var subscriptions = await FindSubscriptions();
            report["accessibleSubscriptionCount"] = subscriptions.RootElement.GetProperty("value").GetArrayLength();
            var candidateCount = 0;
            var found = false;
            foreach (var subscription in subscriptions.RootElement.GetProperty("value").EnumerateArray().Take(10))
            {
                var id = subscription.GetProperty("subscriptionId").GetString();
                if (!Guid.TryParse(id, out _)) continue;
                var filter = Uri.EscapeDataString("resourceType eq 'Microsoft.Communication/communicationServices'");
                using var resources = await Get("/subscriptions/" + id + "/resources?$filter=" + filter + "&api-version=2021-04-01");
                foreach (var resource in resources.RootElement.GetProperty("value").EnumerateArray())
                {
                    candidateCount++;
                    var resourceId = resource.GetProperty("id").GetString()!;
                    if (!resourceId.StartsWith("/subscriptions/", StringComparison.OrdinalIgnoreCase)) continue;
                    using var detail = await Get(resourceId + "?api-version=2023-03-31");
                    var properties = detail.RootElement.GetProperty("properties");
                    if (!properties.TryGetProperty("hostName", out var host) || !string.Equals(host.GetString(), endpoint.Host, StringComparison.OrdinalIgnoreCase)) continue;
                    report["matchingResourceFound"] = found = true;
                    var linked = properties.GetProperty("linkedDomains").EnumerateArray().ToArray();
                    report["linkedDomainCount"] = linked.Length;
                    var matchingDomain = false;
                    var metadata = new List<object>();
                    var senderPlans = new List<object>();
                    foreach (var link in linked.Take(100))
                    {
                        var domainId = link.GetString()!;
                        if (!domainId.StartsWith("/subscriptions/", StringComparison.OrdinalIgnoreCase)) continue;
                        using var domainInfo = await Get(domainId + "?api-version=2023-03-31");
                        var domainProperties = domainInfo.RootElement.GetProperty("properties");
                        var fromValue = domainProperties.TryGetProperty("fromSenderDomain", out var fromProperty) ? fromProperty.GetString() : null;
                        var mailFromValue = domainProperties.TryGetProperty("mailFromSenderDomain", out var mailFromProperty) ? mailFromProperty.GetString() : null;
                        var returnDomainUsed = string.Equals(mailFromValue, domain, StringComparison.OrdinalIgnoreCase)
                            && !string.Equals(fromValue, domain, StringComparison.OrdinalIgnoreCase);
                        metadata.Add(new { fromSenderDomain = fromValue, mailFromSenderDomain = mailFromValue,
                            configuredSenderUsesReturnPathDomain = returnDomainUsed });
                        using var usernames = await Get(domainId + "/senderUsernames?api-version=2023-03-31");
                        var currentLocalPart = new MailAddress(config["EmailDispatch:Testing:SenderEmail"]!).User;
                        foreach (var username in usernames.RootElement.GetProperty("value").EnumerateArray())
                        {
                            var userProperties = username.GetProperty("properties");
                            if (userProperties.TryGetProperty("username", out var userName)
                                && string.Equals(userName.GetString(), currentLocalPart, StringComparison.OrdinalIgnoreCase)
                                && !string.IsNullOrWhiteSpace(fromValue))
                                senderPlans.Add(new { oldSender = config["EmailDispatch:Testing:SenderEmail"],
                                    newSender = userName.GetString() + "@" + fromValue, verifiedAgainstEndpoint = endpoint.Host,
                                    source = "linked_domain_fromSenderDomain_and_senderUsername",
                                    configuredSenderUsesReturnPathDomain = returnDomainUsed });
                        }
                        if (domainProperties.TryGetProperty("fromSenderDomain", out var fromDomain)
                            && string.Equals(fromDomain.GetString(), domain, StringComparison.OrdinalIgnoreCase)) matchingDomain = true;
                    }
                    report["linkedDomainPublicMetadata"] = metadata;
                    report["matchingUsernameSenderCandidateCount"] = senderPlans.Count;
                    if (senderPlans.Count == 1)
                    {
                        await File.WriteAllTextAsync(".local/email-tests/acs-sender-correction-plan.json",
                            JsonSerializer.Serialize(senderPlans[0], new JsonSerializerOptions { WriteIndented = true }), ct);
                        report["senderCorrectionPlanPrepared"] = true;
                    }
                    report["configuredSenderDomainLinked"] = matchingDomain;
                }
                if (found) break;
            }
            if (!found) report["matchingResourceFound"] = false;
            report["communicationResourcesChecked"] = candidateCount;
            return found ? 0 : 1;
        }
        catch (Exception error) when (error.GetType().FullName == "Azure.Identity.CredentialUnavailableException") { report["code"] = "ACS_MANAGEMENT_EXISTING_LOGIN_UNAVAILABLE"; return 1; }
        catch (Exception error) when (error.GetType().FullName == "Azure.Identity.AuthenticationFailedException") { report["code"] = "ACS_MANAGEMENT_EXISTING_LOGIN_FAILED"; return 1; }
        catch (OperationCanceledException) { report["code"] = "ACS_MANAGEMENT_READ_TIMEOUT"; return 1; }
        catch { report["code"] = "ACS_MANAGEMENT_READ_NOT_VERIFIED"; return 1; }
        finally
        {
            report["checkedAtUtc"] = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(".local/email-tests/acs-management-inspection.json", json);
            Console.WriteLine(json);
        }
    }
}
