using System.Text.Json;
using MiApp.Models.Models.Email;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MySql.Data.MySqlClient;

// Test-only child process: accepts only an explicitly isolated, loopback test database.
var connection = Environment.GetEnvironmentVariable("SCRUM248_MYSQL_CONNECTION");
var settings = new MySqlConnectionStringBuilder(connection ?? "");
if (Environment.GetEnvironmentVariable("SCRUM248_MYSQL_DISPOSABLE") != "1"
    || !settings.Database.StartsWith("email_s248_", StringComparison.Ordinal)
    || settings.Server != "127.0.0.1" || settings.Port is 3306 or 33460)
    return 2;
var path = Path.GetFullPath(args[0]);
var request = JsonSerializer.Deserialize<PreparationRequest>(await File.ReadAllTextAsync(path))!;
var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_fixture"] = connection
}).Build();
var repository = new RepositorioCorreo(new DapperCrudEngine(new DbConnectionFactoryImpl(config, "fixture")),
    NullLogger<RepositorioCorreo>.Instance);
await File.WriteAllTextAsync(path + ".ready", "ready");
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
while (!File.Exists(request.Gate)) await Task.Delay(20, timeout.Token);
try
{
    var result = await repository.PrepararEnvioCertificadoAtomicoAsync(request.Outbox, request.Evidence,
        request.Outbox.EstadoEnvio, request.Outbox.Intento, "fixture", timeout.Token);
    Console.WriteLine(JsonSerializer.Serialize(new { result.success, result.data, code = result.errors?.OfType<AppError>().FirstOrDefault()?.Code }));
    return 0;
}
catch (Exception)
{
    Console.WriteLine("{\"success\":false,\"code\":\"PREPARATION_PROBE_FAILED\"}");
    return 1;
}

public sealed record PreparationRequest(RaEmailOutbox Outbox, RaEmailEvidenciaCertificada[] Evidence, string Gate);
