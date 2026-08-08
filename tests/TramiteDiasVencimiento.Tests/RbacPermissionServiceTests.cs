using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac;
using MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.Extensiones;
using MiApp.Services.Service.Administracion.Seguridad.Rbac;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RbacPermissionServiceTests
{
    [Fact]
    public async Task GetEffectivePermissionsAsync_delegates_user_and_alias()
    {
        var repository = new Mock<IRbacPermissionRepository>();
        repository.Setup(x => x.GetEffectivePermissionsAsync(7, "DA"))
            .ReturnsAsync([new EffectivePermissionDto { Code = "ADM_ADMINISTRACION_VER" }]);
        var service = new RbacPermissionService(repository.Object);

        var result = await service.GetEffectivePermissionsAsync(7, "DA");

        Assert.Single(result);
        Assert.Equal("ADM_ADMINISTRACION_VER", result[0].Code);
        repository.Verify(x => x.GetEffectivePermissionsAsync(7, "DA"), Times.Once);
    }

    [Fact]
    public void AddAdministracion_registers_rbac_services()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddAdministracion(configuration);

        Assert.Contains(services, d => d.ServiceType == typeof(IRbacPermissionService) && d.ImplementationType == typeof(RbacPermissionService));
        Assert.Contains(services, d => d.ServiceType == typeof(IRbacPermissionRepository) && d.ImplementationType == typeof(RbacPermissionRepository));
    }

    [Fact]
    public async Task ResolveEffectivePermissionsAsync_preserves_source_availability()
    {
        var repository = new Mock<IRbacPermissionRepository>();
        repository.Setup(x => x.ResolveEffectivePermissionsAsync(7, "DA"))
            .ReturnsAsync(new EffectivePermissionsResolutionDto
            {
                SourceAvailable = false,
                Permissions = []
            });
        var service = new RbacPermissionService(repository.Object);

        var result = await service.ResolveEffectivePermissionsAsync(7, "DA");

        Assert.False(result.SourceAvailable);
        Assert.Empty(result.Permissions);
        repository.Verify(x => x.ResolveEffectivePermissionsAsync(7, "DA"), Times.Once);
    }

    [Fact]
    public void AddDocuArchiSecurity_registers_administracion_claims_provider()
    {
        var services = new ServiceCollection();

        services.AddDocuArchiSecurity();

        Assert.Contains(services, d => d.ServiceType == typeof(IAdministracionClaimsProvider)
            && d.ImplementationType == typeof(AdministracionClaimsProvider));
    }
}
