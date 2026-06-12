using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.Extension;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Naming;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageNamingServiceTests
    {
        [Theory]
        [InlineData(1, ".pdf", "DIG00000001.pdf", "FXL00000001.xml")]
        [InlineData(10, ".tif", "DIG00000010.tif", "FXL00000010.xml")]
        [InlineData(100, "JPG", "DIG00000100.jpg", "FXL00000100.xml")]
        [InlineData(1000, ".BMP", "DIG00001000.bmp", "FXL00001000.xml")]
        public void Generate_ShouldBuildLegacyNames(long idAlmacen, string extension, string expectedMain, string expectedXml)
        {
            var sut = new StorageNamingService();

            var result = sut.Generate(idAlmacen, extension);

            Assert.Equal(expectedMain, result.NombreArchivoPrincipal);
            Assert.Equal(expectedXml, result.NombreXml);
            Assert.Equal(expectedMain, result.SegundoNombre);
        }

        [Fact]
        public async Task ResolveByExtensionAsync_ShouldNormalizeExtension_WhenRepositoryReturnsWithoutDot()
        {
            var repository = new Mock<IStorageExtensionRepository>();
            repository.Setup(x => x.GetByExtensionAsync("PDF", "da")).ReturnsAsync(new StorageExtensionClassificationModel
            {
                ExtensionNormalizada = "PDF",
                EstadoNormal = -1,
                EstadoAdjunto = -10,
                EstadoLink = -11
            });
            var sut = new StorageExtensionResolver(repository.Object);

            var result = await sut.ResolveByExtensionAsync(".pdf", "da");

            Assert.Equal(".pdf", result.ExtensionNormalizada);
            Assert.Equal(-1, result.EstadoNormal);
        }

        [Fact]
        public async Task ResolveByExtensionAsync_ShouldThrow_WhenRepositoryReturnsNull()
        {
            var repository = new Mock<IStorageExtensionRepository>();
            repository.Setup(x => x.GetByExtensionAsync("PDF", "da")).ReturnsAsync((StorageExtensionClassificationModel?)null);
            var sut = new StorageExtensionResolver(repository.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.ResolveByExtensionAsync("pdf", "da"));
        }
    }
}
