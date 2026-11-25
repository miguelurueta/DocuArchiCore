using System.Data;
using System.Security.Claims;
using Dapper;
using DocuArchiCore.Abstractions.Security;
using MiApp.DTOs.DTOs.Autenticacion;
using MiApp.Models.Account;
using MiApp.Models.Models.Docuarchi.Usuario;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Workflow.Usuario;
using MiApp.Repositorio.Account;
using MiApp.Repository.DataAccess;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Docuarchi.Usuario;
using MiApp.Repository.Repositorio.GestorDocumental.usuario;
using MiApp.Repository.Repositorio.Radicador.Usuario;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Repository.Repositorio.Workflow.Usuario;
using MiApp.Services.Service.Autenticacion;
using MiApp.Services.Service.Docuarchi.Inicio;
using MiApp.Services.Service.GestorDocumental.Inicio;
using MiApp.Services.Service.Radicacion.Inicio;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Inicio;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionInicioSesionMySqlTests
{
    [DockerRequiredFact]
    public async Task Perfiles_persistidos_se_releen_al_iniciar_modulo_y_JWT_reemitido_refleja_solo_los_flags_actuales()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var limite = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(limite.Token);
        var cadena = contenedor.GetConnectionString();
        using var configuracion = new MySqlConnection(cadena);
        await configuracion.OpenAsync();
        await configuracion.ExecuteAsync("CREATE TABLE permisos_usuario_workflow (idPermisos_Usuario_Workflow INT PRIMARY KEY, Usuario_Workflow_idU_suario INT, Seleccion_Manual INT DEFAULT 1, UTIL_WF_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0) ENGINE=InnoDB; CREATE TABLE perfilar_usuario_radicador (Usuario_Radicador_id_usuario INT PRIMARY KEY, Permiso_Radicado INT DEFAULT 1, UTIL_RA_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0) ENGINE=InnoDB; CREATE TABLE remit_dest_interno_perfil_produccion (id_perfil_produccion INT PRIMARY KEY, remit_dest_interno_idremit_dest_interno INT, UTIL_PR_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 0, UTIL_MIGRA_UPDATE_TIPOLOGIA INT NOT NULL DEFAULT 1) ENGINE=InnoDB; INSERT INTO permisos_usuario_workflow (idPermisos_Usuario_Workflow,Usuario_Workflow_idU_suario) VALUES (1,71),(2,93); INSERT INTO perfilar_usuario_radicador (Usuario_Radicador_id_usuario) VALUES (81),(93); INSERT INTO remit_dest_interno_perfil_produccion (id_perfil_produccion,remit_dest_interno_idremit_dest_interno) VALUES (1,93),(2,71)");

        // Los IDs ajenos tienen permisos: no deben concederse por confundir identidad GD con WF/RA.
        await configuracion.ExecuteAsync("UPDATE permisos_usuario_workflow SET UTIL_WF_UPDATE_TIPOLOGIA=1 WHERE Usuario_Workflow_idU_suario=93; UPDATE perfilar_usuario_radicador SET UTIL_RA_UPDATE_TIPOLOGIA=1 WHERE Usuario_Radicador_id_usuario=93; UPDATE remit_dest_interno_perfil_produccion SET UTIL_PR_UPDATE_TIPOLOGIA=1 WHERE remit_dest_interno_idremit_dest_interno=71");
        var aliasLeidos = new List<string?>();
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        fabrica.Setup(x => x.GetOpenConnectionAsync(It.IsAny<string?>())).Returns(async (string? alias) =>
        {
            aliasLeidos.Add(alias);
            Assert.Contains(alias, new[] { "DA-SINTETICO", "WF-SINTETICO" });
            var conexion = new MySqlConnection(cadena);
            await conexion.OpenAsync();
            return (IDbConnection)conexion;
        });
        var motor = new DapperCrudEngine(fabrica.Object);
        var modulo = CrearModulo("DA-SINTETICO");
        var modulos = new Mock<IGestorModuloR>(MockBehavior.Strict);
        modulos.Setup(x => x.SolicitaEstructuraConexionModuloTipo("GESTOR DOCUMENTAL"))
            .ReturnsAsync(new AppResponse<GestorModulo> { Success = true, Data = modulo });
        modulos.Setup(x => x.SolicitaEstructuraModuloDefaultWorkflowGestor(5))
            .ReturnsAsync(new AppResponse<GestorModulo> { Success = true, Data = CrearModulo("WF-SINTETICO") });
        var diagramador = new Mock<IWfPerfilDiagramadorR>(MockBehavior.Strict);
        diagramador.Setup(x => x.SolicitaPermisosClaimPerfilUsuarioWorkflow(71, "WF-SINTETICO"))
            .ReturnsAsync(new AppResponse<WfPerfilDiagramador> { Success = true, Data = new() });
        var usuariosDa = new Mock<IUsuariosDAR>(MockBehavior.Strict);
        usuariosDa.Setup(x => x.SolicitaEstructuraIdUsuarioDocuarchi(91, "DA-SINTETICO"))
            .ReturnsAsync(new AppResponse<UsuariosDA> { Success = true, Data = new() });
        var administracion = new Mock<IAdministracionClaimsProvider>(MockBehavior.Strict);
        administracion.Setup(x => x.BuildAsync(93, "DA-SINTETICO")).ReturnsAsync(Array.Empty<Claim>());
        var orquestador = new PermissionClaimsOrchestrator(new(), new(), new(), new(), administracion.Object);
        var inicio = new InicioModuloGestorL(
            new RemitDestInternoPerfilProduccionR(motor, Mock.Of<ISesionGestionDocumental>()), modulos.Object,
            Mock.Of<IIncioModuloWorkflowL>(), Mock.Of<IInicioModuloDocuarchiL>(), Mock.Of<IInicioModuloRadicacionL>(),
            Mock.Of<ISesionActual>(), Mock.Of<ISesionGestionDocumental>(),
            new PermisosUsuarioWorkflowR(motor, Mock.Of<ISesionWorkflow>()), diagramador.Object,
            new PerfilarUsuarioRadicadorR(motor, Mock.Of<ISesionRadicacion>()), usuariosDa.Object, orquestador);
        var actor = new RemitDestInterno
        {
            Id_Remit_Dest_Int = 93, Relacion_Workflow = 71, Relacion_Id_Usuario_Radicacion = 81, Relacion_Da = 91,
            Nombre_Remitente = "Actor sintético", Cargo_Remite = "", Login_Usuario = "actor-sintetico", Pasw_Usuario = "",
            Correo_Electronico = "", Telefono_Usuario = "", Firma_Usuario = [], Pasw_Encript = "",
            Relacion_Workflow_Login = "", Relacion_Da_Login = "", Relacion_Login_Radicacion = "",
            Identificacion = "", Direccion = "", Relacion_Workflow_Login_Extend = ""
        };
        var ajustesJwt = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = new string('x', 64), ["Jwt:Minutes"] = "5",
            ["Jwt:Issuer"] = "fixture-scrum500", ["Jwt:Audience"] = "fixture-scrum500"
        }).Build();
        var tokens = new TokenService(ajustesJwt);
        var capacidades = new[] { "wf.documentos.cambiar-tipologia", "ra.documentos.cambiar-tipologia", "gd.produccion.documentos.cambiar-tipologia" };
        string? tokenAnterior = null;
        foreach (var flags in new[] { (0, 0, 0), (1, 0, 0), (0, 1, 0), (0, 0, 1), (1, 1, 1), (0, 0, 0) })
        {
            using (var asignacion = configuracion.BeginTransaction())
            {
                await configuracion.ExecuteAsync("UPDATE permisos_usuario_workflow SET UTIL_WF_UPDATE_TIPOLOGIA=@wf WHERE Usuario_Workflow_idU_suario=71; UPDATE perfilar_usuario_radicador SET UTIL_RA_UPDATE_TIPOLOGIA=@ra WHERE Usuario_Radicador_id_usuario=81; UPDATE remit_dest_interno_perfil_produccion SET UTIL_PR_UPDATE_TIPOLOGIA=@pr WHERE remit_dest_interno_idremit_dest_interno=93", new { wf = flags.Item1, ra = flags.Item2, pr = flags.Item3 }, asignacion);
                asignacion.Commit();
            }
            aliasLeidos.Clear();
            var resultado = await inicio.IniciaModuloGestorToken(actor, "DA-SINTETICO", 5);
            Assert.True(resultado.Success, resultado.Message);
            Assert.Equal(new[] { "DA-SINTETICO", "WF-SINTETICO", "DA-SINTETICO" }, aliasLeidos);
            var permisos = resultado.Data.Select(x => x.Value).ToList();
            var usuario = new UsuarioAutenticadoDTO
            {
                usuarioId = 93, login = "actor-sintetico", nombre = "Actor sintético", IdUsuarioWorkflow = 71,
                IdUsuarioRadicador = 81, IdUsuarioDa = 91, defaulaliaswf = "WF-SINTETICO", permisos = permisos
            };
            var token = tokens.CrearToken(1, modulo, usuario).token;
            var principal = tokens.ValidarToken(token);
            Assert.NotNull(principal);
            Assert.True(principal.Identity!.IsAuthenticated);
            var contexto = new DefaultHttpContext { User = principal };
            var consumidor = new CurrentUserService(new HttpContextAccessor { HttpContext = contexto });
            Assert.Equal(flags.Item1 == 1, consumidor.HasPermission(capacidades[0]));
            Assert.Equal(flags.Item2 == 1, consumidor.HasPermission(capacidades[1]));
            Assert.Equal(flags.Item3 == 1, consumidor.HasPermission(capacidades[2]));
            Assert.True(consumidor.HasPermission("gd.mig.update.tipologia"));
            Assert.Equal("71", consumidor.GetClaimValue("IdUsuarioWorkflow"));
            Assert.Equal("81", consumidor.GetClaimValue("IdUsuarioRadicador"));
            Assert.Equal("DA-SINTETICO", consumidor.Alias);
            if (flags == (1, 1, 1)) tokenAnterior = token;
        }
        // Revocar en BD no altera un JWT emitido previamente; la reemisión vuelve a leer los tres perfiles.
        Assert.NotNull(tokenAnterior);
        var anterior = tokens.ValidarToken(tokenAnterior!);
        Assert.NotNull(anterior);
        Assert.All(capacidades, permiso => Assert.Contains(anterior!.Claims, x => x.Type == "perm" && x.Value == permiso));
        administracion.Verify(x => x.BuildAsync(93, "DA-SINTETICO"), Times.Exactly(6));
    }

    private static GestorModulo CrearModulo(string alias) => new()
    {
        ID_MODULO = 5, NOMBRE_MODULO = "GESTOR DOCUMENTAL", IP_SERVER_MODULO = "", DB_NAME_MODULO = "",
        USER_DBMS_MODULO = "", PASW_DBMS_MODULO = "", TYPE_DBMS_MODULO = "MYSQL", ESTADO_MODULO = 1,
        DESCRIPCION_MODULO = "Fixture aislado", VERSION_MODULO = "fixture", URL_WEB_SERVICE = "",
        USER_WEB_SERVICE = "", PASW_WEB_SERVICE = "", TIPO_MODULO = "GESTOR DOCUMENTAL", defaultDbAlias = alias
    };
}
