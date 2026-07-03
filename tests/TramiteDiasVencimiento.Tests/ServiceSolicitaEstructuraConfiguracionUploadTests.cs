using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.ConfiguracionUpload;
using MiApp.Repository.Repositorio.GestorDocumental.ConfiguracionUpload;
using MiApp.Services.Service.GestorDocumental.ConfiguracionUpload;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceSolicitaEstructuraConfiguracionUploadTests
{
    [Fact]
    public async Task SolicitaEstructuraConfiguracionUploadNameProcesoAsync_MapeaModeloPersistenciaADtoPublico()
    {
        var repository = new Mock<ISolicitaEstructuraConfiguracionUploadNameProcesoRepository>();
        repository
            .Setup(r => r.SolicitaEstructuraConfiguracionUploadNameProcesoAsync("CORRESPO", "DA"))
            .ReturnsAsync(new AppResponses<List<RaConfiguracionUploadModel>>
            {
                success = true,
                message = "YES",
                data =
                [
                    new RaConfiguracionUploadModel
                    {
                        IdConfigUploadGestion = 3,
                        ExtensionUpload = ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
                        LengUpload = 600000000,
                        NameProceso = "CORRESPO",
                        EstadoProceso = 1
                    }
                ],
                errors = []
            });

        var service = new ServiceSolicitaEstructuraConfiguracionUpload(repository.Object);

        var result = await service.SolicitaEstructuraConfiguracionUploadNameProcesoAsync(" CORRESPO ", " DA ", "test-request");

        Assert.True(result.success);
        Assert.Equal("YES", result.message);
        Assert.Single(result.data);
        Assert.Equal(3, result.data[0].IdConfigUploadGestion);
        Assert.Equal(".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX", result.data[0].ExtensionUpload);
        Assert.Equal(600000000, result.data[0].LengUpload);
        Assert.Equal("CORRESPO", result.data[0].NameProceso);
        Assert.Equal(1, result.data[0].EstadoProceso);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SolicitaEstructuraConfiguracionUploadNameProcesoAsync_NameProcesoInvalido_NoInvocaRepository(string? nameProceso)
    {
        var repository = new Mock<ISolicitaEstructuraConfiguracionUploadNameProcesoRepository>(MockBehavior.Strict);
        var service = new ServiceSolicitaEstructuraConfiguracionUpload(repository.Object);

        var result = await service.SolicitaEstructuraConfiguracionUploadNameProcesoAsync(nameProceso!, "DA", "test-request");

        Assert.False(result.success);
        Assert.Equal("validation", result.meta?.Status);
        Assert.Equal("test-request", result.meta?.RequestId);
        repository.VerifyNoOtherCalls();
    }
}
