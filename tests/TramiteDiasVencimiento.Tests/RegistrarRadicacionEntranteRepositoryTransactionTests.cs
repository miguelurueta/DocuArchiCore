using System.Data;
using System.Data.Common;
using MiApp.DTOs.DTOs.GestorDocumental.Sede;
using MiApp.DTOs.DTOs.GestorDocumental.usuario;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.DTOs.DTOs.Utilidades;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RegistrarRadicacionEntranteRepositoryTransactionTests
{
    [Theory]
    [InlineData("RADICACION")]
    [InlineData("Radicacion")]
    [InlineData("RADICACIÓN")]
    [InlineData("RADICACION SIMPLIFICADA")]
    [InlineData("RADICACION INTERNA")]
    [InlineData("RADICACION PUBLICA")]
    [InlineData("RADICACIÓN SIMPLIFICADA")]
    [InlineData("RADICACIÓN INTERNA")]
    [InlineData("RADICACIÓN PUBLICA")]
    public void RegistroLogRespuestalBuilder_ShouldNormalizeModuloRegistroToRadicacion(string moduloRegistro)
    {
        var builder = new RegistroLogRespuestalBuilder();

        var result = builder.Build(
            idRespuesta: 1,
            idUsuarioRadicador: 2,
            idUsuarioGestion: 3,
            ipUsuario: "127.0.0.1",
            moduloRegistro: moduloRegistro,
            userOper: "LUZ.AGUILERA");

        var modulo = result.Campos.Single(c => c.Candidatos.Contains("MODULO_REGISTRO"));
        Assert.Equal("RADICACION", modulo.Valor);
    }

    [Theory]
    [InlineData("WORKFLOW")]
    [InlineData("DOCUARCHI")]
    [InlineData("PRODUCCION")]
    public void RegistroLogRespuestalBuilder_ShouldRejectNonRadicacionModulo(string moduloRegistro)
    {
        var builder = new RegistroLogRespuestalBuilder();

        Assert.Throws<InvalidOperationException>(() => builder.Build(
            idRespuesta: 1,
            idUsuarioRadicador: 2,
            idUsuarioGestion: 3,
            ipUsuario: "127.0.0.1",
            moduloRegistro: moduloRegistro,
            userOper: "LUZ.AGUILERA"));
    }

    [Fact]
    public void RegistroPlantillaBuilder_ShouldPreserveFixedAndWhitelistedDynamicColumns()
    {
        var builder = new RegistroPlantillaBuilder();
        var request = BuildRequest("ENTRANTE");
        request.Destinatario = new DestinatarioRadicacionDto { Destinatario = "DESTINATARIO TEST", id_Remit_Dest_Int = 9 };
        request.Tipo_tramite = new TipoTramiteRadicacionDto { Descripcion = "TRAMITE DIRECTO", tipo_doc_entrante = 302 };
        request.numeroFolios = 3;
        request.Campos =
        [
            new CampoRadicacionDto { NombreCampo = "CampoPersonalizado", Valor = "VALOR OK" },
            new CampoRadicacionDto { NombreCampo = "CampoNoPermitido", Valor = "VALOR NO" }
        ];

        var result = builder.Build(
            request,
            [BuildDetallePlantilla("CampoPersonalizado")],
            BuildBackendParams(),
            idUsuarioRadicador: 55,
            consecutivoRadTexto: "RAD-55",
            consecutivoCodBarraTexto: "COD-55");

        Assert.Contains("Consecutivo_Rad", result.Columns);
        Assert.Contains("Consecutivo_CodBarra", result.Columns);
        Assert.Contains("Usuario_Radicador_id_usuario", result.Columns);
        Assert.Contains("CampoPersonalizado", result.Columns);
        Assert.DoesNotContain("CampoNoPermitido", result.Columns);
        Assert.Equal("RAD-55", result.Parameters.Get<string>("Consecutivo_Rad"));
        Assert.Equal("VALOR OK", result.Parameters.Get<string>("CampoPersonalizado"));
        Assert.Equal("DESTINATARIO BACKEND", result.Parameters.Get<string>("Destinatario_Cor"));
        Assert.Equal(9L, result.Parameters.Get<long>("Destinatario_Externo_id_Dest_Ext"));
        Assert.Equal(123L, result.Parameters.Get<long>("Remit_Dest_Interno_id_Remit_Dest_Int"));
    }

    [Fact]
    public void RegistroPlantillaBuilder_CuandoRemitenteIncluyeIdentificacion_PersisteSoloNombreEnRemitenteCor()
    {
        var builder = new RegistroPlantillaBuilder();
        var request = BuildRequest("ENTRANTE");
        request.Remitente = new RemitenteRadicacionDto
        {
            Nombre = "Miguel Angel Urueta Miranda|9097497",
            id_Dest_Ext = 9097497
        };

        var result = builder.Build(
            request,
            [],
            BuildBackendParams(),
            idUsuarioRadicador: 55,
            consecutivoRadTexto: "RAD-55",
            consecutivoCodBarraTexto: "COD-55");

        Assert.Equal("Miguel Angel Urueta Miranda", result.Parameters.Get<string>("Remitente_Cor"));
    }

    [Fact]
    public void RegistroGeneralBuilder_ShouldPreserveGeneralRegistrationContract()
    {
        var builder = new RegistroGeneralBuilder();

        var result = builder.Build(
            idPlantilla: 100,
            idRadicadoPlantilla: 501,
            nombrePlantilla: "ra_plantilla_100",
            consecutivoRadTexto: "RAD-501",
            consecutivoCodBarraTexto: "COD-501");

        Assert.Equal(100, GetRegistroGeneralValue(result, "id_plantilla"));
        Assert.Equal(501, GetRegistroGeneralValue(result, "id_radicado"));
        Assert.Equal("ra_plantilla_100", GetRegistroGeneralValue(result, "Nombre_Plantilla"));
        Assert.Equal("RAD-501", GetRegistroGeneralValue(result, "consecutivo"));
        Assert.Equal("COD-501", GetRegistroGeneralValue(result, "codbarra"));
        Assert.Equal(0, GetRegistroGeneralValue(result, "flag_flow"));
    }

    [Fact]
    public void RegistroSolicitudRespuestaBuilder_ShouldPreserveResponseRequestContract()
    {
        var builder = new RegistroSolicitudRespuestaBuilder();
        var request = BuildRequest("PQR");
        request.Destinatario = new DestinatarioRadicacionDto { Destinatario = "DESTINATARIO TEST", id_Remit_Dest_Int = 9 };
        request.Tipo_tramite = new TipoTramiteRadicacionDto { Descripcion = "TRAMITE DIRECTO", tipo_doc_entrante = 302 };
        request.FECHALIMITERESPUESTA = "2026-06-20";
        var parametros = BuildBackendParams();
        parametros.RemitDestInterno.Login_Usuario = "operador.test";

        var result = builder.Build(
            request,
            parametros,
            idUsuarioRadicador: 55,
            idUsuarioGestion: 77,
            idRadicadoPlantilla: 501,
            radicadoTexto: "RAD-501");

        Assert.Equal("RAD-501", GetSolicitudRespuestaValue(result, "RADICADO"));
        Assert.Equal("Remitente", GetSolicitudRespuestaValue(result, "DESTINATARIO"));
        Assert.Equal("DESTINATARIO BACKEND", GetSolicitudRespuestaValue(result, "USUARIO_RESPONSABLE"));
        Assert.Equal("TRAMITE DIRECTO", GetSolicitudRespuestaValue(result, "TRAMITE_DOCUMENTO"));
        // SCRUM-485 asigna la solicitud al destinatario; el actor autenticado se conserva en la auditoría.
        Assert.Equal(9L, GetSolicitudRespuestaValue(result, "ID_USER"));
        Assert.Equal(55, GetSolicitudRespuestaValue(result, "id_usuario_radicador"));
        Assert.Equal(7, GetSolicitudRespuestaValue(result, "ID_AREA"));
        Assert.Equal(new DateTime(2026, 6, 20), GetSolicitudRespuestaValue(result, "FECHA_VENCE"));
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTodoOk_ConfirmaCommit()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE", esRelacionado: true),
            55,
            10,
            "DA",
            "127.0.0.1",
            1,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            BuildTipoDocEntrante(302, 100));

        Assert.True(result.success);
        Assert.NotNull(factory.LastConnection);
        Assert.NotNull(factory.LastConnection!.LastTransaction);
        Assert.True(factory.LastConnection.LastTransaction!.Committed);
        Assert.False(factory.LastConnection.LastTransaction.RolledBack);
        Assert.Equal(["Q01", "Q02", "Q03", "Q04", "Q05", "Q06", "Q07"], factory.LastConnection.ExecutedSteps);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoFallaPaso_RealizaRollbackTotal()
    {
        var factory = new FakeDbConnectionFactory { FailOnStep = "Q04" };
        var repository = new RegistrarRadicacionEntranteRepository(factory);

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE", esRelacionado: true),
            55,
            10,
            "DA",
            "127.0.0.1",
            1,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            BuildTipoDocEntrante(302, 100));

        Assert.False(result.success);
        Assert.NotNull(factory.LastConnection);
        Assert.NotNull(factory.LastConnection!.LastTransaction);
        Assert.False(factory.LastConnection.LastTransaction!.Committed);
        Assert.True(factory.LastConnection.LastTransaction.RolledBack);
        Assert.Contains("Q04", result.errors!.OfType<MiApp.DTOs.DTOs.Errors.AppError>().First().Message);
    }

    [Theory]
    [InlineData(false, "PLANTILLA_SELECCION_CAMBIO")]
    [InlineData(true, "PLANTILLA_METADATA_CAMBIO")]
    public async Task RevalidacionContradictoriaRevierteAntesDeConsumoYConservaDiagnostico(bool cambiaTabla, string motivo)
    {
        var factory = new FakeDbConnectionFactory();
        var selector = new Mock<ISystemPlantillaRadicadoR>(MockBehavior.Strict);
        selector.Setup(x => x.RevalidarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, 100,
                It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<string, DireccionPlantillaRadicacion, int, IDbConnection, IDbTransaction, DatabaseOperationDiagnostics>(
                (_, _, _, conexion, transaccion, _) =>
                {
                    Assert.Same(factory.LastConnection, conexion);
                    Assert.Same(factory.LastConnection!.LastTransaction, transaccion);
                    Assert.Equal(IsolationLevel.RepeatableRead, factory.LastConnection.IsolationRequested);
                    Assert.Equal(["Q01"], factory.LastConnection.ExecutedSteps);
                })
            .ReturnsAsync(cambiaTabla
                ? new AppResponses<SystemPlantillaRadicado> { success = true,
                    data = new SystemPlantillaRadicado { id_Plantilla = 100, Nombre_Plantilla_Radicado = "otra_tabla", Tipo_Plantilla = "RADICACION ENTRANTE" } }
                : new AppResponses<SystemPlantillaRadicado> { success = false, data = null!,
                    meta = new AppMeta { Metadata = new Dictionary<string, object?> {
                        ["Operation"] = "revalidate-da-template", ["TechnicalCode"] = motivo } } });
        var repository = new RegistrarRadicacionEntranteRepository(factory, new RegistroPlantillaBuilder(), new RegistroGeneralBuilder(),
            new RegistroSolicitudRespuestaBuilder(), new RegistroLogRespuestalBuilder(), new RegistroEstadoIniciallBuilder(),
            new RegistroRadicacionPolicyService(), selector.Object);

        var result = await repository.RegistrarRadicacionEntranteAsync(BuildRequest("ENTRANTE"), 55, 10, "DA", "127.0.0.1", 1,
            "RADICACION", BuildPlantilla(100), [], BuildBackendParams(), BuildTipoDocEntrante(302, 100));

        Assert.False(result.success);
        Assert.Null(result.data);
        Assert.Equal(motivo, result.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal("revalidate-da-template", result.meta.Metadata["Operation"]);
        Assert.Equal(["Q01"], factory.LastConnection!.ExecutedSteps);
        Assert.True(factory.LastConnection.LastTransaction!.RolledBack);
        Assert.False(factory.LastConnection.LastTransaction.Committed);
        selector.VerifyAll();
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoFallaCommit_NoDevuelveContextoComoAltaConfirmada()
    {
        var factory = new FakeDbConnectionFactory { FailOnStep = "COMMIT" };
        var repository = new RegistrarRadicacionEntranteRepository(factory);
        var tipoDoc = BuildTipoDocEntrante(302, 100);
        tipoDoc.util_tipo_modulo_envio = 2;

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE"), 55, 10, "DA", "127.0.0.1", 1,
            "RADICACION", BuildPlantilla(100), [], BuildBackendParams(), tipoDoc);

        Assert.False(result.success);
        Assert.Null(result.data);
        Assert.Contains("Q08", factory.LastConnection!.ExecutedSteps);
        Assert.False(factory.LastConnection.LastTransaction!.Committed);
        Assert.True(factory.LastConnection.LastTransaction.RolledBack);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTipoPqr_EjecutaQ09()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("PQR"),
            55,
            10,
            "DA",
            "127.0.0.1",
            1,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            BuildTipoDocEntrante(302, 100));

        Assert.True(result.success);
        Assert.NotNull(factory.LastConnection);
        Assert.Equal(
            ["Q01", "Q02", "Q03", "Q05", "Q06", "Q07", "Q09"],
            factory.LastConnection!.ExecutedSteps);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTipoDocNoRequiereRespuesta_NoEjecutaQ06NiQ07()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);
        var tipoDoc = BuildTipoDocEntrante(302, 100);
        tipoDoc.requiere_respuesta = 0;

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE"),
            55,
            10,
            "DA",
            "127.0.0.1",
            1,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            tipoDoc);

        Assert.True(result.success);
        Assert.NotNull(factory.LastConnection);
        Assert.Equal(
            ["Q01", "Q02", "Q03", "Q05"],
            factory.LastConnection!.ExecutedSteps);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTipoModuloEnvioBackendRequiereEstado_EjecutaQ08()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);
        var tipoDoc = BuildTipoDocEntrante(302, 100);
        tipoDoc.util_tipo_modulo_envio = 2;

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE"),
            55,
            10,
            "DA",
            "127.0.0.1",
            1,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            tipoDoc);

        Assert.True(result.success);
        Assert.Contains("Q08", factory.LastConnection!.ExecutedSteps);
        Assert.Equal(1, result.data!.ReturnRegistraRadicacion.IdEstadoRadicado);
        Assert.Equal(1, Assert.IsType<int>(result.data.MetadataOperativa["idEstadoRadicado"]!));
        Assert.Equal(1, factory.LastConnection.LastCommandParameters["tipo_plantilla_radicado"]);
        Assert.True(factory.LastConnection.LastTransaction!.Committed);
        Assert.Equal(302, result.data.ContextoDocumental!.IdTipoTramite);
        Assert.Equal(1, result.data.TipoPlantillaId);
        Assert.Equal(0, result.data.EstadoActual);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTipoModuloEnvioBackendNoRequiereEstado_IgnoraTipoModuloRadicacionRequest()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);
        var tipoDoc = BuildTipoDocEntrante(302, 100);
        tipoDoc.util_tipo_modulo_envio = 1;

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE"),
            55,
            10,
            "DA",
            "127.0.0.1",
            2,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            tipoDoc);

        Assert.True(result.success);
        Assert.DoesNotContain("Q08", factory.LastConnection!.ExecutedSteps);
        Assert.Equal(0, result.data!.ReturnRegistraRadicacion.IdEstadoRadicado);
    }

    [Fact]
    public async Task RegistrarRadicacionEntranteAsync_CuandoTipoModuloEnvioBackendNoExiste_UsaTipoModuloRadicacionComoFallback()
    {
        var factory = new FakeDbConnectionFactory();
        var repository = new RegistrarRadicacionEntranteRepository(factory);
        var tipoDoc = BuildTipoDocEntrante(302, 100);
        tipoDoc.util_tipo_modulo_envio = 0;

        var result = await repository.RegistrarRadicacionEntranteAsync(
            BuildRequest("ENTRANTE"),
            55,
            10,
            "DA",
            "127.0.0.1",
            2,
            "RADICACION",
            BuildPlantilla(100),
            [],
            BuildBackendParams(),
            tipoDoc);

        Assert.True(result.success);
        Assert.Contains("Q08", factory.LastConnection!.ExecutedSteps);
        Assert.Equal(1, result.data!.ReturnRegistraRadicacion.IdEstadoRadicado);
    }

    private static RegistrarRadicacionEntranteRequestDto BuildRequest(string tipoRadicacion, bool esRelacionado = false)
    {
        return new RegistrarRadicacionEntranteRequestDto
        {
            IdPlantilla = 100,
            TipoRadicado = new TipoRadicadoEntradaDto
            {
                TipoRadicacion = tipoRadicacion,
                IdTipoRadicado = 1
            },
            TipoPlantillaRadicado = new TipoPlantillaRadicadoDto { IdTipoPlantillaRdicado = 2, TipoPlantillaRadicado = "INTERNA" },
            ASUNTO = "Asunto",
            Remitente = new RemitenteRadicacionDto { Nombre = "Remitente", id_Dest_Ext = 123 },
            radicadoRelacionados = esRelacionado
                ? [new RadicadoRelacionadoDto { consecutivoRelacionadohijo = "777", idregistroradicadohijo = 0, idplantillahijo = 0 }]
                : []
        };
    }

    private static SystemPlantillaRadicado BuildPlantilla(int idPlantilla)
    {
        return new SystemPlantillaRadicado
        {
            id_Plantilla = idPlantilla,
            Nombre_Plantilla_Radicado = "ra_plantilla_100",
            Tipo_Plantilla = "RADICACION ENTRANTE",
            Fecha_Creacion = DateTime.UtcNow,
            Estado_Plantilla = 1,
            Consecutivo_Rad = 10,
            Consecutivo_CodBarra = 10,
            util_activo_plantilla_flujo = 1,
            Util_activo_plantilla_default_rad_interno = 0,
            util_evalua_periodo_general = 0,
            utill_evalua_periodo_pqr = 0,
            util_evalua_periodo_interno = 0,
            util_evalua_festivo = 0,
            util_tipo_modulo_envio = 0,
            util_consecutivo_general = 0,
            util_default_simple = 0,
            util_estado_pendiente_rad = 0,
            utilIncuyeConsecutivoArea = 0,
            utilConseTipoRad = 0,
            util_default_radicado = 1
        };
    }

    private static ParametrosRadicadosDto BuildBackendParams()
    {
        return new ParametrosRadicadosDto
        {
            NombreAreaRemitdest = new NombreAreaRemitdestDto
            {
                IdArea = 7,
                NombreArea = "AREA TEST",
                NombreRemitente = "DESTINATARIO BACKEND"
            },
            TipoDocEntrante = new TipoDocEntranteParametroDto
            {
                IdTipoDocEntrante = 302,
                DescripcionDoc = "TRAMITE TEST"
            },
            IdSedeNombre = new IdSedeNombreDto
            {
                IdSede = 4,
                NombreSede = "SEDE TEST"
            }
        };
    }

    private static TipoDocEntrante BuildTipoDocEntrante(int idTipoDocEntrante, int idPlantilla)
    {
        return new TipoDocEntrante
        {
            id_Tipo_Doc_Entrante = idTipoDocEntrante,
            Descripcion_Doc = "TRAMITE TEST",
            system_plantilla_radicado_id_plantilla = idPlantilla,
            estado_tipo_documento = 1,
            flow_tipo = 1,
            requiere_respuesta = 1,
            codigo_gabinete_workflow = 1,
            resp_correo_fisico_electronico = 1,
            id_ruta = 1,
            tipo_tramite = 1,
            estado_ruta_open_close = 1,
            obliga_exp_radicado = 0,
            activo_modulo_respuesta = 1,
            util_tipo_modulo_envio = 1,
            util_producion_documental = 0,
            util_envio_correo_certificado = 0,
            util_firma_digital_protocolo_respuesta = 0,
            util_agrega_digital_protocolo_respuesta = 0,
            tipo_tramite_entrante_saliente = 1,
            wf_copia_doc_expediente_actualiza_exped_gabinete = 0,
            wf_auto_vincula_doc_expediente_actualiza_exped_gabinete = 0,
            wf_copia_doc_expediente_produc_actualiza_exped_gabinete = 0,
            util_auto_vincula_migracion = 0,
            id_gabinete = 1,
            util_radicacion_simple = 1,
            util_nivel_padre_auto_vincula = 0,
            util_opcion_auto_vincula = 0,
            util_Estado_Crea_ExpedienteSII = 0,
            util_Estado_Multiple_expedienteSII = 0
        };
    }

    private static DetallePlantillaRadicado BuildDetallePlantilla(string campo)
    {
        return new DetallePlantillaRadicado
        {
            System_Plantilla_Radicado_id_Plantilla = 100,
            Campo_Plantilla = campo,
            Tipo_Campo = "text",
            Comportamiento_Campo = "index",
            Alias_Campo = campo,
            Orden_Campo = 1,
            Estado_Campo = 1,
            Descripcion_Campo = campo,
            Campo_Obligatorio = 0,
            Campo_rad_interno = 1,
            Campo_rad_externo = 1,
            Campo_rad_simple = 1,
            tam_campo = 100,
            id_detalle_plantilla_radicado = 1,
            TagSesion = "TEST"
        };
    }

    private static object? GetRegistroGeneralValue(RegistroGeneralBuildResult result, string candidate)
    {
        return result.Campos.Single(c => c.Candidatos.Contains(candidate)).Valor;
    }

    private static object? GetSolicitudRespuestaValue(RegistroSolicitudRespuestaBuildResult result, string candidate)
    {
        return result.Campos.Single(c => c.Candidatos.Contains(candidate)).Valor;
    }

    private sealed class FakeDbConnectionFactory : IDbConnectionFactory
    {
        public string? FailOnStep { get; set; }
        public FakeDbConnection? LastConnection { get; private set; }

        public IDbConnection GetOpenConnection(string? dbAlias = null)
        {
            LastConnection = new FakeDbConnection(FailOnStep);
            LastConnection.Open();
            return LastConnection;
        }

        public Task<IDbConnection> GetOpenConnectionAsync(string? dbAlias = null)
        {
            LastConnection = new FakeDbConnection(FailOnStep);
            LastConnection.Open();
            return Task.FromResult<IDbConnection>(LastConnection);
        }

        public string ProviderBsd() => "fake";

        public IEnumerable<string> GetAvailableAliases() => ["da"];
    }

    private sealed class FakeDbConnection : DbConnection
    {
        private readonly string? _failOnStep;
        private ConnectionState _state = ConnectionState.Closed;

        public FakeDbConnection(string? failOnStep)
        {
            _failOnStep = failOnStep;
        }

        public List<string> ExecutedSteps { get; } = [];
        public Dictionary<string, object?> LastCommandParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
        public FakeDbTransaction? LastTransaction { get; private set; }
        public IsolationLevel IsolationRequested { get; private set; }

        public override string ConnectionString { get; set; } = "fake";
        public override string Database => "fake";
        public override string DataSource => "fake";
        public override string ServerVersion => "1.0";
        public override ConnectionState State => _state;

        public override void Open() => _state = ConnectionState.Open;
        public override void Close() => _state = ConnectionState.Closed;
        public override void ChangeDatabase(string databaseName) { }

        protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
        {
            IsolationRequested = isolationLevel;
            LastTransaction = new FakeDbTransaction(this, _failOnStep == "COMMIT");
            return LastTransaction;
        }

        protected override DbCommand CreateDbCommand()
        {
            return new FakeDbCommand(this, _failOnStep);
        }
    }

    private sealed class FakeDbTransaction : DbTransaction
    {
        private readonly DbConnection _connection;
        private readonly bool _fallarCommit;

        public FakeDbTransaction(DbConnection connection, bool fallarCommit)
        {
            _connection = connection;
            _fallarCommit = fallarCommit;
        }

        public bool Committed { get; private set; }
        public bool RolledBack { get; private set; }

        public override IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;
        protected override DbConnection DbConnection => _connection;

        public override void Commit()
        {
            if (_fallarCommit) throw new InvalidOperationException("Fallo de commit del fixture sintético.");
            Committed = true;
        }
        public override void Rollback() => RolledBack = true;
    }

    private sealed class FakeDbCommand : DbCommand
    {
        private readonly FakeDbConnection _connection;
        private readonly string? _failOnStep;
        private readonly FakeDbParameterCollection _parameters = new();

        public FakeDbCommand(FakeDbConnection connection, string? failOnStep)
        {
            _connection = connection;
            _failOnStep = failOnStep;
        }

        public override string CommandText { get; set; } = string.Empty;
        public override int CommandTimeout { get; set; }
        public override CommandType CommandType { get; set; } = CommandType.Text;
        public override bool DesignTimeVisible { get; set; }
        public override UpdateRowSource UpdatedRowSource { get; set; }

        protected override DbConnection DbConnection
        {
            get => _connection;
            set { }
        }

        protected override DbParameterCollection DbParameterCollection => _parameters;

        protected override DbTransaction? DbTransaction { get; set; }

        public override void Cancel() { }
        public override object? ExecuteScalar()
        {
            var stepName = ExtractStepName(CommandText);
            if (string.Equals(stepName, _failOnStep, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Fallo simulado en paso {stepName}");
            }

            if (CommandText.Contains("SELECT 1", StringComparison.OrdinalIgnoreCase)
                && CommandText.Contains("FROM tipo_doc_entrante", StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            if (CommandText.Contains("SELECT Descripcion_Doc", StringComparison.OrdinalIgnoreCase)
                && CommandText.Contains("FROM tipo_doc_entrante", StringComparison.OrdinalIgnoreCase))
            {
                return "TRAMITE";
            }

            if (!string.IsNullOrWhiteSpace(stepName))
            {
                _connection.ExecutedSteps.Add(stepName);
                CaptureParameters(stepName);
            }

            return stepName == "Q01" ? 10 : 1;
        }

        public override int ExecuteNonQuery()
        {
            var stepName = ExtractStepName(CommandText);
            if (string.Equals(stepName, _failOnStep, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Fallo simulado en paso {stepName}");
            }

            if (!string.IsNullOrWhiteSpace(stepName))
            {
                _connection.ExecutedSteps.Add(stepName);
                CaptureParameters(stepName);
            }

            return 1;
        }

        protected override DbParameter CreateDbParameter() => new FakeDbParameter();
        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
        {
            if (CommandText.Contains("UPPER(TRIM(Tipo_Plantilla))", StringComparison.OrdinalIgnoreCase))
            {
                var seleccion = new DataTable();
                seleccion.Columns.Add("id_Plantilla", typeof(int));
                seleccion.Columns.Add("Nombre_Plantilla_Radicado", typeof(string));
                seleccion.Columns.Add("Tipo_Plantilla", typeof(string));
                seleccion.Columns.Add("Estado_Plantilla", typeof(int));
                seleccion.Columns.Add("util_default_radicado", typeof(int));
                seleccion.Rows.Add(100, "ra_plantilla_100", "RADICACION ENTRANTE", 1, 1);
                return seleccion.CreateDataReader();
            }
            if (CommandText.Contains("FROM system_plantilla_radicado", StringComparison.OrdinalIgnoreCase)
                && CommandText.Contains("FOR UPDATE", StringComparison.OrdinalIgnoreCase))
            {
                var plantilla = new DataTable();
                plantilla.Columns.Add("id_Plantilla", typeof(int));
                plantilla.Rows.Add(100);
                return plantilla.CreateDataReader();
            }
            if (CommandText.Contains("SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion", StringComparison.OrdinalIgnoreCase))
            {
                var activos = new DataTable();
                activos.Columns.Add("id_estado_radicado", typeof(long));
                return activos.CreateDataReader();
            }
            var stepName = ExtractStepName(CommandText);
            if (string.Equals(stepName, _failOnStep, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Fallo simulado en paso {stepName}");
            }

            if (!string.IsNullOrWhiteSpace(stepName))
            {
                _connection.ExecutedSteps.Add(stepName);
                CaptureParameters(stepName);
            }

            if (CommandText.Contains("FROM ra_registro_general_radicacion WHERE", StringComparison.OrdinalIgnoreCase))
            {
                var identidad = new DataTable();
                identidad.Columns.Add("Plantilla", typeof(int)); identidad.Columns.Add("Documento", typeof(int));
                identidad.Columns.Add("Tabla", typeof(string)); identidad.Columns.Add("Consecutivo", typeof(string));
                identidad.Rows.Add(100, 777, "ra_plantilla_100", "777");
                return identidad.CreateDataReader();
            }
            if (CommandText.Contains("SELECT id_Radicado FROM", StringComparison.OrdinalIgnoreCase))
            {
                var documento = new DataTable(); documento.Columns.Add("id_Radicado", typeof(int)); documento.Rows.Add(777);
                return documento.CreateDataReader();
            }
            if (CommandText.Contains("information_schema.columns", StringComparison.OrdinalIgnoreCase))
            {
                var schemaTable = new DataTable();
                schemaTable.Columns.Add("COLUMN_NAME", typeof(string));

                string[] columns =
                [
                    "ID_PLANTILLA_RADICACION_PADRE", "ID_RADICADO_PLANTILLA_PADRE", "ID_RADICADO_GENERAL_PADRE",
                    "ID_PLANTILLA_RADICACION_HIJO", "ID_RADICADO_PLANTILLA_HIJO", "ID_RADICADO_GENERAL_HIJO",
                    "system_plantilla_radicado_id_plantilla",
                    "id_radicado_plantilla",
                    "nombre_plantilla",
                    "consecutivo",
                    "codbarra",
                    "flag_flow",
                    "id_usuario_responsable",
                    "asunto",
                    "tipo_radicacion",
                    "fecha_registro_utc",
                    "id_respuesta",
                    "id_usuario",
                    "desc_operacion",
                    "fecha_operacion_utc",
                    "id_radicado",
                    "consecutivo_radicado",
                    "estado",
                    "remitente",
                    "id_usuario_radicado",
                    "id_tarea_workflow",
                    "tipo_doc_entrante_id_Tipo_Doc_Entrante",
                    "tipo_plantilla_radicado",
                    "log_error_wf_asing"
                ];

                foreach (var column in columns)
                {
                    schemaTable.Rows.Add(column);
                }

                return schemaTable.CreateDataReader();
            }

            var table = new DataTable();
            table.Columns.Add("ConsecutivoRad", typeof(int));
            table.Columns.Add("ConsecutivoCodBarra", typeof(int));
            table.Rows.Add(10, 10);
            return table.CreateDataReader();
        }
        public override void Prepare() { }

        private static string ExtractStepName(string commandText)
        {
            if (string.IsNullOrWhiteSpace(commandText))
            {
                return string.Empty;
            }

            var markers = new[] { "Q01", "Q02", "Q03", "Q04", "Q05", "Q06", "Q07", "Q08", "Q09" };
            foreach (var marker in markers)
            {
                if (commandText.Contains(marker, StringComparison.OrdinalIgnoreCase))
                {
                    return marker;
                }
            }

            return string.Empty;
        }

        private void CaptureParameters(string stepName)
        {
            if (!string.Equals(stepName, "Q08", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _connection.LastCommandParameters.Clear();
            foreach (DbParameter parameter in _parameters)
            {
                var name = parameter.ParameterName.TrimStart('@');
                _connection.LastCommandParameters[name] = parameter.Value;
            }
        }
    }

    private sealed class FakeDbParameter : DbParameter
    {
        public override DbType DbType { get; set; }
        public override ParameterDirection Direction { get; set; } = ParameterDirection.Input;
        public override bool IsNullable { get; set; }
        public override string ParameterName { get; set; } = string.Empty;
        public override string SourceColumn { get; set; } = string.Empty;
        public override object? Value { get; set; }
        public override bool SourceColumnNullMapping { get; set; }
        public override int Size { get; set; }
        public override void ResetDbType() { }
    }

    private sealed class FakeDbParameterCollection : DbParameterCollection
    {
        private readonly List<DbParameter> _items = [];

        public override int Count => _items.Count;
        public override object SyncRoot => ((System.Collections.ICollection)_items).SyncRoot;

        public override int Add(object value)
        {
            _items.Add((DbParameter)value);
            return _items.Count - 1;
        }

        public override void AddRange(Array values)
        {
            foreach (var value in values)
            {
                Add(value!);
            }
        }

        public override void Clear() => _items.Clear();
        public override bool Contains(object value) => _items.Contains((DbParameter)value);
        public override bool Contains(string value) => _items.Any(p => MatchesName(p, value));
        public override void CopyTo(Array array, int index) => ((System.Collections.ICollection)_items).CopyTo(array, index);
        public override System.Collections.IEnumerator GetEnumerator() => _items.GetEnumerator();

        public override int IndexOf(object value) => _items.IndexOf((DbParameter)value);
        public override int IndexOf(string parameterName) => _items.FindIndex(p => MatchesName(p, parameterName));

        public override void Insert(int index, object value) => _items.Insert(index, (DbParameter)value);
        public override void Remove(object value) => _items.Remove((DbParameter)value);
        public override void RemoveAt(int index) => _items.RemoveAt(index);

        public override void RemoveAt(string parameterName)
        {
            var index = IndexOf(parameterName);
            if (index >= 0)
            {
                _items.RemoveAt(index);
            }
        }

        protected override DbParameter GetParameter(int index) => _items[index];
        protected override DbParameter GetParameter(string parameterName) => _items[IndexOf(parameterName)];

        protected override void SetParameter(int index, DbParameter value) => _items[index] = value;

        protected override void SetParameter(string parameterName, DbParameter value)
        {
            var index = IndexOf(parameterName);
            if (index >= 0)
            {
                _items[index] = value;
                return;
            }

            _items.Add(value);
        }

        public DbParameter? GetByAnyName(string parameterName)
        {
            return _items.FirstOrDefault(p => MatchesName(p, parameterName));
        }

        private static bool MatchesName(DbParameter parameter, string expected)
        {
            var name = parameter.ParameterName?.TrimStart('@', ':', '?') ?? string.Empty;
            var target = expected.TrimStart('@', ':', '?');
            return string.Equals(name, target, StringComparison.OrdinalIgnoreCase);
        }
    }
}

