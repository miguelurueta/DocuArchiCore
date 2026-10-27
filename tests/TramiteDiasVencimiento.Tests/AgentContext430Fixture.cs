using System.Collections.Concurrent;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.Consulta;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using Xunit;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum430MySqlFactAttribute : FactAttribute
{
    public Scrum430MySqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SCRUM430_TEST_ADMIN_CONNECTION")))
            Skip = "Requires explicit local MySQL admin for owned synthetic databases.";
    }
}

public sealed class AgentContext430Fixture : IAsyncLifetime
{
    private string? admin;
    private readonly List<string> owned = [];
    private readonly byte[] signingKey = RandomNumberGenerator.GetBytes(64);
    public Dictionary<string, string> Connections { get; } = new(StringComparer.OrdinalIgnoreCase);
    public CaptureLogs Logs { get; } = new();
    public WebApplication? App { get; private set; }
    public HttpClient Client { get; private set; } = null!;
    public string Version { get; private set; } = "";
    public async Task InitializeAsync()
    {
        var value = Environment.GetEnvironmentVariable("SCRUM430_TEST_ADMIN_CONNECTION");
        if (string.IsNullOrWhiteSpace(value)) return;
        value = System.Text.RegularExpressions.Regex.Replace(value, "(?i)sslmode\\s*=\\s*none", "sslmode=Disabled");
        var builder = new MySqlConnectionStringBuilder(value) { Database = "", SslMode = MySqlSslMode.Disabled, AllowUserVariables = true, Pooling = false, ConnectionTimeout = 5 };
        if (builder.Server is not ("localhost" or "127.0.0.1" or "::1" or ".")) throw new InvalidOperationException("LOCAL_ISOLATED_MYSQL_REQUIRED");
        admin = builder.ConnectionString;
        using var connection = new MySqlConnection(admin);
        await connection.OpenAsync();
        Version = (await connection.ExecuteScalarAsync<string>("SELECT VERSION()"))!;
        foreach (var alias in new[] { "da", "other" })
        {
            var database = "scrum430_test_" + Guid.NewGuid().ToString("N");
            await connection.ExecuteAsync("CREATE DATABASE `" + database + "` CHARACTER SET utf8 COLLATE utf8_bin");
            owned.Add(database);
            builder.Database = database;
            Connections[alias] = builder.ConnectionString;
            await CreateSchemaAsync(alias);
        }
        Connections["same"] = Connections["da"];
    }
    private async Task CreateSchemaAsync(string alias)
    {
        using var connection = new MySqlConnection(Connections[alias]);
        await connection.OpenAsync();
        string[] ddl = [
            "CREATE TABLE ra_context_history_context_index (id BIGINT PRIMARY KEY, id_respuesta_radicado BIGINT, tramite_documento VARCHAR(150), radicado VARCHAR(120), id_tarea_wf BIGINT, fecha_respuesta DATETIME, destinatario VARCHAR(200), area_responsable VARCHAR(200), usuario_responsable VARCHAR(200), context_status VARCHAR(30), quality_score DECIMAL(5,2), completeness_score DECIMAL(5,2), freshness_score DECIMAL(5,2), classification_confidence VARCHAR(20), possible_misclassification TINYINT, candidate_tramites_json LONGTEXT, summary_text LONGTEXT, indexed_at DATETIME, source_updated_at DATETIME) ENGINE=InnoDB",
            "CREATE TABLE ra_context_history_document_index (id BIGINT PRIMARY KEY, id_respuesta_radicado BIGINT, stable_source_id VARCHAR(200), source_type VARCHAR(40), id_anexo_respuesta BIGINT, id_documento BIGINT, gabinete VARCHAR(80), extraction_status VARCHAR(30), summary_text LONGTEXT, fragments_json LONGTEXT, page_count INT, fragment_count INT, indexed_at DATETIME, content_hash CHAR(64), metadata_json LONGTEXT, version INT) ENGINE=InnoDB",
            "CREATE TABLE ra_context_history_document_fragment (id BIGINT PRIMARY KEY, document_context_id BIGINT, stable_source_id VARCHAR(200), fragment_id VARCHAR(200), fragment_text LONGTEXT, fragment_hash CHAR(64), metadata_json LONGTEXT, sequence INT) ENGINE=InnoDB",
            "CREATE TABLE permisos_usuarios_gabinetes (USUARIOS_DA_Clave_Usuario INT, NOMBRE_GABINETE VARCHAR(80), CONSULTA_IMAGEN INT) ENGINE=InnoDB",
            "CREATE TABLE permisos_grupos_gabinetes (GRUPOS_DA_Clave_Grupo INT, NOMBRE_GABINETE VARCHAR(80), CONSULTA_IMAGEN INT) ENGINE=InnoDB",
            "CREATE TABLE relacion_usu_grup (USUARIOS_DA_Clave_Usuario INT, GRUPOS_DA_Clave_Grupo INT) ENGINE=InnoDB",
            "CREATE TABLE system1rut (gabinete VARCHAR(80), ruta_gabi VARCHAR(80), orden_rut INT, IDRUT INT, tipo_rut INT, est_rut INT) ENGINE=InnoDB",
            "CREATE TABLE G (ID BIGINT PRIMARY KEY) ENGINE=InnoDB"
        ];
        foreach (var sql in ddl) await connection.ExecuteAsync(sql);
        await connection.ExecuteAsync("INSERT INTO ra_context_history_context_index VALUES(1,101,'SYNTHETIC','SYNTHETIC',1,UTC_TIMESTAMP(),'Synthetic','Synthetic','Synthetic','ready',1,1,1,'baja',0,'[]','Synthetic evidence',UTC_TIMESTAMP(),UTC_TIMESTAMP())");
        var fragmentJson = "[\"Synthetic fragment\"]";
        await connection.ExecuteAsync("INSERT INTO ra_context_history_document_index VALUES(1,101,'legacy:1','principal',NULL,1,'G','ready','Synthetic evidence',@json,1,1,UTC_TIMESTAMP(),@hash,NULL,1)", new { json = fragmentJson, hash = new string('a', 64) });
        await connection.ExecuteAsync("INSERT INTO permisos_usuarios_gabinetes VALUES(42,'G',1)");
        await connection.ExecuteAsync("INSERT INTO system1rut VALUES('G','synthetic',1,1,1,1)");
        await connection.ExecuteAsync("INSERT INTO G VALUES(1)");
    }
    public async Task StartAsync(bool enabled = false, Action<IServiceCollection>? configure = null)
    {
        if (App is not null) { Client.Dispose(); await App.DisposeAsync(); }
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders(); builder.Logging.AddProvider(Logs);
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> {
            ["AgentContext:HistoricalContract:Enabled"] = enabled.ToString(),
            ["AgentContext:HistoricalContract:EvidenceRetentionDays"] = "1",
            ["DocumentProcessing:StorageIntegration:BaseScopes:da"] = "scope-A",
            ["DocumentProcessing:StorageIntegration:BaseScopes:same"] = "scope-A",
            ["DocumentProcessing:StorageIntegration:BaseScopes:other"] = "scope-B"
        });
        builder.Services.AddControllers().AddApplicationPart(typeof(RespuestaHistoricalContextController).Assembly)
            .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters {
                ValidateIssuer = true, ValidIssuer = "scrum430-isolated",
                ValidateAudience = true, ValidAudience = "scrum430-http",
                ValidateLifetime = true, ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(signingKey), ClockSkew = TimeSpan.Zero
            };
        });
        builder.Services.AddAuthorization(); builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<IDbConnectionFactory>(new LocalFactory(Connections));
        builder.Services.AddScoped<IDapperCrudEngine, DapperCrudEngine>();
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
        builder.Services.AddScoped<IRespuestaHistoricalContextReadRepository, RespuestaHistoricalContextReadRepository>();
        builder.Services.AddScoped<IRespuestaHistoricalContextService, RespuestaHistoricalContextService>();
        builder.Services.Configure<StorageProcessingOptions>(builder.Configuration.GetSection("DocumentProcessing:StorageIntegration"));
        builder.Services.AddRespuestaHistoricalContext(builder.Configuration);
        configure?.Invoke(builder.Services);
        App = builder.Build(); App.UseAuthentication(); App.UseAuthorization(); App.MapControllers();
        await App.StartAsync();
        var url = App.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        Client = new HttpClient { BaseAddress = new Uri(url) };
    }
    public string Token(string alias = "da", int user = 1, int daUser = 42) => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        "scrum430-isolated", "scrum430-http", [new("defaulalias", alias), new("usuarioid", user.ToString()), new("IdUsuarioDa", daUser.ToString())],
        expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(signingKey), SecurityAlgorithms.HmacSha256)));
    public async Task SqlAsync(string sql, object? parameters = null, string alias = "da")
    {
        using var connection = new MySqlConnection(Connections[alias]); await connection.OpenAsync();
        await connection.ExecuteAsync(sql, parameters);
    }
    public async Task<T> ScalarAsync<T>(string sql, string alias = "da")
    {
        using var connection = new MySqlConnection(Connections[alias]); await connection.OpenAsync();
        return (await connection.ExecuteScalarAsync<T>(sql))!;
    }
    public async Task ScriptAsync(string name, string alias = "da")
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/Sql", name);
        // All statements run on the same owned database connection, including PREPARE variables.
        using var connection = new MySqlConnection(Connections[alias]); await connection.OpenAsync();
        var script = string.Join("\n", File.ReadAllLines(path).Where(line => !line.TrimStart().StartsWith("--")));
        foreach (var statement in script.Split(';', StringSplitOptions.RemoveEmptyEntries))
            if (!string.IsNullOrWhiteSpace(statement)) await connection.ExecuteAsync(statement);
    }
    public async Task PrepareCommonAsync()
    {
        foreach (var alias in new[] { "da", "other" })
        {
            await ScriptAsync("01-call-evidence-mysql51.sql", alias);
            await SqlAsync("UPDATE ra_context_history_document_index SET metadata_json=@meta,fragments_json=@fragments", new {
                meta = "{\"sourceVersion\":\"v1\",\"extractionRef\":\"synthetic-extraction-1\"}",
                fragments = "[{\"FragmentId\":\"synthetic-fragment-1\",\"Sequence\":1,\"Text\":\"Synthetic fragment\"}]"
            }, alias);
        }
    }
    public ClaimsPrincipal ValidatedPrincipal(string alias = "da", int daUser = 42) => new JwtSecurityTokenHandler().ValidateToken(Token(alias, daUser: daUser), new TokenValidationParameters {
        ValidateIssuer = true, ValidIssuer = "scrum430-isolated", ValidateAudience = true, ValidAudience = "scrum430-http",
        ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(signingKey), ClockSkew = TimeSpan.Zero
    }, out _);
    public async Task DisposeAsync()
    {
        Client?.Dispose(); if (App is not null) await App.DisposeAsync();
        if (admin is null) return;
        using var connection = new MySqlConnection(admin); await connection.OpenAsync();
        foreach (var name in owned)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(name, "\\Ascrum430_test_[a-f0-9]{32}\\z")) throw new InvalidOperationException("UNOWNED_DATABASE");
            await connection.ExecuteAsync("DROP DATABASE `" + name + "`");
        }
    }
    public sealed class LocalFactory(Dictionary<string, string> strings) : IDbConnectionFactory
    {
        public string ProviderBsd() => "mysql";
        public IEnumerable<string> GetAvailableAliases() => strings.Keys;
        public IDbConnection GetOpenConnection(string? alias = null) { var c = new MySqlConnection(strings[alias ?? "da"]); c.Open(); return c; }
        public async Task<IDbConnection> GetOpenConnectionAsync(string? alias = null) { var c = new MySqlConnection(strings[alias ?? "da"]); await c.OpenAsync(); return c; }
    }
    public sealed class CaptureLogs : ILoggerProvider
    {
        public ConcurrentQueue<string> Entries { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Capture(Entries, categoryName);
        public void Dispose() { }
        private sealed class Capture(ConcurrentQueue<string> entries, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => true;
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> format)
            { if (category.Contains("Historical") || category.Contains("AgentContext")) entries.Enqueue(format(state, exception)); }
        }
    }
}
