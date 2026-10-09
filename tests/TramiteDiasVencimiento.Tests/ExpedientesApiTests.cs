using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedientesApiTests
{
    private const string RequestId = "scrum394-test";

    [Fact]
    public async Task Search_TextoVacio_NoInvocaRepository()
    {
        var repository = new Mock<IExpedienteRepository>(MockBehavior.Strict);
        var service = CreateService(repository.Object);
        var result = await service.SearchAsync(new ExpedienteSearchRequestDto { Texto = " " }, "DA", RequestId);
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_SEARCH_TEXT_REQUIRED", result.message);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Search_NormalizaLimitYOffsetYMapeaResultado()
    {
        var repository = new Mock<IExpedienteRepository>();
        repository.Setup(x => x.SearchAsync("9097", 50, 0, true, false, "DA"))
            .ReturnsAsync([new ExpedienteSearchResultDto { IdExpediente = 574, CodigoUnico = "EXP-9097", Seleccionable = true }]);
        var result = await CreateService(repository.Object).SearchAsync(new ExpedienteSearchRequestDto { Texto = "9097", Limit = 500, Offset = -1 }, "DA", RequestId);
        Assert.True(result.success);
        Assert.Equal(50, result.data.Limit);
        Assert.Equal(574, result.data.Items.Single().IdExpediente);
    }

    [Fact]
    public async Task Validate_RechazaModuloNoPermitido()
    {
        var repository = new Mock<IExpedienteRepository>(MockBehavior.Strict);
        var result = await CreateService(repository.Object).ValidateAsync(574, new ValidarSeleccionExpedienteRequestDto { ModuloOrigen = "INVALIDO" }, "DA", RequestId);
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_MODULE_INVALID", result.message);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Detail_Inexistente_RetornaCodigoEstableYRequestId()
    {
        var repository = new Mock<IExpedienteRepository>();
        repository.Setup(x => x.GetByIdAsync(999, "DA")).ReturnsAsync((ExpedienteDetalleDto?)null);
        var result = await CreateService(repository.Object).GetByIdAsync(999, "DA", RequestId);
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_NOT_FOUND", result.message);
        Assert.Equal(RequestId, result.meta?.RequestId);
    }

    [Fact]
    public void ContratosJson_ExponenCamelCaseYNoColumnasLegacy()
    {
        var json = JsonSerializer.Serialize(new ExpedienteSearchResultDto { IdExpediente = 574, CodigoUnico = "EXP-9097", NombreResponsable = "SERVICIO AL CIUDADANO", IdentificacionResponsable = "***", Seleccionable = false });
        using var document = JsonDocument.Parse(json);
        Assert.Equal(574, document.RootElement.GetProperty("idExpediente").GetInt32());
        Assert.Equal("EXP-9097", document.RootElement.GetProperty("codigoUnico").GetString());
        Assert.Equal(574, document.RootElement.GetProperty("id").GetInt32());
        Assert.Equal("574", document.RootElement.GetProperty("value").GetString());
        Assert.Equal("EXP-9097 — SERVICIO AL CIUDADANO", document.RootElement.GetProperty("label").GetString());
        Assert.True(document.RootElement.GetProperty("disabled").GetBoolean());
        Assert.DoesNotContain("ID_EXPEDIENTE", json, StringComparison.Ordinal);
        Assert.DoesNotContain("IDENFICACION", json, StringComparison.Ordinal);
    }

    [Fact]
    public void ContratoUi_UsaIdComoValueAunqueElCodigoUnicoSeRepita()
    {
        var first = new ExpedienteSearchResultDto { IdExpediente = 574, CodigoUnico = "EXP-9097", Seleccionable = true };
        var second = new ExpedienteSearchResultDto { IdExpediente = 575, CodigoUnico = "EXP-9097", Seleccionable = true };

        Assert.Equal("574", first.Value);
        Assert.Equal("575", second.Value);
        Assert.NotEqual(first.Value, second.Value);
        Assert.False(first.Disabled);
    }

    [Fact]
    public void AddGestionExpedientes_RegistraRepositoryYServiceScoped()
    {
        var services = new ServiceCollection();
        services.AddGestionExpedientes(new ConfigurationBuilder().Build());
        Assert.Contains(services, x => x.ServiceType == typeof(IExpedienteRepository) && x.ImplementationType == typeof(ExpedienteRepository) && x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x => x.ServiceType == typeof(IExpedienteService) && x.ImplementationType == typeof(ExpedienteService) && x.Lifetime == ServiceLifetime.Scoped);
    }

    private static ExpedienteService CreateService(IExpedienteRepository repository) =>
        new(repository,
            Mock.Of<ICurrentUserService>(),
            Mock.Of<IInstrumentoArchivisticoScopePolicy>(),
            NullLogger<ExpedienteService>.Instance);
}
