using AutoMapper;
using DocuArchiCore.Abstractions.Security;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;
using MiApp.Models.Models.Home.Menu;
using MiApp.Repository.Repositorio.Home.Menu;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Services.Service.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Home.Menu;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AdministracionMenuRbacTests
{
    [Fact]
    public async Task FiltraEstructuraPermisosMenuPrincipal_without_administrative_permission_hides_protected_node_and_empty_ancestor()
    {
        var currentUser = CreateCurrentUser([]);
        var rbac = CreateRbacService(new MenuPermissionResolutionDto
        {
            SourceAvailable = true,
            ProtectedMenuIds = new HashSet<uint> { 101 },
            Requirements =
            [
                new MenuPermissionRequirementDto
                {
                    MenuId = 101,
                    PermissionCode = "ADM_CTX_HIST_CONSULTA"
                }
            ]
        });
        var service = CreateMenuService(currentUser.Object, rbac.Object);

        var result = await service.FiltraEstructuraPermisosMenuPrincipal(
            "GESTOR DOCUMENTAL",
            27,
            CreateAdministrativeMenu(),
            "DA");

        Assert.True(result.Success);
        var menu = Assert.IsType<List<RaMenuPrincipal>>(result.Data);
        Assert.Equal([1], menu.Select(node => node.IdMenuPrincipal));
    }

    [Fact]
    public async Task FiltraEstructuraPermisosMenuPrincipal_with_child_permission_preserves_administrative_ancestor()
    {
        var currentUser = CreateCurrentUser(["ADM_CTX_HIST_CONSULTA"]);
        var rbac = CreateRbacService(new MenuPermissionResolutionDto
        {
            SourceAvailable = true,
            ProtectedMenuIds = new HashSet<uint> { 101 },
            Requirements =
            [
                new MenuPermissionRequirementDto
                {
                    MenuId = 101,
                    PermissionCode = "ADM_CTX_HIST_CONSULTA"
                }
            ]
        });
        var service = CreateMenuService(currentUser.Object, rbac.Object);

        var result = await service.FiltraEstructuraPermisosMenuPrincipal(
            "GESTOR DOCUMENTAL",
            27,
            CreateAdministrativeMenu(),
            "DA");

        Assert.True(result.Success);
        var menu = Assert.IsType<List<RaMenuPrincipal>>(result.Data);
        Assert.Equal([1, 100, 101], menu.Select(node => node.IdMenuPrincipal));
    }

    [Fact]
    public async Task FiltraEstructuraPermisosMenuPrincipal_when_rbac_source_is_unavailable_fails_closed_for_administrative_nodes()
    {
        var currentUser = CreateCurrentUser(["ADM_CTX_HIST_CONSULTA"]);
        var rbac = CreateRbacService(new MenuPermissionResolutionDto
        {
            SourceAvailable = false
        });
        var service = CreateMenuService(currentUser.Object, rbac.Object);

        var result = await service.FiltraEstructuraPermisosMenuPrincipal(
            "GESTOR DOCUMENTAL",
            27,
            CreateAdministrativeMenu(),
            "DA");

        Assert.True(result.Success);
        var menu = Assert.IsType<List<RaMenuPrincipal>>(result.Data);
        Assert.Equal([1], menu.Select(node => node.IdMenuPrincipal));
    }

    private static Mock<ICurrentUserService> CreateCurrentUser(List<string> permissions)
    {
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Loose);
        currentUser.SetupGet(service => service.Permisos).Returns(permissions);
        currentUser.SetupGet(service => service.UserIdInt).Returns(27);
        currentUser.Setup(service => service.HasPermission(It.IsAny<string>())).Returns(false);
        return currentUser;
    }

    private static Mock<IRbacPermissionService> CreateRbacService(MenuPermissionResolutionDto resolution)
    {
        var rbac = new Mock<IRbacPermissionService>(MockBehavior.Strict);
        rbac.Setup(service => service.ResolveMenuPermissionsAsync("DA")).ReturnsAsync(resolution);
        return rbac;
    }

    private static MenuL CreateMenuService(ICurrentUserService currentUser, IRbacPermissionService rbac)
    {
        return new MenuL(
            Mock.Of<ISesionRadicacion>(),
            Mock.Of<ISesionWorkflow>(),
            Mock.Of<ISesionGestionDocumental>(),
            Mock.Of<IPermisosPlantillaR>(),
            Mock.Of<ISesionActual>(),
            Mock.Of<IMenuR>(),
            Mock.Of<IMapper>(),
            currentUser,
            Mock.Of<IRemitDestInternoR>(),
            rbac,
            NullLogger<MenuL>.Instance);
    }

    private static List<RaMenuPrincipal> CreateAdministrativeMenu() =>
    [
        new RaMenuPrincipal
        {
            IdMenuPrincipal = 1,
            IdPadre = null,
            VisibleNode = 1,
            ValueNode = "GENERAL",
            TIpoModulo = "GD"
        },
        new RaMenuPrincipal
        {
            IdMenuPrincipal = 100,
            IdPadre = null,
            VisibleNode = 1,
            ValueNode = "ADM-ROOT",
            TIpoModulo = "ADM"
        },
        new RaMenuPrincipal
        {
            IdMenuPrincipal = 101,
            IdPadre = 100,
            VisibleNode = 1,
            ValueNode = "ADM-CONTEXTO-HISTORICO",
            TIpoModulo = "ADM"
        }
    ];
}
