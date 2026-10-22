using System.Reflection;
using System.Data;
using DocuArchi.Api.Controllers.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CrearExpedienteTests
{
    [Theory]
    [InlineData("prueba2")]
    [InlineData("  prueba2  ")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Repository_create_separa_nombre_tema_asunto_y_solo_genera_si_falta_nombre(string name)
    {
        var transactional = new ExpedienteFakeTransactionalEngine();
        var sut = new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(40), transactional,
            new ExpedienteFakeConnectionFactory(new ExpedienteFakeConnection()));
        var command = BuildWriteCommand() with
        {
            NombreExpediente = name, TemaExpediente = "Tema A", AsuntoExpediente = "Asunto B"
        };
        var result = await sut.CreateAsync(command, "DA", (_, _) => Task.FromResult("a.xml"),
            (_, _) => Task.CompletedTask, CancellationToken.None);
        Assert.Equal(string.IsNullOrWhiteSpace(name) ? $"{DateTime.UtcNow:yy}00000041" : name.Trim(), result.CodigoUnico);
        Assert.Equal(result.CodigoUnico, transactional.ExpedienteInsert!.ReglasValidacionCampo["CODIGO_UNICO"]);
        Assert.Equal("Tema A", transactional.ExpedienteInsert.ReglasValidacionCampo["TEMA_EXPEDIENTE"]);
        Assert.Equal("Asunto B", transactional.ExpedienteInsert.ReglasValidacionCampo["ASUNTO_EXPEDIENTE"]);
    }

    [Fact]
    public async Task Repository_create_nombre_largo_se_rechaza_antes_de_abrir_conexion()
    {
        var connection = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        var sut = new ExpedienteWriteRepository(Mock.Of<IDapperCrudEngine>(),
            Mock.Of<IDapperCrudTransactionalEngine>(), connection.Object);
        await Assert.ThrowsAsync<ArgumentException>(() => sut.CreateAsync(
            BuildWriteCommand() with { NombreExpediente = new string('a', 71) }, "DA",
            (_, _) => Task.FromResult("a.xml"), (_, _) => Task.CompletedTask, CancellationToken.None));
        connection.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Repository_create_reserva_con_for_update_persiste_log_xml_y_commit()
    {
        var engine = new ExpedienteFakeCrudEngine(603);
        var transactional = new ExpedienteFakeTransactionalEngine();
        var connection = new ExpedienteFakeConnection();
        var sut = new ExpedienteWriteRepository(engine, transactional,
            new ExpedienteFakeConnectionFactory(connection));

        var result = await sut.CreateAsync(BuildWriteCommand(), "DA",
            (created, _) => Task.FromResult($"indice-{created.IdExpediente}.xml"),
            (_, _) => Task.CompletedTask, CancellationToken.None);

        Assert.Equal(604, result.Consecutivo);
        Assert.Equal("2600000604", result.CodigoUnico);
        Assert.Equal(QueryLockMode.ForUpdate, engine.SequenceQuery!.LockMode);
        Assert.True(engine.OptionForUpdate);
        Assert.Equal("ra_consecutivo_expediente_archivo", transactional.Update!.TableName);
        Assert.Equal(603, transactional.Update.Filters["CONSECUTIVO_EXPEDIENTE"]);
        Assert.Equal("ra_log_expediente", transactional.LogInsert!.TableName);
        Assert.Equal("CREA EXPEDIENTE", transactional.LogInsert.ReglasValidacionCampo["desc_op"]);
        Assert.True(connection.Transaction.Committed);
        Assert.False(connection.Transaction.RolledBack);
    }

    [Fact]
    public async Task Repository_create_si_falla_xml_hace_rollback_y_no_compensa_ruta_inexistente()
    {
        var connection = new ExpedienteFakeConnection();
        var compensated = false;
        var sut = new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(10),
            new ExpedienteFakeTransactionalEngine(), new ExpedienteFakeConnectionFactory(connection));

        var failure = await Assert.ThrowsAsync<ExpedienteWriteException>(() => sut.CreateAsync(BuildWriteCommand(), "DA",
            (_, _) => throw new IOException("xml failure"),
            (_, _) => { compensated = true; return Task.CompletedTask; }, CancellationToken.None));
        Assert.IsType<IOException>(failure.InnerException);
        Assert.Equal("initialize-xml", failure.Operation);

        Assert.True(connection.Transaction.RolledBack);
        Assert.False(connection.Transaction.Committed);
        Assert.False(compensated);
    }

    [Fact]
    public async Task Repository_create_si_falla_despues_de_xml_compensa_y_hace_rollback()
    {
        var connection = new ExpedienteFakeConnection { Transaction = new ExpedienteFakeTransaction { ThrowOnCommit = true } };
        var compensatedPath = string.Empty;
        var transactional = new ExpedienteFakeTransactionalEngine();
        var sut = new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(10), transactional,
            new ExpedienteFakeConnectionFactory(connection));

        var failure = await Assert.ThrowsAsync<ExpedienteWriteException>(() => sut.CreateAsync(BuildWriteCommand(), "DA",
            (_, _) => Task.FromResult("indice-creado.xml"),
            (path, _) => { compensatedPath = path; return Task.CompletedTask; }, CancellationToken.None));
        Assert.IsType<InvalidOperationException>(failure.InnerException);
        Assert.Equal("commit", failure.Operation);

        Assert.True(connection.Transaction.RolledBack);
        Assert.False(connection.Transaction.Committed);
        Assert.Equal("indice-creado.xml", compensatedPath);
    }

    [Fact]
    public async Task Repository_create_con_reservas_sucesivas_genera_codigos_distintos()
    {
        var first = new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(40),
            new ExpedienteFakeTransactionalEngine(100), new ExpedienteFakeConnectionFactory(new ExpedienteFakeConnection()));
        var second = new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(41),
            new ExpedienteFakeTransactionalEngine(101), new ExpedienteFakeConnectionFactory(new ExpedienteFakeConnection()));

        var a = await first.CreateAsync(BuildWriteCommand(), "DA", (_, _) => Task.FromResult("a.xml"),
            (_, _) => Task.CompletedTask, CancellationToken.None);
        var b = await second.CreateAsync(BuildWriteCommand(), "DA", (_, _) => Task.FromResult("b.xml"),
            (_, _) => Task.CompletedTask, CancellationToken.None);

        Assert.NotEqual(a.Consecutivo, b.Consecutivo);
        Assert.NotEqual(a.CodigoUnico, b.CodigoUnico);
        Assert.NotEqual(a.CodigoCorto, b.CodigoCorto);
    }

    [Fact]
    public async Task Controller_create_delega_contexto_y_retorna_201()
    {
        var useCase = new Mock<ICrearExpedienteUseCase>();
        useCase.Setup(x => x.ExecuteAsync(It.IsAny<CrearExpedienteRequestDto>(), "127.0.0.9", "req-controller", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<CrearExpedienteResponseDto>
            {
                success = true, message = "EXPEDIENTE_CREATED",
                data = new CrearExpedienteResponseDto { IdExpediente = 586 },
                meta = new AppMeta { Status = "success", RequestId = "req-controller" }, errors = []
            });
        var controller = new GestionExpedientesCreateModelController(
            Mock.Of<IExpedienteCreateModelService>(),
            Mock.Of<IExpedienteCatalogService>(),
            useCase.Object,
            Mock.Of<IExpedienteService>(),
            Mock.Of<IExpedienteEditModelService>(),
            Mock.Of<IEditarExpedienteUseCase>())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext
            {
                TraceIdentifier = "req-controller", Connection = { RemoteIpAddress = System.Net.IPAddress.Parse("127.0.0.9") }
            } }
        };

        var action = await controller.Create(new CrearExpedienteRequestDto(), CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        useCase.VerifyAll();
    }

    [Fact]
    public async Task Controller_create_mapea_referencia_incompatible_a_422()
    {
        var useCase = new Mock<ICrearExpedienteUseCase>();
        useCase.Setup(x => x.ExecuteAsync(It.IsAny<CrearExpedienteRequestDto>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearExpedienteErrorResponseFactory.Build("EXPEDIENTE_REFERENCE_INVALID", "req-422"));
        var controller = new GestionExpedientesCreateModelController(
            Mock.Of<IExpedienteCreateModelService>(),
            Mock.Of<IExpedienteCatalogService>(),
            useCase.Object,
            Mock.Of<IExpedienteService>(),
            Mock.Of<IExpedienteEditModelService>(),
            Mock.Of<IEditarExpedienteUseCase>())
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };

        var action = await controller.Create(new CrearExpedienteRequestDto(), CancellationToken.None);

        Assert.Equal(StatusCodes.Status422UnprocessableEntity, Assert.IsType<ObjectResult>(action.Result).StatusCode);
    }

    [Fact]
    public void Dependency_injection_registra_frontera_completa_de_creacion()
    {
        var services = new ServiceCollection();
        services.AddGestionExpedientes(new ConfigurationBuilder().Build());

        Assert.Contains(services, x => x.ServiceType == typeof(ICrearExpedienteUseCase)
            && x.ImplementationType == typeof(CrearExpedienteUseCase));
        Assert.Contains(services, x => x.ServiceType == typeof(IExpedienteWriteRepository)
            && x.ImplementationType == typeof(ExpedienteWriteRepository));
        Assert.Contains(services, x => x.ServiceType == typeof(IExpedienteIndiceXmlInitializer)
            && x.ImplementationType == typeof(ExpedienteIndiceXmlInitializer));
    }

    [Fact]
    public async Task ExecuteAsync_sin_permiso_retorna_forbidden_y_no_escribe()
    {
        var user = new Mock<ICurrentUserService>();
        user.Setup(x => x.HasPermission(It.IsAny<string>())).Returns(false);
        var repository = new Mock<IExpedienteWriteRepository>();
        var sut = new CrearExpedienteUseCase(user.Object,
            Mock.Of<IInstrumentoArchivisticoScopePolicy>(),
            Mock.Of<IInstrumentoArchivisticoRetencionRepository>(), repository.Object,
            Mock.Of<IExpedienteIndiceXmlInitializer>(), Mock.Of<ILogger<CrearExpedienteUseCase>>());

        var result = await sut.ExecuteAsync(new CrearExpedienteRequestDto(), "127.0.0.1", "req-401");

        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_CREATE_FORBIDDEN", result.message);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public void Request_no_expone_campos_de_autoridad_o_identidad_generada()
    {
        var names = typeof(CrearExpedienteRequestDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("CodigoUnico", names);
        Assert.DoesNotContain("CodigoCorto", names);
        Assert.DoesNotContain("Consecutivo", names);
        Assert.DoesNotContain("DefaultAlias", names);
        Assert.DoesNotContain("Scope", names);
        Assert.DoesNotContain("EmpresaId", names);
    }

    [Fact]
    public void Error_factory_conserva_codigo_request_id_y_mensaje_sanitizado_de_catalogo()
    {
        var result = CrearExpedienteErrorResponseFactory.Build(
            "EXPEDIENTE_REFERENCE_INVALID", "req-401");

        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_REFERENCE_INVALID", result.message);
        Assert.Equal("req-401", result.meta.RequestId);
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(Assert.Single(result.errors));
        Assert.Equal("EXPEDIENTE_REFERENCE_INVALID", error.Code);
        Assert.Equal("Una referencia no existe, está inactiva o es incompatible.", error.UserMessage);
    }

    [Fact]
    public async Task XmlInitializer_crea_formato_legacy_y_compensacion_lo_elimina()
    {
        var root = Path.Combine(Path.GetTempPath(), "scrum401-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var lookup = new ExpedienteCreateLookup("SERIE", 0, "COMPUESTA", null,
                "ORG", "AREA", null, "GESTION", "CONTRATOS", null,
                1, root, "USUARIO", "EMPRESA");
            var result = new ExpedienteWriteResult(123, 9, "26-1-1-9", "2600000009", 1, root);
            var sut = new ExpedienteIndiceXmlInitializer();

            var path = await sut.InitializeAsync(result, lookup, CancellationToken.None);

            Assert.True(File.Exists(path));
            var xml = await File.ReadAllTextAsync(path);
            Assert.Contains("<tipoIndiceContenido>", xml);
            Assert.Contains("<identicacionexpediente>123</identicacionexpediente>", xml);
            Assert.Contains("<tipodocumentoFoliado", xml);
            await sut.CompensateAsync(path, CancellationToken.None);
            Assert.False(File.Exists(path));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    internal static ExpedienteWriteCommand BuildWriteCommand() => new(
        141, 2, "LUZ.AGUILERA", "127.0.0.1", "", "Alias", 6, 1, 3,
        4, null, 1, 46, 1, null, new DateTime(2026, 9, 18), null, 1, "RESPONSABLE", "123", 3,
        new DateTime(2027, 9, 18), new DateTime(2037, 9, 18),
        new ExpedienteCreateLookup("TIPO", 1, "UNIDAD", "CAJA", "ORG", "AREA", null,
            "GESTION", "SERIE", null, 1, "C:\\expedientes", "AUTOR", "EMPRESA"));

    internal sealed class ExpedienteFakeCrudEngine(int sequence) : IDapperCrudEngine
    {
        public bool FailSequence { get; init; }
        public bool EmptySequence { get; init; }
        public bool EmptyLookup { get; init; }
        public Exception? LookupException { get; init; }
        public QueryOptions? SequenceQuery { get; private set; }
        public bool OptionForUpdate { get; private set; }

        public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions option, IDbConnection conn,
            IDbTransaction trans, bool optionForUpdate)
        {
            SequenceQuery = option;
            OptionForUpdate = optionForUpdate;
            var item = Activator.CreateInstance(typeof(T), nonPublic: true)!;
            typeof(T).GetProperty("Value", BindingFlags.Public | BindingFlags.Instance)!.SetValue(item, sequence);
            return Task.FromResult(new QueryResult<T> { Success = !FailSequence,
                ErrorMessage = FailSequence ? "provider-private-sentinel" : "",
                Data = FailSequence || EmptySequence ? [] : [(T)item] });
        }

        public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class =>
            LookupException is not null ? Task.FromException<QueryResult<T>>(LookupException)
                : Task.FromResult(new QueryResult<T> { Success = EmptyLookup,
                    ErrorMessage = EmptyLookup ? "" : "provider-private-sentinel" });
        public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions o, T e, string u, IDbConnection c, IDbTransaction t, bool r = true, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions o, IDbConnection c, IDbTransaction t, string u) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertAsync<T>(QueryOptions o, T e, string u, bool r = true) => throw new NotSupportedException();
        public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions o, string u, bool r = false, string k = "") => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions o, T e, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions o, string u) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions o, IDbConnection c, IDbTransaction t) => throw new NotSupportedException();
        public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions o) => throw new NotSupportedException();
        public QueryOptions CreateQuery() => new();
    }

    internal sealed class ExpedienteFakeTransactionalEngine(long identity = 586) : IDapperCrudTransactionalEngine
    {
        public bool FailInsert { get; init; }
        public bool EmptyInsert { get; init; }
        public bool FailSequenceUpdate { get; init; }
        public bool EmptySequenceUpdate { get; init; }
        public bool FailLog { get; init; }
        public bool EmptyLog { get; init; }
        public QueryOptions? ExpedienteInsert { get; private set; }
        public QueryOptions? Update { get; private set; }
        public QueryOptions? LogInsert { get; private set; }

        public Task<QueryResult<long>> InsertLongBeginTransV2Async(QueryOptions option, IDbConnection connection,
            IDbTransaction transaction, CancellationToken cancellationToken)
        {
            ExpedienteInsert = option;
            return Task.FromResult(new QueryResult<long> { Success = !FailInsert,
                ErrorMessage = FailInsert ? "provider-private-sentinel" : "",
                Data = FailInsert || EmptyInsert ? [] : [identity] });
        }

        public Task<QueryResult<int>> InsertExactBeginTransV2Async(QueryOptions option, IDbConnection connection,
            IDbTransaction transaction, CancellationToken cancellationToken)
        {
            LogInsert = option;
            return Task.FromResult(new QueryResult<int> { Success = !FailLog,
                ErrorMessage = FailLog ? "provider-private-sentinel" : "",
                Data = FailLog || EmptyLog ? [0] : [1] });
        }

        public Task<QueryResult<bool>> UpdateExactBeginTransV2Async(QueryOptions option, IDbConnection connection,
            IDbTransaction transaction, CancellationToken cancellationToken)
        {
            Update = option;
            return Task.FromResult(new QueryResult<bool> { Success = !FailSequenceUpdate,
                ErrorMessage = FailSequenceUpdate ? "provider-private-sentinel" : "",
                Data = [!FailSequenceUpdate && !EmptySequenceUpdate] });
        }
    }

    internal sealed class ExpedienteFakeConnectionFactory(ExpedienteFakeConnection connection) : IDbConnectionFactory
    {
        public IDbConnection GetOpenConnection(string? dbAlias = null) => connection;
        public Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null) => Task.FromResult<IDbConnection>(connection);
        public string ProviderBsd() => "MYSQL";
        public IEnumerable<string> GetAvailableAliases() => ["DA"];
    }

    internal sealed class ExpedienteFakeConnection : IDbConnection
    {
        public bool ThrowOnBegin { get; init; }
        public bool ThrowOnDispose { get; init; }
        public bool Disposed { get; private set; }
        public ExpedienteFakeTransaction Transaction { get; set; } = new();
        public string ConnectionString { get; set; } = string.Empty;
        public int ConnectionTimeout => 0;
        public string Database => "test";
        public ConnectionState State => ConnectionState.Open;
        public IDbTransaction BeginTransaction() => Transaction;
        public IDbTransaction BeginTransaction(IsolationLevel il)
        { if (ThrowOnBegin) throw new InvalidOperationException("begin-private-sentinel"); Transaction.Isolation = il; return Transaction; }
        public void ChangeDatabase(string databaseName) { }
        public void Close() { }
        public IDbCommand CreateCommand() => throw new NotSupportedException();
        public void Open() { }
        public void Dispose() { Disposed = true; if (ThrowOnDispose) throw new IOException("dispose-private-sentinel"); }
    }

    internal sealed class ExpedienteFakeTransaction : IDbTransaction
    {
        public bool ThrowOnCommit { get; init; }
        public bool ThrowOnRollback { get; init; }
        public bool ThrowOnDispose { get; init; }
        public bool Disposed { get; private set; }
        public bool Committed { get; private set; }
        public bool RolledBack { get; private set; }
        public IsolationLevel Isolation { get; set; }
        public IDbConnection? Connection => null;
        public IsolationLevel IsolationLevel => Isolation;
        public void Commit()
        {
            if (ThrowOnCommit) throw new InvalidOperationException("commit failure");
            Committed = true;
        }
        public void Rollback() { RolledBack = true; if (ThrowOnRollback) throw new IOException("rollback-private-sentinel"); }
        public void Dispose() { Disposed = true; if (ThrowOnDispose) throw new IOException("dispose-private-sentinel"); }
    }
}
