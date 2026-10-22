using System.Reflection;
using System.Text.Json;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.Extensions.Logging;
using Moq;
using MySql.Data.MySqlClient;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;

namespace TramiteDiasVencimiento.Tests;

internal sealed class ExpedienteDetailTestFixture : IDisposable
{
    internal sealed record Reply(bool Success, Dictionary<string, object?>[] Rows,
        Exception? Cause = null, string ErrorMessage = "", Exception? Throw = null);

    public static readonly DateTime Date = new(2026, 10, 20, 15, 38, 18, DateTimeKind.Unspecified);
    public const string Secret = "detail-private-sentinel";
    public Dictionary<string, object?> Row { get; } = new()
    {
        ["IdExpediente"] = 648, ["CodigoUnico"] = "Lectura sintética", ["NombreExpediente"] = "Lectura sintética",
        ["AliasExpediente"] = "alias independiente", ["EstadoExpediente"] = 1, ["EstadoPublico"] = 2,
        ["IdTipoExpediente"] = 7, ["IdTipoUnidadDocumental"] = 11, ["IdInstrumento"] = 13,
        ["IdCiclo"] = 17, ["IdFondo"] = 19, ["IdArea"] = 23, ["IdSerie"] = 29, ["IdSubSerie"] = 31,
        ["FechaExtremaInicial"] = new DateTime(2025, 2, 3), ["FechaExtremaFinal"] = new DateTime(2025, 8, 9),
        ["NumeroFolios"] = 37, ["NombreResponsable"] = "Responsable sintético", ["IdentificacionResponsable"] = "fixture-responsable",
        ["IdUnidadConservacion"] = 41, ["FechaRetencionGestion"] = new DateTime(2027, 2, 3),
        ["FechaRetencionCentral"] = new DateTime(2037, 2, 3), ["FechaRegistro"] = Date,
        ["TemaExpediente"] = "Tema uno", ["AsuntoExpediente"] = "Asunto dos", ["ObservacionExpediente"] = "Observación tres",
        ["NombreSolicitante"] = "Solicitante sintético", ["IdentificacionSolicitante"] = "fixture-solicitante",
        ["PaginasDigitalizadas"] = 43, ["DocumentosElectronicos"] = 47,
        ["IdUsuarioGestion"] = 141
    };
    public int?[] Organizations { get; set; } = [53];
    public List<QueryOptions> Queries { get; } = [];
    public Func<QueryOptions, Reply>? Intercept { get; set; }
    public Mock<IDapperCrudEngine> Engine { get; } = new(MockBehavior.Strict);
    public Mock<ICurrentUserService> User { get; } = new();
    public CloseRadicationHttpTests.CaptureProvider Capture { get; } = new("ExpedienteService");
    private readonly ILoggerFactory _logging;

    public ExpedienteDetailTestFixture()
    {
        User.SetupGet(x => x.UsuarioIdInt).Returns(141);
        _logging = LoggerFactory.Create(builder => builder.ClearProviders().AddProvider(Capture));
        Engine.Setup(x => x.GetAllAsync<It.IsAnyType>(It.IsAny<QueryOptions>()))
            .Returns(new InvocationFunc(invocation =>
                typeof(ExpedienteDetailTestFixture).GetMethod(nameof(Query), BindingFlags.Instance | BindingFlags.NonPublic)!
                    .MakeGenericMethod(invocation.Method.GetGenericArguments()[0])
                    .Invoke(this, [invocation.Arguments[0]])!));
    }

    private Task<QueryResult<T>> Query<T>(QueryOptions options) where T : class
    {
        Queries.Add(options);
        var reply = Intercept?.Invoke(options) ?? (options.TableName == "expediente_archivo"
            ? new Reply(true, [Row])
            : new Reply(true, Organizations.Select(id => new Dictionary<string, object?> { ["IdOrganigrama"] = id }).ToArray()));
        if (reply.Throw is not null) return Task.FromException<QueryResult<T>>(reply.Throw);
        var data = reply.Rows.Select(values =>
        {
            var row = (T)Activator.CreateInstance(typeof(T), nonPublic: true)!;
            foreach (var (key, value) in values) typeof(T).GetProperty(key)?.SetValue(row, value);
            return row;
        }).ToArray();
        var result = new QueryResult<T> { Success = reply.Success, Data = data, ErrorMessage = reply.ErrorMessage };
        typeof(QueryResult<T>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(result, reply.Cause);
        return Task.FromResult(result);
    }

    public ExpedienteRepository Repository() => new(Engine.Object);
    public ExpedienteWriteRepository WriteRepository() => new(Engine.Object,
        Mock.Of<IDapperCrudTransactionalEngine>(), Mock.Of<IDbConnectionFactory>());
    public ExpedienteService Service(IExpedienteRepository? repository = null, ILogger<ExpedienteService>? logger = null) =>
        new(repository ?? Repository(), User.Object, Mock.Of<IInstrumentoArchivisticoScopePolicy>(),
            logger ?? _logging.CreateLogger<ExpedienteService>());

    public static MySqlException Provider(int number, string message = Secret) =>
        (MySqlException)Activator.CreateInstance(typeof(MySqlException), BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
            null, [message, number], null)!;

    public static void Save(string name, object value)
    {
        var dir = Environment.GetEnvironmentVariable("SCRUM429_EVIDENCE_DIR");
        if (string.IsNullOrWhiteSpace(dir)) return;
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, name), JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true }));
    }
    public void Dispose() => _logging.Dispose();
}
