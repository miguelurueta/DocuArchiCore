using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

public sealed class ServicioCorreoTests
{
    private static SolicitudEnvioCorreoDto Request(string key) => new()
    {
        IdempotencyKey = key, CodigoProceso = "TEST", EntidadNegocio = "usuarios", IdEntidadNegocio = "42",
        CorrelationId = "new-correlation", FromEmail = "sender@example.com",
        To = new[] { new CorreoDestinatarioDto { Email = "recipient@example.com" } }, Subject = "Test", TextBody = "Body"
    };

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("long")]
    public async Task InvalidKeysDoNotReachRepository(string? key)
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        var result = await new ServicioCorreo(repo.Object).RegistrarEnvioAsync(Request(key == "long" ? new string('x', 181) : key!), "db");
        Assert.False(result.success);
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ReplayUsesOriginalStateWithoutConsultingCatalogOrWriting()
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        repo.Setup(r => r.ObtenerEnvioPorIdempotenciaAsync("key", "db", default))
            .ReturnsAsync(new AppResponses<RaEmailOutbox?> { success = true,
                data = new RaEmailOutbox { IdEmailOutbox = 91, MessageId = "original", CorrelationId = "original-correlation", EstadoEnvio = "ENVIADO" } });
        var result = await new ServicioCorreo(repo.Object).RegistrarEnvioAsync(Request(" key "), "db");
        Assert.True(result.success);
        Assert.True(result.data.FueIdempotente);
        Assert.Equal(91, result.data.IdEmailOutbox);
        Assert.Equal("original-correlation", result.data.CorrelationId);
        Assert.Equal("ENVIADO", result.data.EstadoEnvio);
        repo.VerifyAll();
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CancellationDoesNotWrite()
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new ServicioCorreo(repo.Object).RegistrarEnvioAsync(Request("key"), "db", new CancellationToken(true)));
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public void ModuleResolvesServiceAndRepositoryWithoutDuplicateRegistrations()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(Mock.Of<IDapperCrudEngine>());
        var config = new ConfigurationBuilder().Build();
        services.AddEmailDispatchEngine(config);
        services.AddEmailDispatchEngine(config);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = provider.CreateScope();
        Assert.IsType<ServicioCorreo>(scope.ServiceProvider.GetRequiredService<IServicioCorreo>());
        Assert.Single(services, d => d.ServiceType == typeof(IServicioCorreo));
        Assert.Single(services, d => d.ServiceType == typeof(IRepositorioCorreo));
    }
}
