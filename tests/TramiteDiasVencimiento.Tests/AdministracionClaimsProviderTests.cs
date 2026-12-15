using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.DataAccess;
using Moq;
using System.Security.Claims;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AdministracionClaimsProviderTests
{
    [StorageProcessingMySqlFact]
    public async Task Capacidades_reales_MySql_respetan_todos_los_estados_activos_y_fallan_cerradas_sin_catalogo()
    {
        await using var basePrueba = await StorageProcessingDispatchRepositoryTests.DispatchDb.Create();
        foreach (var sql in new[]
        {
            "CREATE TABLE adm_usuario_perfil(id_Remit_Dest_Int INT UNSIGNED,id_perfil INT UNSIGNED,activo TINYINT) ENGINE=InnoDB",
            "CREATE TABLE adm_perfil(id_perfil INT UNSIGNED PRIMARY KEY,activo TINYINT) ENGINE=InnoDB",
            "CREATE TABLE adm_perfil_permiso(id_perfil INT UNSIGNED,id_permiso INT UNSIGNED,activo TINYINT,PRIMARY KEY(id_perfil,id_permiso)) ENGINE=InnoDB",
            "CREATE TABLE adm_permiso(id_permiso INT UNSIGNED PRIMARY KEY,codigo VARCHAR(120),activo TINYINT) ENGINE=InnoDB",
            "INSERT INTO adm_usuario_perfil VALUES(27,1,1)", "INSERT INTO adm_perfil VALUES(1,1)",
            "INSERT INTO adm_perfil_permiso VALUES(1,1,1),(1,2,1),(1,3,1)"
        }) await basePrueba.Execute(sql);
        string[] esperados = [PermisosAdministrativosProcesamientoAlmacenamiento.Consultar,
            PermisosAdministrativosProcesamientoAlmacenamiento.Configurar, PermisosAdministrativosProcesamientoAlmacenamiento.Operar];
        for (var indice = 0; indice < esperados.Length; indice++)
            await basePrueba.Execute("INSERT INTO adm_permiso(id_permiso,codigo,activo) VALUES(@id,@codigo,1)", new { id = indice + 1, codigo = esperados[indice] });
        var conexiones = new AgentContext430Fixture.LocalFactory(new(StringComparer.OrdinalIgnoreCase) { ["DA"] = basePrueba.Connection });
        var repositorio = new RbacPermissionRepository(new DapperCrudEngine(conexiones));
        var proveedor = BuildProvider(new RbacPermissionService(repositorio));
        var emitidos = await proveedor.BuildAsync(27, "DA");
        Assert.Equal(esperados.OrderBy(valor => valor, StringComparer.Ordinal), emitidos.Select(claim => claim.Value).OrderBy(valor => valor, StringComparer.Ordinal));
        Assert.All(emitidos, claim => Assert.Equal("perm", claim.Type));
        foreach (var tabla in new[] { "adm_usuario_perfil", "adm_perfil", "adm_perfil_permiso", "adm_permiso" })
        {
            await basePrueba.Execute("UPDATE " + tabla + " SET activo=0"); // Identificadores cerrados del fixture propio.
            Assert.Empty(await proveedor.BuildAsync(27, "DA"));
            await basePrueba.Execute("UPDATE " + tabla + " SET activo=1");
            Assert.Equal(3, (await proveedor.BuildAsync(27, "DA")).Count);
        }
        await basePrueba.Execute("DROP TABLE adm_permiso");
        Assert.False((await repositorio.ResolveEffectivePermissionsAsync(27, "DA")).SourceAvailable);
        Assert.Empty(await proveedor.BuildAsync(27, "DA"));
    }

    [Theory]
    [InlineData(PermisosAdministrativosProcesamientoAlmacenamiento.Consultar)]
    [InlineData(PermisosAdministrativosProcesamientoAlmacenamiento.Configurar)]
    [InlineData(PermisosAdministrativosProcesamientoAlmacenamiento.Operar)]
    public async Task Capacidades_de_procesamiento_se_emiten_como_perm_canonico_sin_duplicados(string permiso)
    {
        var rbac = new Mock<IRbacPermissionService>(MockBehavior.Strict);
        rbac.Setup(x => x.ResolveEffectivePermissionsAsync(27, "DA")).ReturnsAsync(new EffectivePermissionsResolutionDto
        {
            SourceAvailable = true,
            Permissions = [new EffectivePermissionDto { Code = permiso }, new EffectivePermissionDto { Code = permiso },
                new EffectivePermissionDto { Code = permiso.ToLowerInvariant() }, new EffectivePermissionDto { Code = "gd.manager.configuracion" }]
        });
        var claims = await BuildProvider(rbac.Object).BuildAsync(27, " DA ");
        var claim = Assert.Single(claims);
        Assert.Equal("perm", claim.Type); Assert.Equal(permiso, claim.Value);
        rbac.VerifyAll();
    }

    [Fact]
    public async Task BuildAsync_emits_distinct_active_administrative_permissions_only()
    {
        var rbac = new Mock<IRbacPermissionService>();
        rbac.Setup(x => x.ResolveEffectivePermissionsAsync(27, "DA"))
            .ReturnsAsync(new EffectivePermissionsResolutionDto
            {
                SourceAvailable = true,
                Permissions =
                [
                    new EffectivePermissionDto { Code = "ADM_MENU_VER" },
                    new EffectivePermissionDto { Code = "ADM_MENU_VER" },
                    new EffectivePermissionDto { Code = "ADM_CTX_HIST_CONSULTA" },
                    new EffectivePermissionDto { Code = "gcor.ctxhist.index.operar" },
                    new EffectivePermissionDto { Code = "adm_menu_ver" }
                ]
            });
        var provider = BuildProvider(rbac.Object);

        var claims = await provider.BuildAsync(27, " DA ");

        Assert.Equal(
            ["ADM_CTX_HIST_CONSULTA", "ADM_MENU_VER"],
            claims.Select(x => x.Value).OrderBy(x => x, StringComparer.Ordinal));
        Assert.All(claims, claim => Assert.Equal("perm", claim.Type));
    }

    [Fact]
    public async Task BuildAsync_when_rbac_source_is_unavailable_fails_closed_without_legacy_impact()
    {
        var rbac = new Mock<IRbacPermissionService>();
        rbac.Setup(x => x.ResolveEffectivePermissionsAsync(27, "DA"))
            .ReturnsAsync(new EffectivePermissionsResolutionDto { SourceAvailable = false, Permissions = [] });
        var provider = BuildProvider(rbac.Object);

        var claims = await provider.BuildAsync(27, "DA");

        Assert.Empty(claims);
    }

    [Fact]
    public async Task Permission_orchestrator_preserves_legacy_claims_and_adds_administrative_claims()
    {
        var administrativeProvider = new Mock<IAdministracionClaimsProvider>();
        administrativeProvider.Setup(x => x.BuildAsync(27, "DA"))
            .ReturnsAsync(
            [
                new Claim("perm", "ADM_MENU_VER"),
                new Claim("perm", "ADM_MENU_VER")
            ]);
        var orchestrator = new PermissionClaimsOrchestrator(
            new GestionDocumentalClaimsBuilder(),
            new WorkflowClaimsBuilder(),
            new WorkflowDiagramadorClaimsBuilder(),
            new RadicacionClaimsBuilder(),
            administrativeProvider.Object);

        var claims = await orchestrator.BuildAsync(
            new MiApp.Models.Models.GestorDocumental.usuario.RemitDestInternoPerfilProduccion { Manager_Produccion = 1 },
            null,
            null,
            null,
            27,
            "DA");

        Assert.Contains(claims, claim => claim.Value == DocuArchiPermissionsGD.GA_MANAGER_PRODUCCION);
        Assert.Single(claims, claim => claim.Value == "ADM_MENU_VER");
    }

    private static AdministracionClaimsProvider BuildProvider(IRbacPermissionService rbacPermissionService) => new(
        rbacPermissionService,
        new HttpContextAccessor { HttpContext = new DefaultHttpContext() },
        NullLogger<AdministracionClaimsProvider>.Instance);
}
