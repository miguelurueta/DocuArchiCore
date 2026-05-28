using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteProductionRadicadoRuleTests
    {
        [Fact]
        public async Task ShouldAllow_WhenSnapshotIsNull()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            var rule = new DeleteProductionRadicadoRule(provider.Object);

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
            provider.Verify(x => x.ResolveProductionRadicadoStateAsync(
                It.IsAny<long>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                default), Times.Never);
        }

        [Fact]
        public async Task ShouldAllow_AndKeepFlagsFalse_WhenNoProduccionRecord()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(StorageProductionRadicadoRestrictionState.Empty());

            var context = BuildContext();
            var rule = new DeleteProductionRadicadoRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.True(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.False(context.Snapshot!.HasProduccionRecord);
            Assert.Equal(0, context.Snapshot.ProduccionRecordId);
            Assert.False(context.Snapshot.HasRadicadoRelacion);
            Assert.Null(context.Snapshot.RadicadoRelacionado);
        }

        [Fact]
        public async Task ShouldAllow_AndMarkProduccionWithoutRadicado_WhenNoRadicadoRelation()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(new StorageProductionRadicadoRestrictionState
                {
                    HasProduccionRecord = true,
                    ProduccionRecordId = 55,
                    HasRadicadoRelacion = false,
                    RadicadoRelacionado = null
                });

            var context = BuildContext();
            var rule = new DeleteProductionRadicadoRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.True(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.True(context.Snapshot!.HasProduccionRecord);
            Assert.Equal(55, context.Snapshot.ProduccionRecordId);
            Assert.False(context.Snapshot.HasRadicadoRelacion);
            Assert.Null(context.Snapshot.RadicadoRelacionado);
        }

        [Fact]
        public async Task ShouldBlock_WhenProduccionAndRadicadoRelationExists()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA", default))
                .ReturnsAsync(new StorageProductionRadicadoRestrictionState
                {
                    HasProduccionRecord = true,
                    ProduccionRecordId = 55,
                    HasRadicadoRelacion = true,
                    RadicadoRelacionado = "RAD-01"
                });

            var context = BuildContext();
            var rule = new DeleteProductionRadicadoRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.False(result.CanDelete);
            Assert.NotNull(context.Snapshot);
            Assert.True(context.Snapshot!.HasProduccionRecord);
            Assert.Equal(55, context.Snapshot.ProduccionRecordId);
            Assert.True(context.Snapshot.HasRadicadoRelacion);
            Assert.Equal("RAD-01", context.Snapshot.RadicadoRelacionado);
            Assert.Single(result.Errors);
            Assert.Equal("DEL-BIZ-PRODUCTION-RADICADO-ACTIVE", result.Errors[0].Code);
            Assert.DoesNotContain(result.Errors, x => x.Code == "DEL-BIZ-SHARED-ACTIVE");
        }

        [Fact]
        public async Task ShouldBlock_WhenProductionRadicadoValidationFails()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA", default))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var context = BuildContext();
            var rule = new DeleteProductionRadicadoRule(provider.Object);

            var result = await rule.EvaluateAsync(context);

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, x => x.Code == "DEL-BIZ-PRODUCTION-RADICADO-ACTIVE");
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
