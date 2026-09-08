using System.Security;
using System.Security.Claims;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class CurrentUserServiceTests
{
    [Fact]
    public void ResolveLoginOrThrow_WhenLoginClaimExists_ReturnsNormalizedLogin()
    {
        var service = BuildService(new Claim("login", " luz.aguilera "));

        var login = service.ResolveLoginOrThrow();

        Assert.Equal("LUZ.AGUILERA", login);
    }

    [Fact]
    public void ResolveLoginOrThrow_WhenLoginMissing_ThrowsSecurityException()
    {
        var service = BuildService();

        Assert.Throws<SecurityException>(() => service.ResolveLoginOrThrow());
    }

    [Fact]
    public void ResolveUsuarioIdOrThrow_WhenUsuarioIdClaimExists_ReturnsUsuarioId()
    {
        var service = BuildService(new Claim("usuarioid", "169"));

        var usuarioId = service.ResolveUsuarioIdOrThrow();

        Assert.Equal(169, usuarioId);
        Assert.Equal(169, service.UsuarioIdInt);
        Assert.Equal(169, service.UserIdInt);
    }

    [Fact]
    public void ResolveUsuarioIdOrThrow_WhenUsuarioIdMissing_UsesUidFallback()
    {
        var service = BuildService(new Claim("uid", "170"));

        var usuarioId = service.ResolveUsuarioIdOrThrow();

        Assert.Equal(170, usuarioId);
    }

    [Fact]
    public void ResolveUsuarioIdOrThrow_WhenUidMissing_UsesNameIdentifierFallback()
    {
        var service = BuildService(new Claim(ClaimTypes.NameIdentifier, "171"));

        var usuarioId = service.ResolveUsuarioIdOrThrow();

        Assert.Equal(171, usuarioId);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-1")]
    public void ResolveUsuarioIdOrThrow_WhenUsuarioIdInvalid_ThrowsSecurityException(string value)
    {
        var service = BuildService(new Claim("usuarioid", value));

        Assert.Throws<SecurityException>(() => service.ResolveUsuarioIdOrThrow());
    }

    [Fact]
    public void ResolveAliasOrThrow_WhenAliasExists_ReturnsTrimmedAlias()
    {
        var service = BuildService(new Claim("defaulalias", " DA "));

        var alias = service.ResolveAliasOrThrow();

        Assert.Equal("DA", alias);
        Assert.Equal("DA", service.Alias);
    }

    [Fact]
    public void ResolveAliasOrThrow_WhenAliasMissing_ThrowsSecurityException()
    {
        var service = BuildService();

        Assert.Throws<SecurityException>(() => service.ResolveAliasOrThrow());
    }

    [Fact]
    public void HasPermission_recognizes_administrative_claim_without_special_case()
    {
        var service = BuildService(new Claim("perm", "ADM_MENU_VER"));

        Assert.True(service.HasPermission("ADM_MENU_VER"));
        Assert.False(service.HasPermission("ADM_CTX_HIST_OPERAR"));
    }

    private static CurrentUserService BuildService(params Claim[] claims)
    {
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
        };

        return new CurrentUserService(new HttpContextAccessor { HttpContext = httpContext });
    }
}
