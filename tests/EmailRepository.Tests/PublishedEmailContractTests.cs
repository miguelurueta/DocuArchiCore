using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Moq;
using Xunit;

public sealed class PublishedContractTests
{
    [Fact]
    public void PublishedCancellationParameterRemainsOptional()
    {
        var method = typeof(ServicioDespachoCorreo).GetMethods().Single(m => m.Name == "SolicitarEnvioAsync"
            && m.GetParameters().Length == 4);
        Assert.True(method.GetParameters()[3].IsOptional);
    }

    [Fact]
    public async Task PublishedCompanyCodeIsPreserved()
    {
        var repo = new Mock<IRepositorioCorreo>(MockBehavior.Strict);
        var queue = new Mock<IServicioColaCorreo>(MockBehavior.Strict);
        var service = new ServicioDespachoCorreo(repo.Object, queue.Object, new IdempotencyKeyFactory(),
            Options.Create(new EmailDispatchOptions()), NullLogger<ServicioDespachoCorreo>.Instance);
        var response = await service.SolicitarEnvioAsync(null!, "DA", 0, CancellationToken.None);
        Assert.False(response.success);
        Assert.Contains(response.errors!.OfType<AppError>(), error => error.Code == "EMAIL_COMPANY_REQUIRED");
        repo.VerifyNoOtherCalls(); queue.VerifyNoOtherCalls();
    }
}
