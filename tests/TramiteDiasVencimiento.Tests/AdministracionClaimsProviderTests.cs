using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using System.Security.Claims;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AdministracionClaimsProviderTests
{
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
