using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.DTOs.DTOs.Errors;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.Common.Audit;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.Services.Service.GestorDocumental.Documentos.ReemplazoPdf;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class ReemplazoPdfServiceTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldRejectExplicitInvalidModuloRegistro()
        {
            var largeUpload = new Mock<IStorageLargeUploadService>();
            var service = BuildService(largeUpload.Object);

            var response = await service.ExecuteAsync(
                BuildRequest("INVALIDO"),
                "DA",
                "LUZ.AGUILERA",
                141);

            Assert.False(response.success);
            Assert.Equal("Error de validacion", response.message);
            Assert.Contains(response.errors.Cast<AppError>(), e => e.Field == "ModuloRegistro");
            largeUpload.Verify(x => x.EnsureCompletedAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<string>>(),
                It.IsAny<int>()), Times.Never);
        }

        private static ReemplazarDocumentoPdfRequest BuildRequest(string? moduloRegistro)
        {
            return new ReemplazarDocumentoPdfRequest
            {
                NombreGabinete = "contabil",
                IdDocumento = 10,
                RutaTemporalId = "tmp-1",
                ArchivoTemporalId = "doc.pdf",
                ModuloRegistro = moduloRegistro
            };
        }

        private static ReemplazoPdfService BuildService(IStorageLargeUploadService largeUpload)
        {
            return new ReemplazoPdfService(
                largeUpload,
                Mock.Of<IStorageUploadPathResolver>(),
                Mock.Of<IStoragePathResolver>(),
                Mock.Of<IStorageRouteRepository>(),
                Mock.Of<IStorageFolderLegacyPolicy>(),
                Mock.Of<IReemplazoPdfDocumentLocationRepository>(),
                Mock.Of<IFirmaElectronicaDocumentoService>(),
                Mock.Of<IReemplazoPdfStorageReplacementExecutor>(),
                Mock.Of<ILogger<ReemplazoPdfService>>());
        }
    }
}
