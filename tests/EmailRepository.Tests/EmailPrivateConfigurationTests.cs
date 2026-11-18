using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Xunit;

public sealed class EmailPrivateConfigurationTests
{
    [Fact]
    public void MissingOptInLeavesOriginalConfigurationUntouched()
    {
        var builder = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Existing:Value"] = "preserved" });
        var count = builder.Sources.Count;
        builder.AddPrivateEmailConfiguration(null, []);
        Assert.Equal(count, builder.Sources.Count);
        using var config = (ConfigurationRoot)builder.Build();
        Assert.Equal("preserved", config["Existing:Value"]);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void EnvironmentAndCommandLineKeepPrecedenceOverPrivateFile(bool commandLine)
    {
        var section = "EmailConfigTest_" + Guid.NewGuid().ToString("N");
        var variable = section + "__Value";
        var path = Path.Combine(Path.GetTempPath(), "email-config-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path, "{\"" + section + "\":{\"Value\":\"private-file\"}}");
            Environment.SetEnvironmentVariable(variable, "private-environment");
            var builder = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [section + ":Value"] = "base", ["Existing:Value"] = "preserved" });
            builder.AddPrivateEmailConfiguration(path, commandLine ? ["--" + section + ":Value=cli"] : []);
            using var config = (ConfigurationRoot)builder.Build();
            Assert.Equal(commandLine ? "cli" : "private-environment", config[section + ":Value"]);
            Assert.Equal("preserved", config["Existing:Value"]);
        }
        finally { Environment.SetEnvironmentVariable(variable, null); if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void PrivateProfileLoadsIntoRealEmailOptionsWithoutChangingActivationFlags()
    {
        var path = Path.Combine(Path.GetTempPath(), "email-config-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path, """
                { "EmailDispatch": { "Broker": { "UseAzureServiceBus": false, "QueueName": "exclusive-test" }, "AzureAcs": { "ConnectionString": "synthetic-secret" }, "Attachments": { "Enabled": false } } }
                """);
            var builder = new ConfigurationBuilder();
            builder.AddPrivateEmailConfiguration(path, []);
            using var config = (ConfigurationRoot)builder.Build();
            var queue = config.GetSection("EmailDispatch:Broker").Get<MiApp.Services.Service.Email.Queue.EmailQueueOptions>()!;
            var acs = config.GetSection("EmailDispatch:AzureAcs").Get<MiApp.Services.Service.Email.EmailAcsOptions>()!;
            Assert.Equal("exclusive-test", queue.QueueName);
            Assert.Equal("synthetic-secret", acs.ConnectionString);
            Assert.False(queue.UseAzureServiceBus);
            Assert.False(config.GetValue<bool>("EmailDispatch:Attachments:Enabled"));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Theory]
    [InlineData("relative")]
    [InlineData("absent")]
    [InlineData("invalid-json")]
    public void InvalidPrivateProfileFailsWithControlledDiagnostic(string defect)
    {
        var file = Path.Combine(Path.GetTempPath(), "email-config-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            if (defect == "invalid-json") File.WriteAllText(file, "{\"Secret\":\"CANARY_SECRET\", INVALID");
            var path = defect == "relative" ? "private/secret.json" : file;
            var error = Assert.Throws<InvalidOperationException>(() => new ConfigurationBuilder().AddPrivateEmailConfiguration(path, []));
            Assert.Equal("EMAIL_PRIVATE_CONFIGURATION_UNAVAILABLE", error.Message);
            Assert.Null(error.InnerException);
            Assert.DoesNotContain("CANARY_SECRET", error.ToString());
            Assert.DoesNotContain(path, error.ToString());
        }
        finally { if (File.Exists(file)) File.Delete(file); }
    }
}
