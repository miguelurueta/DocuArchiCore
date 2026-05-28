using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteSharedDocumentRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSnapshotIsNull()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var rule = new DeleteSharedDocumentRule(provider.Object);

            var result = await rule.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = null
            });

            Assert.True(result.CanDelete);
            provider.Verify(x => x.ResolveSharedDocumentStateAsync(
                It.IsAny<long>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                default), Times.Never);
        }

        [Fact]
        public async Task ShouldAllow_AndKeepSharedFlagsFalse_WhenNoRelation()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveSharedDocumentStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(StorageSharedDocumentRestrictionState.Empty());

            var context = BuildContext();
            var rule = new DeleteSharedDocumentRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.True(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.False(context.Snapshot!.HasSharedDocumentRelation);
            Assert.Equal(0, context.Snapshot.SharedDocumentRecordId);
            Assert.False(context.Snapshot.IsSharedDocumentRecordActive);
        }

        [Fact]
        public async Task ShouldBlock_WhenRelationAndPrincipalExists()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveSharedDocumentStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(new StorageSharedDocumentRestrictionState
                {
                    HasRelation = true,
                    SharedRecordId = 77,
                    IsActiveSharedRecord = true
                });

            var context = BuildContext();
            var rule = new DeleteSharedDocumentRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.False(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.True(context.Snapshot!.HasSharedDocumentRelation);
            Assert.Equal(77, context.Snapshot.SharedDocumentRecordId);
            Assert.True(context.Snapshot.IsSharedDocumentRecordActive);
            Assert.Single(result.Errors);
            Assert.Equal("DEL-BIZ-SHARED-ACTIVE", result.Errors[0].Code);
            Assert.DoesNotContain(result.Errors, x => x.Code == "DEL-BIZ-PRODUCTION-RADICADO-ACTIVE");
        }

        [Fact]
        public async Task ShouldAllow_AndMarkOrphan_WhenRelationWithoutPrincipal()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveSharedDocumentStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(new StorageSharedDocumentRestrictionState
                {
                    HasRelation = true,
                    SharedRecordId = 88,
                    IsActiveSharedRecord = false
                });

            var context = BuildContext();
            var rule = new DeleteSharedDocumentRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.True(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.True(context.Snapshot!.HasSharedDocumentRelation);
            Assert.Equal(88, context.Snapshot.SharedDocumentRecordId);
            Assert.False(context.Snapshot.IsSharedDocumentRecordActive);
        }

        [Fact]
        public async Task ShouldBlock_WhenSharedValidationFails()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveSharedDocumentStateAsync(10, "GAB1", "DA", default))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var context = BuildContext();
            var rule = new DeleteSharedDocumentRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, x => x.Code == "DEL-BIZ-SHARED-ACTIVE");
        }

        private static StorageDeleteRestrictionContext BuildContext()
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                UsuarioId = 99,
                DefaultDbAlias = "DA",
                RequestId = "req-1",
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 2,
                    Paginas = 3
                }
            };
        }
    }
}
